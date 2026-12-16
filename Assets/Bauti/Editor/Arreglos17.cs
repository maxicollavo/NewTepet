using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;

public static class Arreglos17
{
    static int Poner(UnityEngine.SceneManagement.Scene sc)
    {
        int n = 0;
        foreach (var root in sc.GetRootGameObjects())
            foreach (var s in root.GetComponentsInChildren<Slider>(true))
            {
                string clave = s.name.Contains("Sens") ? "Sensibilidad" : s.name.Contains("Vol") ? "Volumen" : null;
                if (clave == null) continue;
                var a = s.GetComponent<AjusteGuardado>(); if (!a) a = s.gameObject.AddComponent<AjusteGuardado>();
                a.clave = clave; EditorUtility.SetDirty(a); n++;
            }
        return n;
    }

    [MenuItem("Tepet/aa Arreglar 17 (sensibilidad guardada, particulas centro)")]
    static void Arreglar()
    {
        // particulas de la esfera: mismo material que las gemas
        var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Trabajos/Fire/Materials/MAT_Sparks.mat");
        foreach (var r in Object.FindObjectsByType<ParticleSystemRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (r.transform.name == "ParticleGem_Centro" || (r.transform.parent && r.transform.parent.name == "ParticleGem_Centro"))
            { r.sharedMaterial = mat; EditorUtility.SetDirty(r); Debug.Log("[17] material particulas " + r.name); }

        int a = Poner(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        EditorSceneManager.MarkAllScenesDirty();
        EditorSceneManager.SaveOpenScenes();
        var menu = EditorSceneManager.OpenScene("Assets/Scenes/EscenasEstaticas/MenuScene.unity", OpenSceneMode.Additive);
        int b = Poner(menu);
        EditorSceneManager.MarkSceneDirty(menu);
        EditorSceneManager.SaveScene(menu);
        EditorSceneManager.CloseScene(menu, true);
        Debug.Log("[17] sliders: juego " + a + ", menu " + b);
    }
}
