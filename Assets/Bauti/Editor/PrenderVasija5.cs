using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;

public static class PrenderVasija5
{
    [MenuItem("Tepet/Vasijas/Prender vasija 5 (3 niveles)")]
    static void Prender()
    {
        var pv = Resources.FindObjectsOfTypeAll<PlateVase>().FirstOrDefault(v => v.gameObject.scene.IsValid() && v.vaseIndex == 4);
        if (pv == null) { Debug.LogError("No esta la vasija 5 en la escena"); return; }
        var root = pv.transform.parent != null ? pv.transform.parent.gameObject : pv.gameObject;
        Undo.RecordObject(root, "Prender vasija 5"); root.SetActive(true);
        Undo.RecordObject(pv.gameObject, "Prender vasija 5"); pv.gameObject.SetActive(true);
        EditorSceneManager.MarkSceneDirty(root.scene);
        EditorSceneManager.SaveScene(root.scene);
        Debug.Log("Vasija 5 prendida en " + root.transform.position);
    }
}
