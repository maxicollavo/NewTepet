using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Text;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public static class RepartirVasijas
{
    [MenuItem("Tepet/Vasijas/Repartir vasijas por la sala")]
    static void Repartir()
    {
        var sb = new StringBuilder();
        var piso = GameObject.Find("Collider Piso Esfinge");
        var pisoCol = piso.GetComponent<Collider>();
        var b = pisoCol.bounds;
        float yPiso = b.max.y;

        var vasijas = Object.FindObjectsByType<PlateVase>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Select(v => v.transform.parent != null ? v.transform.parent : v.transform).Distinct().OrderBy(t => t.name).ToList();
        var propias = new HashSet<Renderer>(vasijas.SelectMany(v => v.GetComponentsInChildren<Renderer>(true)));

        var evitar = new List<Vector3>();
        foreach (var pp in Object.FindObjectsByType<PressurePlateSpawnManager>(FindObjectsSortMode.None)) evitar.Add(pp.transform.position);
        var cascadas = Object.FindObjectsByType<SandWaterfallInteract>(FindObjectsSortMode.None).Select(c => c.transform.position).ToList();

        var rends = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)
            .Where(r => r.enabled && !propias.Contains(r) && !(r is ParticleSystemRenderer) && !(r is LineRenderer) && !(r is TrailRenderer))
            .Where(r => { var rb = r.bounds; return rb.max.y > yPiso + 0.3f && rb.size.y > 0.25f && rb.min.y < yPiso + 1.6f && rb.size.x < 14f && rb.size.z < 14f && rb.Intersects(new Bounds(b.center, b.size + Vector3.up * 30)); })
            .ToList();

        // colliders temporales en todos los meshes de la sala, para no meter vasijas adentro de nada
        var temporales = new List<MeshCollider>();
        foreach (var mr in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
        {
            if (propias.Contains(mr) || !mr.enabled) continue;
            var mf = mr.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null || mr.GetComponent<Collider>() != null) continue;
            if (!mr.bounds.Intersects(new Bounds(b.center, b.size + new Vector3(2, 6, 2)))) continue;
            if (mr.bounds.min.y > yPiso + 2.5f) continue;
            var mc = mr.gameObject.AddComponent<MeshCollider>();
            mc.sharedMesh = mf.sharedMesh;
            temporales.Add(mc);
        }
        Physics.SyncTransforms();
        bool backAntes = Physics.queriesHitBackfaces;
        Physics.queriesHitBackfaces = true;
        var cand = new List<Vector3>();
        for (float x = b.min.x + 1.5f; x <= b.max.x - 1.5f; x += 0.75f)
            for (float z = b.min.z + 1.5f; z <= b.max.z - 1.5f; z += 0.75f)
            {
                var o = new Vector3(x, yPiso + 2.2f, z);
                if (!Physics.Raycast(o, Vector3.down, out var hit, 5f, ~0, QueryTriggerInteraction.Ignore)) continue;
                if (Mathf.Abs(hit.point.y - yPiso) > 0.3f) continue;
                var pisoHit = hit.collider;
                // nada arriba a menos de 2 m (adentro de columnas, debajo de mesas)
                if (Physics.Raycast(hit.point + Vector3.up * 0.1f, Vector3.up, 2.0f, ~0, QueryTriggerInteraction.Ignore)) continue;
                var p = hit.point;
                if (evitar.Any(e => Plano(e, p) < 3.5f)) continue;
                if (cascadas.Any(e => Plano(e, p) < 3f)) continue;
                bool libre = true;
                foreach (var r in rends)
                {
                    var rb = r.bounds; rb.Expand(new Vector3(0.4f, 0, 0.4f));
                    if (p.x > rb.min.x && p.x < rb.max.x && p.z > rb.min.z && p.z < rb.max.z) { libre = false; break; }
                }
                if (!libre) continue;
                var hits = Physics.OverlapSphere(p + Vector3.up * 0.55f, 0.45f, ~0, QueryTriggerInteraction.Ignore);
                if (hits.Any(h => h != pisoCol && h != pisoHit)) continue;
                // que el jugador pueda llegar: espacio libre alrededor (1.2 m) sin colliders a la altura del cuerpo
                if (Physics.OverlapSphere(p + Vector3.up * 1.1f, 0.7f, ~0, QueryTriggerInteraction.Ignore).Any(h => h != pisoCol && h != pisoHit)) continue;
                // dentro de la parte principal de la sala (medido desde la vista cenital)
                if (p.x < 161.5f || p.x > 198.5f || p.z < -36f || p.z > -10f) continue;
                cand.Add(p);
            }
        Physics.queriesHitBackfaces = backAntes;
        foreach (var mc in temporales) Object.DestroyImmediate(mc);
        Physics.SyncTransforms();
        sb.AppendLine("temporales=" + temporales.Count);
        sb.AppendLine("candidatos=" + cand.Count + " rends=" + rends.Count);
        if (cand.Count < vasijas.Count) { File.WriteAllText("ver_repartir.txt", sb.ToString()); Debug.LogError("Pocos lugares libres"); return; }

        // lugares elegidos a mano mirando la sala desde arriba; se usa el lugar libre mas cercano
        var objetivos = new[] {
            new Vector3(164.7f, 0, -12.8f), new Vector3(194.5f, 0, -14.2f), new Vector3(166.0f, 0, -30.7f),
            new Vector3(192.5f, 0, -30.7f), new Vector3(189.1f, 0, -24.2f) };
        var elegidos = new List<Vector3>();
        foreach (var o in objetivos)
        {
            var libres = cand.Where(c => elegidos.All(e => Plano(e, c) > 2f)).ToList();
            var mejor = libres.OrderBy(c => Plano(c, o)).First();
            sb.AppendLine("objetivo " + o + " -> " + mejor + " dist=" + Plano(mejor, o).ToString("F2"));
            elegidos.Add(mejor);
        }

        var rnd = new System.Random(7);
        for (int i = 0; i < vasijas.Count; i++)
        {
            var v = vasijas[i];
            Undo.RecordObject(v, "Repartir vasijas");
            var antes = v.position;
            v.rotation = Quaternion.Euler(0, rnd.Next(0, 360), 0);
            v.position = new Vector3(elegidos[i].x, v.position.y, elegidos[i].z);
            // apoyar en el piso
            var rs = v.GetComponentsInChildren<Renderer>(true).Where(r => r.gameObject.activeSelf || r.GetComponent<PlateVase>() != null).ToArray();
            var mainR = v.GetComponentInChildren<PlateVase>(true).GetComponent<Renderer>();
            float minY = mainR.bounds.min.y;
            v.position += Vector3.up * (yPiso - minY);
            sb.AppendLine(v.name + " " + antes.ToString("F2") + " -> " + v.position.ToString("F2"));
        }
        EditorSceneManager.MarkSceneDirty(piso.scene);
        EditorSceneManager.SaveScene(piso.scene);
        Selection.objects = vasijas.Select(t => (Object)t.gameObject).ToArray();
        File.WriteAllText("ver_repartir.txt", sb.ToString());
        Debug.Log("Vasijas repartidas");
    }

    static float Plano(Vector3 a, Vector3 c) { a.y = 0; c.y = 0; return Vector3.Distance(a, c); }
}
