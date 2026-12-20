using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;

// Separa las lineas azules pintadas en cada vasija por altura (en el modelo)
// y genera una textura de emision por nivel (1 linea, 2 lineas, 3 lineas).
public static class HornearLineasVasijas
{
    const int RES = 1024;
    const string SALIDA = "Assets/Bauti/VasijasLineas";

    [MenuItem("Tepet/Vasijas/Hornear lineas de las vasijas")]
    static void Hornear()
    {
        var sb = new StringBuilder();
        if (!AssetDatabase.IsValidFolder(SALIDA)) AssetDatabase.CreateFolder("Assets/Bauti", "VasijasLineas");
        for (int v = 1; v <= 5; v++)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Prefabs/Vasija" + v + "_Pivot.prefab");
            var pv = prefab.GetComponentInChildren<PlateVase>(true);
            var mf = pv.GetComponent<MeshFilter>();
            var mr = pv.GetComponent<MeshRenderer>();
            var mesh = mf.sharedMesh;
            var mat = mr.sharedMaterial;
            var baseTex = mat.GetTexture("_BaseMap") as Texture2D;
            var tex = new Texture2D(2, 2);
            tex.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(baseTex)));
            int tw = tex.width, th = tex.height;
            var px = tex.GetPixels32();

            // altura (Y local) por texel, rasterizando los triangulos en UV
            var alt = new float[RES * RES];
            for (int i = 0; i < alt.Length; i++) alt[i] = float.NaN;
            var uv = mesh.uv; var vert = mesh.vertices; var tris = mesh.triangles;
            for (int t = 0; t < tris.Length; t += 3)
            {
                Vector2 a = uv[tris[t]] * RES, b = uv[tris[t + 1]] * RES, c = uv[tris[t + 2]] * RES;
                float ya = vert[tris[t]].y, yb = vert[tris[t + 1]].y, yc = vert[tris[t + 2]].y;
                int minX = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, b.x, c.x))), maxX = Mathf.Min(RES - 1, Mathf.CeilToInt(Mathf.Max(a.x, b.x, c.x)));
                int minY = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, b.y, c.y))), maxY = Mathf.Min(RES - 1, Mathf.CeilToInt(Mathf.Max(a.y, b.y, c.y)));
                float den = (b.y - c.y) * (a.x - c.x) + (c.x - b.x) * (a.y - c.y);
                if (Mathf.Abs(den) < 1e-8f) continue;
                for (int y = minY; y <= maxY; y++)
                    for (int x = minX; x <= maxX; x++)
                    {
                        float pxx = x + 0.5f, pyy = y + 0.5f;
                        float w1 = ((b.y - c.y) * (pxx - c.x) + (c.x - b.x) * (pyy - c.y)) / den;
                        float w2 = ((c.y - a.y) * (pxx - c.x) + (a.x - c.x) * (pyy - c.y)) / den;
                        float w3 = 1 - w1 - w2;
                        if (w1 < -0.02f || w2 < -0.02f || w3 < -0.02f) continue;
                        alt[y * RES + x] = w1 * ya + w2 * yb + w3 * yc;
                    }
            }

            // texels azules (las lineas pintadas)
            var azules = new List<int>();
            for (int y = 0; y < RES; y++)
                for (int x = 0; x < RES; x++)
                {
                    int i = y * RES + x;
                    if (float.IsNaN(alt[i])) continue;
                    var p = px[(y * th / RES) * tw + (x * tw / RES)];
                    if (p.b > p.r + 22 && p.b > p.g + 12) azules.Add(i);
                }
            float hMin = mesh.bounds.min.y, hMax = mesh.bounds.max.y, H = hMax - hMin;
            var ys = azules.Select(i => alt[i]).OrderBy(y => y).ToList();
            // agrupar por saltos de altura
            var grupos = new List<(float desde, float hasta, int n)>();
            float gap = H * 0.025f;
            if (ys.Count > 0)
            {
                float d = ys[0], h = ys[0]; int n = 1;
                for (int k = 1; k < ys.Count; k++)
                {
                    if (ys[k] - h > gap) { grupos.Add((d, h, n)); d = ys[k]; n = 0; }
                    h = ys[k]; n++;
                }
                grupos.Add((d, h, n));
            }
            // descartar grupos con muy pocos texels (ruido)
            int total = ys.Count;
            grupos = grupos.Where(g => g.n > total * 0.02f).ToList();
            sb.AppendLine("Vasija" + v + " max=" + pv.maxSandLevel + " azules=" + total + " H=" + H.ToString("F3") + " grupos=" + grupos.Count);
            foreach (var g in grupos) sb.AppendLine("    " + ((g.desde - hMin) / H).ToString("F2") + "-" + ((g.hasta - hMin) / H).ToString("F2") + " n=" + g.n);

            // si la textura no tiene las lineas en el modelo (vasija 5), se hacen anillos por altura
            if (grupos.Count < pv.maxSandLevel)
            {
                grupos.Clear(); azules.Clear();
                for (int k = 0; k < pv.maxSandLevel; k++)
                {
                    float c0 = hMin + H * (0.30f + 0.11f * k), c1 = c0 + H * 0.035f;
                    grupos.Add((c0, c1, 1));
                }
                for (int i = 0; i < alt.Length; i++)
                    if (!float.IsNaN(alt[i]) && grupos.Any(g => alt[i] >= g.desde && alt[i] <= g.hasta)) azules.Add(i);
                sb.AppendLine("    -> anillos generados por altura: " + pv.maxSandLevel);
            }

            // texturas acumulativas: nivel k = primeros k grupos de abajo hacia arriba
            int niveles = Mathf.Min(pv.maxSandLevel, grupos.Count);
            for (int k = 1; k <= niveles; k++)
            {
                float tope = grupos[k - 1].hasta + gap * 0.5f;
                float piso = grupos[0].desde - gap * 0.5f;
                var outTex = new Texture2D(RES, RES, TextureFormat.RGBA32, false);
                var o = new Color32[RES * RES];
                foreach (var i in azules)
                    if (alt[i] <= tope && alt[i] >= piso) o[i] = new Color32(255, 255, 255, 255);
                // agrandar 1 texel para que no se vea cortado
                var o2 = (Color32[])o.Clone();
                for (int y = 1; y < RES - 1; y++)
                    for (int x = 1; x < RES - 1; x++)
                        if (o[y * RES + x].r == 0 && (o[y * RES + x - 1].r > 0 || o[y * RES + x + 1].r > 0 || o[(y - 1) * RES + x].r > 0 || o[(y + 1) * RES + x].r > 0))
                            o2[y * RES + x] = new Color32(255, 255, 255, 255);
                var o3 = (Color32[])o2.Clone();
                for (int y = 1; y < RES - 1; y++)
                    for (int x = 1; x < RES - 1; x++)
                        if (o2[y * RES + x].r == 0 && (o2[y * RES + x - 1].r > 0 || o2[y * RES + x + 1].r > 0 || o2[(y - 1) * RES + x].r > 0 || o2[(y + 1) * RES + x].r > 0))
                            o3[y * RES + x] = new Color32(255, 255, 255, 255);
                outTex.SetPixels32(o3);
                string ruta = SALIDA + "/Vasija" + v + "_nivel" + k + ".png";
                File.WriteAllBytes(ruta, outTex.EncodeToPNG());
            }
        }
        AssetDatabase.Refresh();
        File.WriteAllText("ver_lineas.txt", sb.ToString());
        Debug.Log("Lineas horneadas");
    }
}
