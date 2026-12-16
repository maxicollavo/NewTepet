using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class PonerAnillosDespiertan
{
    [MenuItem("Tepet/aa Poner anillos despiertan")]
    static void Poner()
    {
        var rm = Object.FindObjectsByType<RingPuzzleManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        var mesa = Object.FindObjectsByType<RingPuzzleController>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (rm.Length == 0) { Debug.LogError("[Anillos] falta RingPuzzleManager"); return; }
        var ad = rm[0].GetComponent<AnillosDespiertan>();
        if (!ad) ad = Undo.AddComponent<AnillosDespiertan>(rm[0].gameObject);
        ad.ringManager = rm[0];
        ad.retrasoInicio = 2.5f;
        if (mesa.Length > 0) ad.mesa = mesa[0].GetComponent<BoxCollider>();
        EditorUtility.SetDirty(ad);
        foreach (var w in Object.FindObjectsByType<BeetleLizardOnWin>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var so = new SerializedObject(w);
            bool esEscarabajo = w.name.StartsWith("Beetle");
            so.FindProperty("activaLaser").boolValue = esEscarabajo;
            so.FindProperty("anillos").objectReferenceValue = esEscarabajo ? null : ad;
            so.ApplyModifiedProperties();
            Debug.Log("[Anillos] " + w.name + (esEscarabajo ? " -> prende el laser" : " -> anillos"));
        }
        EditorSceneManager.MarkAllScenesDirty();
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[Anillos] listo, mesa=" + (ad.mesa ? ad.mesa.name : "null"));
    }
}
