using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;

public static class CambiarMatArena
{
    [MenuItem("Tepet/Vasijas/Poner arena M_ArenaVasija (por niveles) _F3")]
    static void Cambiar()
    {
        // M_ArenaVasija corta la arena a una altura (_Fill). Para las arenas por niveles (un mesh por nivel)
        // se usa una copia que no corta nada: cada mesh se ve entero cuando se prende.
        var baseMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Shaders/ArenaVasija/M_ArenaVasija.mat");
        if (baseMat == null) { Debug.LogError("No esta M_ArenaVasija"); return; }
        string rutaNuevo = "Assets/Shaders/ArenaVasija/M_ArenaVasija_Niveles.mat";
        var nuevo = AssetDatabase.LoadAssetAtPath<Material>(rutaNuevo);
        if (nuevo == null) { nuevo = new Material(baseMat); AssetDatabase.CreateAsset(nuevo, rutaNuevo); }
        nuevo.SetFloat("_Fill", 1f); nuevo.SetFloat("_MinY", -1000f); nuevo.SetFloat("_MaxY", 1000f);
        EditorUtility.SetDirty(nuevo);
        var viejos = new[] { AssetDatabase.LoadAssetAtPath<Material>("Assets/Shaders/ArenaVasija/Arena.mat"), baseMat };
        int n = 0;
        for (int i = 1; i <= 5; i++)
        {
            string ruta = "Assets/Resources/Prefabs/Vasija" + i + "_Pivot.prefab";
            var root = PrefabUtility.LoadPrefabContents(ruta);
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                var mats = r.sharedMaterials; bool cambio = false;
                for (int k = 0; k < mats.Length; k++) if (System.Array.IndexOf(viejos, mats[k]) >= 0) { mats[k] = nuevo; cambio = true; n++; }
                if (cambio) r.sharedMaterials = mats;
            }
            PrefabUtility.SaveAsPrefabAsset(root, ruta);
            PrefabUtility.UnloadPrefabContents(root);
        }
        var inv = Object.FindFirstObjectByType<HandInventory>(FindObjectsInactive.Include);
        if (inv != null)
        {
            foreach (var r in inv.GetComponentsInChildren<Renderer>(true))
            {
                var mats = r.sharedMaterials; bool cambio = false;
                for (int k = 0; k < mats.Length; k++) if (System.Array.IndexOf(viejos, mats[k]) >= 0) { mats[k] = nuevo; cambio = true; n++; }
                if (cambio) { Undo.RecordObject(r, "Arena"); r.sharedMaterials = mats; }
            }
            EditorSceneManager.MarkSceneDirty(inv.gameObject.scene);
            EditorSceneManager.SaveScene(inv.gameObject.scene);
        }
        AssetDatabase.SaveAssets(); Debug.Log("M_ArenaVasija_Niveles puesto en " + n + " arenas");
    }
}
