using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class PonerLineasEsfera
{
    const string ruta = "Assets/Art/Assets/bola de vidrio/bola y mats/Esfera UN solo mat/Esfera_Lineas_Emissive.png";
    [MenuItem("Tepet/aa Poner lineas esferas")]
    static void Poner()
    {
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(ruta);
        if (!tex) { Debug.LogError("[Lineas] no esta la textura"); return; }
        foreach (var pm in Object.FindObjectsByType<SpherePuzzleManager>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { var s2 = new SerializedObject(pm); s2.FindProperty("lineasEmision").objectReferenceValue = tex; s2.ApplyModifiedProperties(); Debug.Log("[Lineas] manager " + pm.name); }
        foreach (var rs in Object.FindObjectsByType<RotateSphere>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var so = new SerializedObject(rs);
            so.FindProperty("lineasEmision").objectReferenceValue = tex;
            so.ApplyModifiedProperties();
            Debug.Log("[Lineas] puesta en " + rs.name);
        }
        EditorSceneManager.MarkAllScenesDirty();
        EditorSceneManager.SaveOpenScenes();
    }

    // Prende/apaga las lineas en el material compartido, solo para verlas en el editor
    static Texture emisionVieja;
    [MenuItem("Tepet/aa Ver lineas prendidas (toggle)")]
    static void Toggle()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Assets/bola de vidrio/bola y mats/Esfera UN solo mat/EsferaMAT.mat");
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(ruta);
        if (mat.GetTexture("_EmissionMap") != tex)
        {
            EditorPrefs.SetString("LineasEmisionVieja", AssetDatabase.GetAssetPath(mat.GetTexture("_EmissionMap")));
            mat.SetTexture("_EmissionMap", tex); mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", new Color(1f, 0.75f, 0.2f) * 3f);
            Debug.Log("[Lineas] PRENDIDAS en el editor (volve a tocar el menu para apagarlas)");
        }
        else
        {
            var vieja = AssetDatabase.LoadAssetAtPath<Texture>(EditorPrefs.GetString("LineasEmisionVieja", ""));
            mat.SetTexture("_EmissionMap", vieja); mat.SetColor("_EmissionColor", Color.black); mat.DisableKeyword("_EMISSION");
            Debug.Log("[Lineas] apagadas");
        }
        EditorUtility.SetDirty(mat);
        SceneView.RepaintAll();
    }
}
