using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using System.Text;

public static class Diag17b
{
    static string Ruta(Transform t) { if (!t) return "null"; string s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
    static void Sliders(UnityEngine.SceneManagement.Scene sc, StringBuilder sb)
    {
        foreach (var root in sc.GetRootGameObjects())
            foreach (var s in root.GetComponentsInChildren<Slider>(true))
            {
                sb.AppendLine("SLIDER " + sc.name + " :: " + Ruta(s.transform) + " min=" + s.minValue + " max=" + s.maxValue + " val=" + s.value + " whole=" + s.wholeNumbers);
                for (int i = 0; i < s.onValueChanged.GetPersistentEventCount(); i++)
                    sb.AppendLine("    -> " + (s.onValueChanged.GetPersistentTarget(i) ? s.onValueChanged.GetPersistentTarget(i).name + " (" + s.onValueChanged.GetPersistentTarget(i).GetType().Name + ")" : "null") + "." + s.onValueChanged.GetPersistentMethodName(i));
            }
    }
    [MenuItem("Tepet/aa Diag 17b (sliders, cocodrilo)")]
    static void Ver()
    {
        var sb = new StringBuilder();
        foreach (var n in new[] { "LizardPuzzleRoom/Table/Interactor", "BeetlePuzzleRoom/Table/Interactor" })
        {
            var go = GameObject.Find(n); if (!go) { sb.AppendLine("no " + n); continue; }
            var o = go.GetComponent<Outline>(); var so = new SerializedObject(o);
            sb.AppendLine("OUT " + n + " en=" + o.enabled + " color=" + so.FindProperty("outlineColor").colorValue + " w=" + so.FindProperty("outlineWidth").floatValue + " mode=" + so.FindProperty("outlineMode").enumValueIndex + " renderers=" + go.GetComponentsInChildren<Renderer>(true).Length + " coll=" + go.GetComponent<Collider>().bounds.size + " layer=" + LayerMask.LayerToName(go.layer));
            foreach (var r in go.GetComponentsInChildren<Renderer>(true)) sb.AppendLine("    R " + Ruta(r.transform) + " en=" + r.enabled + " act=" + r.gameObject.activeInHierarchy);
            var pi = go.GetComponent<PuzzleInteractor>(); var sp = new SerializedObject(pi).GetIterator(); bool e = true;
            while (sp.NextVisible(e)) { e = false; if (sp.propertyType == SerializedPropertyType.ObjectReference) sb.AppendLine("    PI " + sp.name + " -> " + (sp.objectReferenceValue ? sp.objectReferenceValue.name : "null")); }
        }
        Sliders(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), sb);
        var menu = EditorSceneManager.OpenScene("Assets/Scenes/EscenasEstaticas/MenuScene.unity", OpenSceneMode.Additive);
        Sliders(menu, sb);
        EditorSceneManager.CloseScene(menu, true);
        System.IO.File.WriteAllText("ver_diag17b.txt", sb.ToString());
        Debug.Log("[Diag17b] listo");
    }
}
