using UnityEngine;
using UnityEditor;
using System.Linq;

public static class EnfocarVasija
{
    static int i = 0;
    [MenuItem("Tepet/aa Enfocar siguiente vasija _F9")]
    static void Sig()
    {
        SceneVisibilityManager.instance.ShowAll();
        var vs = Object.FindObjectsByType<PlateVase>(FindObjectsInactive.Include, FindObjectsSortMode.None).Select(v => v.transform.parent).OrderBy(t => t.name).ToArray();
        var v = vs[i % vs.Length]; i++;
        var sv = SceneView.lastActiveSceneView;
        sv.orthographic = false;
        var pos = v.position + Vector3.up * 0.4f;
        sv.LookAt(pos, Quaternion.Euler(25, 45 + i * 70, 0), 2.2f, false, true);
        Selection.activeGameObject = v.gameObject;
        sv.Repaint();
        Debug.Log("Enfocada " + v.name + " " + v.position);
    }
}
