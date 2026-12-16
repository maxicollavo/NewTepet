using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Text;
using System.Linq;

public static class Arreglos16d
{
    static string Ruta(Transform t) { if (!t) return "null"; string s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }

    [MenuItem("Tepet/aa Ver antorchas")]
    static void VerAntorchas()
    {
        var sb = new StringBuilder();
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string n = t.name.ToLower();
            if (!(n.Contains("antorcha") || n.Contains("torch"))) continue;
            if (t.parent && (t.parent.name.ToLower().Contains("antorcha") || t.parent.name.ToLower().Contains("torch"))) continue; // solo la raiz de cada antorcha
            var ps = t.GetComponentsInChildren<ParticleSystem>(true);
            var tfe = t.GetComponentsInChildren<TorchFireEffect>(true);
            var luz = t.GetComponentsInChildren<Light>(true);
            var au = t.GetComponentsInChildren<AudioSource>(true);
            sb.AppendLine($"{Ruta(t)} pos={t.position} act={t.gameObject.activeInHierarchy} hijos={t.childCount} particulas={ps.Length}({string.Join(",", ps.Select(p => p.name + (p.gameObject.activeInHierarchy ? "" : "-off")))}) fireFx={tfe.Length} luces={luz.Length} audio={au.Length}");
        }
        System.IO.File.WriteAllText("ver_antorchas.txt", sb.ToString());
        Debug.Log("[Antorchas] listo");
    }

    [MenuItem("Tepet/aa Arreglar 16d (lineas esfera, outlines prefabs)")]
    static void Arreglar()
    {
        // lineas de las esferas: mismo color y brillo que los simbolos
        var col = new Color(1f, 0.792f, 0f);
        foreach (var rs in Object.FindObjectsByType<RotateSphere>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        { var so = new SerializedObject(rs); so.FindProperty("colorLineas").colorValue = col; so.FindProperty("intensidadLineas").floatValue = 1.2f; so.ApplyModifiedProperties(); }
        foreach (var pm in Object.FindObjectsByType<SpherePuzzleManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        { var so = new SerializedObject(pm); so.FindProperty("colorLineas").colorValue = col; so.FindProperty("intensidadLineas").floatValue = 1.2f; so.ApplyModifiedProperties(); }

        // outlines de los prefabs (los objetos de la balanza se crean de prefabs y venian en blanco)
        var amarillo = new Color(1f, 0.98f, 0.404f, 1f);
        int n = 0; var sb = new StringBuilder();
        foreach (var g in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            string ruta = AssetDatabase.GUIDToAssetPath(g);
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(ruta);
            if (!go || go.GetComponentsInChildren<Outline>(true).Length == 0) continue;
            var raiz = PrefabUtility.LoadPrefabContents(ruta);
            bool cambio = false;
            foreach (var o in raiz.GetComponentsInChildren<Outline>(true))
            {
                var so = new SerializedObject(o);
                var c = so.FindProperty("outlineColor"); var w = so.FindProperty("outlineWidth");
                if (c != null && c.colorValue != amarillo) { c.colorValue = amarillo; cambio = true; }
                if (w != null && !Mathf.Approximately(w.floatValue, 5f)) { w.floatValue = 5f; cambio = true; }
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            if (cambio) { PrefabUtility.SaveAsPrefabAsset(raiz, ruta); n++; sb.AppendLine(ruta); }
            PrefabUtility.UnloadPrefabContents(raiz);
        }
        System.IO.File.WriteAllText("ver_prefabs_outline.txt", n + " prefabs\n" + sb);
        EditorSceneManager.MarkAllScenesDirty();
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[16d] listo, prefabs: " + n);
    }
}
