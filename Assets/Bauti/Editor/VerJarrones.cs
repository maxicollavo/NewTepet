using UnityEngine;
using UnityEditor;
using System.Text;
using System.IO;
using System.Linq;

public static class VerJarrones
{
    [MenuItem("Tepet/aa Ver jarrones y nuestros cambios")]
    static void Ver()
    {
        var sb = new StringBuilder();
        var hi = Object.FindObjectsByType<HandInventory>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var h in hi)
        {
            sb.AppendLine("HANDINVENTORY " + Ruta(h.transform));
            var so = new SerializedObject(h);
            var list = so.FindProperty("handObjectList");
            for (int i = 0; i < list.arraySize; i++)
            {
                var e = list.GetArrayElementAtIndex(i);
                var v = e.FindPropertyRelative("value").objectReferenceValue as GameObject;
                sb.AppendLine("  entry " + e.FindPropertyRelative("key").enumNames[e.FindPropertyRelative("key").enumValueIndex] + " -> " + (v ? Ruta(v.transform) : "null"));
            }
            sb.AppendLine("  hijos de HandInventory:");
            foreach (Transform c in h.transform) Dump(sb, c, "    ", 3);
        }
        foreach (var hv in Object.FindObjectsByType<HandVaseVisual>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            sb.AppendLine("HANDVASEVISUAL " + Ruta(hv.transform));
            var so = new SerializedObject(hv);
            var arr = so.FindProperty("handVases");
            for (int i = 0; i < arr.arraySize; i++)
            {
                var e = arr.GetArrayElementAtIndex(i);
                var root = e.FindPropertyRelative("vaseRoot").objectReferenceValue as GameObject;
                var sl = e.FindPropertyRelative("sandLevels");
                string s = "";
                for (int k = 0; k < sl.arraySize; k++) { var g = sl.GetArrayElementAtIndex(k).objectReferenceValue as GameObject; s += (g ? g.name : "null") + ", "; }
                sb.AppendLine("  [" + i + "] root=" + (root ? Ruta(root.transform) : "null") + " sand=" + s);
            }
        }
        sb.AppendLine("PLATEVASES (en escena):");
        foreach (var pv in Object.FindObjectsByType<PlateVase>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var so = new SerializedObject(pv);
            var src = PrefabUtility.GetCorrespondingObjectFromSource(pv.gameObject);
            sb.AppendLine("  " + Ruta(pv.transform) + " idx=" + pv.vaseIndex + " max=" + pv.maxSandLevel + " active=" + pv.gameObject.activeInHierarchy + " pos=" + pv.transform.position + " scale=" + pv.transform.lossyScale + " prefab=" + (src ? AssetDatabase.GetAssetPath(src) : "-") + " size=" + Limites(pv.gameObject).size);
        }
        sb.AppendLine("PREFABS VASIJA:");
        for (int i = 1; i <= 5; i++)
        {
            var p = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Prefabs/Vasija" + i + "_Pivot.prefab");
            if (!p) { sb.AppendLine("  falta Vasija" + i); continue; }
            sb.AppendLine("  Vasija" + i + "_Pivot scale=" + p.transform.localScale + " comps=" + string.Join(",", p.GetComponents<Component>().Select(c => c.GetType().Name)));
            foreach (Transform c in p.transform) Dump(sb, c, "    ", 2);
            var pv = p.GetComponent<PlateVase>();
            if (pv) { var so = new SerializedObject(pv); var sv = so.FindProperty("sandVisuals"); string s=""; for (int k=0;k<sv.arraySize;k++){var g=sv.GetArrayElementAtIndex(k).objectReferenceValue as GameObject; s+=(g?g.name:"null")+", ";} sb.AppendLine("    sandVisuals=" + s + " max=" + pv.maxSandLevel + " idx=" + pv.vaseIndex); }
        }
        sb.AppendLine("PLACAS:");
        foreach (var pp in Object.FindObjectsByType<PressurePlateSpawnManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var so = new SerializedObject(pp);
            sb.AppendLine("  " + Ruta(pp.transform) + " target=" + so.FindProperty("targetSandLevel").intValue);
        }
        sb.AppendLine("SARCO/ATAUD:");
        foreach (var s in Object.FindObjectsByType<SarcoInteract>(FindObjectsInactive.Include, FindObjectsSortMode.None)) sb.AppendLine("  " + Ruta(s.transform) + " active=" + s.gameObject.activeInHierarchy);

        // ---- nuestros cambios ----
        sb.AppendLine("== NUESTROS CAMBIOS ==");
        var piso = GameObject.Find("Collider Piso Esfinge");
        sb.AppendLine("Collider Piso Esfinge: " + (piso ? "OK" : "FALTA"));
        sb.AppendLine("LaserVisuales: " + Object.FindObjectsByType<LaserVisuales>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length);
        sb.AppendLine("AnillosDespiertan: " + Object.FindObjectsByType<AnillosDespiertan>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length);
        sb.AppendLine("AjusteGuardado: " + Object.FindObjectsByType<AjusteGuardado>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length);
        var all = Resources.FindObjectsOfTypeAll<Transform>().Where(t => t.gameObject.scene.IsValid()).ToArray();
        sb.AppendLine("ParticleGem_Centro: " + (all.Any(t => t.name == "ParticleGem_Centro") ? "OK" : "FALTA"));
        foreach (var bl in Object.FindObjectsByType<BeetleLizardOnWin>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        { var so = new SerializedObject(bl); var a = so.FindProperty("activaLaser"); var an = so.FindProperty("anillos"); sb.AppendLine("BeetleLizard " + bl.name + " activaLaser=" + (a!=null?a.boolValue.ToString():"?") + " anillos=" + (an!=null && an.objectReferenceValue?"OK":"null")); }
        foreach (var rs in Object.FindObjectsByType<RotateSphere>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        { var so = new SerializedObject(rs); var l = so.FindProperty("lineasEmision"); sb.AppendLine("RotateSphere " + rs.name + " lineas=" + (l!=null && l.objectReferenceValue?"OK":"null")); }
        var cols = new System.Collections.Generic.Dictionary<string,int>();
        foreach (var o in Object.FindObjectsByType<Outline>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        { string k = ColorUtility.ToHtmlStringRGB(o.OutlineColor); cols[k] = cols.ContainsKey(k) ? cols[k]+1 : 1; }
        sb.AppendLine("Outlines por color: " + string.Join(" ", cols.Select(kv => kv.Key + "x" + kv.Value)));
        foreach (var o in Object.FindObjectsByType<Outline>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        { string k = ColorUtility.ToHtmlStringRGB(o.OutlineColor); if (k != "FFFA67" && k != "FFF967") sb.AppendLine("   distinto: " + k + " " + Ruta(o.transform)); }
        var dor = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Assets/EgyptAssets/Jeroglificos/JeroglificoDeArriba_Dorado.mat");
        int usos = 0; foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (r.sharedMaterials.Contains(dor)) usos++;
        foreach (var lr in Object.FindObjectsByType<LineRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (lr.sharedMaterial == dor) usos++;
        sb.AppendLine("Material ahnk dorado usado en: " + usos);
        foreach (var t in all.Where(t => t.name == "brazoconSkin (3)")) { var an = t.GetComponent<Animator>(); sb.AppendLine("brazo (3) rootMotion=" + (an ? an.applyRootMotion.ToString() : "-")); }
        foreach (var t in all.Where(t => t.name.StartsWith("Tile") && t.GetComponent<Collider>() && Ruta(t).Contains("sfinge"))) { }
        File.WriteAllText("ver_jarrones.txt", sb.ToString());
        Debug.Log("ver_jarrones ok");
    }

    static void Dump(StringBuilder sb, Transform t, string ind, int depth)
    {
        sb.AppendLine(ind + t.name + " active=" + t.gameObject.activeSelf + " lpos=" + t.localPosition.ToString("F3") + " lrot=" + t.localEulerAngles.ToString("F1") + " lscale=" + t.localScale.ToString("F3") + " comps=" + string.Join(",", t.GetComponents<Component>().Where(c=>c && !(c is Transform)).Select(c => c.GetType().Name)));
        if (depth <= 0) return;
        foreach (Transform c in t) Dump(sb, c, ind + "  ", depth - 1);
    }

    static Bounds Limites(GameObject g)
    {
        var rs = g.GetComponentsInChildren<Renderer>(true);
        Bounds b = new Bounds(g.transform.position, Vector3.zero); bool hay = false;
        foreach (var r in rs) { if (!hay) { b = r.bounds; hay = true; } else b.Encapsulate(r.bounds); }
        return b;
    }

    static string Ruta(Transform t)
    {
        string s = t.name;
        while (t.parent != null) { t = t.parent; s = t.name + "/" + s; }
        return s;
    }
}
