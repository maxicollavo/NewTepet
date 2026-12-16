using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class Arreglos16b
{
    [MenuItem("Tepet/aa Bajar ambiente sala final")]
    static void Bajar()
    {
        int n = 0;
        foreach (var a in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string p = a.name; for (var t = a.transform.parent; t; t = t.parent) p = t.name + "/" + p;
            if (!p.StartsWith("Sala SUBTERRANEA") && !p.StartsWith("CascadaArena")) continue;
            Undo.RecordObject(a, "bajar");
            if (a.clip && a.clip.name.StartsWith("TorchFire")) a.volume = 0.12f;
            else if (a.clip && a.clip.name.StartsWith("CascadaArena")) a.volume = 0.35f;
            else continue;
            EditorUtility.SetDirty(a); n++;
        }
        EditorSceneManager.MarkAllScenesDirty();
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[16b] ambiente sala final bajado: " + n);
    }
}
