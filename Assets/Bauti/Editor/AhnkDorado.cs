using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class AhnkDorado
{
    static string Ruta(Transform t) { string s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
    [MenuItem("Tepet/aa Ahnk dorado")]
    static void Poner()
    {
        Material[] ref_ = null;
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (r.name == "CirculoFigure" && r.sharedMaterials.Length > 0 && r.sharedMaterials[0] && r.sharedMaterials[0].name == "Gold") { ref_ = r.sharedMaterials; break; }
        if (ref_ == null) { Debug.LogError("[Ahnk] no encontre CirculoFigure con Gold"); return; }
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (r.name != "DoorFigure" && r.name != "CajaFigure") continue;
            if (!Ruta(r.transform).Contains("Ahnk")) continue;
            var ms = r.sharedMaterials;
            string antes = string.Join(",", System.Array.ConvertAll(ms, m => m ? m.name + "(" + AssetDatabase.GetAssetPath(m) + ")" : "null"));
            for (int i = 0; i < ms.Length && i < ref_.Length; i++) ms[i] = ref_[i];
            Undo.RecordObject(r, "Ahnk dorado");
            r.sharedMaterials = ms;
            EditorUtility.SetDirty(r);
            Debug.Log("[Ahnk] " + Ruta(r.transform) + " antes: " + antes);
        }
        EditorSceneManager.MarkAllScenesDirty();
        EditorSceneManager.SaveOpenScenes();
    }

    static void Mirar(string nombre)
    {
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (r.name == nombre && Ruta(r.transform).Contains("Ahnk"))
            {
                Selection.activeGameObject = r.gameObject;
                var sv = SceneView.lastActiveSceneView;
                if (sv) { sv.FrameSelected(); sv.Repaint(); }
                return;
            }
    }
    [MenuItem("Tepet/aa Mirar ahnk puerta")] static void MirarPuerta() => Mirar("DoorFigure");
    [MenuItem("Tepet/aa Mirar ahnk caja")] static void MirarCaja() => Mirar("CajaFigure");
    [MenuItem("Tepet/aa Mirar circulo")] static void MirarCirculo() { foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (r.name == "CirculoFigure") { Selection.activeGameObject = r.gameObject; SceneView.lastActiveSceneView?.FrameSelected(); return; } }
}
