using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class ParticulasCentro
{
    // copia las particulas de una gema adentro de la esfera del medio (Goal), en dorado y apagadas.
    // Se prenden solas cuando el laser le pega y ganas. Se pueden editar como las de las gemas.
    [MenuItem("Tepet/aa Poner particulas esfera centro")]
    static void Poner()
    {
        GameObject goal = null;
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (r.name == "Goal" && r.transform.parent && r.transform.parent.name == "Elevator") goal = r.gameObject;
        ParticleSystem gema = null;
        foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (ps.name.Contains("ParticleGem_Verde")) gema = ps;
        if (!goal || !gema) { Debug.LogError("[Centro] falta Goal o la gema"); return; }
        var viejo = goal.transform.Find("ParticleGem_Centro");
        if (viejo) Undo.DestroyObjectImmediate(viejo.gameObject);

        var copia = Object.Instantiate(gema.gameObject, goal.transform.position, gema.transform.rotation);
        copia.name = "ParticleGem_Centro";
        Undo.RegisterCreatedObjectUndo(copia, "particulas centro");
        copia.transform.SetParent(goal.transform, true);
        var dorado = new Color(1f, 0.75f, 0.25f);
        foreach (var p in copia.GetComponentsInChildren<ParticleSystem>(true))
        {
            var main = p.main; main.startColor = dorado;
            var col = p.colorOverLifetime;
            if (col.enabled)
            {
                var g = new Gradient();
                g.SetKeys(new[] { new GradientColorKey(dorado, 0f), new GradientColorKey(dorado, 1f) },
                          new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
                col.color = g;
            }
            var rend = p.GetComponent<ParticleSystemRenderer>();
            if (rend && rend.sharedMaterial)
            {
                // material propio en dorado (no toca el de la gema)
                var m = new Material(rend.sharedMaterial) { name = rend.sharedMaterial.name + "_Centro" };
                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", dorado);
                if (m.HasProperty("_Color")) m.SetColor("_Color", dorado);
                if (m.HasProperty("_TintColor")) m.SetColor("_TintColor", dorado);
                if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", dorado * 2f);
                string ruta = "Assets/Bauti/" + m.name + ".mat";
                AssetDatabase.CreateAsset(m, AssetDatabase.GenerateUniqueAssetPath(ruta));
                rend.sharedMaterial = m;
            }
        }
        copia.SetActive(false);
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = copia;
        EditorSceneManager.MarkAllScenesDirty();
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[Centro] particulas puestas en Goal (apagadas hasta ganar)");
    }
}
