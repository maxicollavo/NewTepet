using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class ArreglarManoDerecha
{
    [MenuItem("Tepet/aa Arreglar mano derecha (root motion)")]
    static void Arreglar()
    {
        int n = 0;
        foreach (var a in Object.FindObjectsOfType<Animator>(true))
        {
            if (!a.gameObject.name.StartsWith("brazoconSkin")) continue;
            if (!a.transform.parent || a.transform.parent.name != "RightArm") continue;
            Undo.RecordObject(a, "root motion off");
            a.applyRootMotion = false;
            EditorUtility.SetDirty(a);
            PrefabUtility.RecordPrefabInstancePropertyModifications(a);
            n++;
            Debug.Log("[Mano] root motion apagado en " + a.name);
        }
        EditorSceneManager.MarkAllScenesDirty();
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[Mano] listo n=" + n);
    }
}
