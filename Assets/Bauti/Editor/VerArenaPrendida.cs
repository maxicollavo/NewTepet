using UnityEngine;
using UnityEditor;
using System.Linq;

public static class VerArenaPrendida
{
    static bool on;
    [MenuItem("Tepet/Vasijas/Ver arena prendida en la vasija 3 (toggle) _F2")]
    static void Toggle()
    {
        var pv = Resources.FindObjectsOfTypeAll<PlateVase>().FirstOrDefault(v => v.gameObject.scene.IsValid() && v.vaseIndex == 2);
        if (pv == null) return;
        on = !on;
        var so = new SerializedObject(pv); var sv = so.FindProperty("sandVisuals");
        for (int k = 0; k < sv.arraySize; k++)
        {
            var g = sv.GetArrayElementAtIndex(k).objectReferenceValue as GameObject;
            if (g) g.SetActive(on && k == sv.arraySize - 1);
        }
        Selection.activeGameObject = pv.gameObject;
        var s = SceneView.lastActiveSceneView;
        s.orthographic = false;
        var rs = pv.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        s.LookAt(b.center, Quaternion.Euler(55, 30, 0), 1.2f, false);
        s.Repaint();
    }
}
