using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;
using System.Text;

public static class OutlineAhnk
{
    static string Ruta(Transform t) { string s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
    [MenuItem("Tepet/aa Outline ahnk como el resto")]
    static void Hacer()
    {
        var sb = new StringBuilder();
        var todos = Object.FindObjectsByType<Outline>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        var grupos = todos.GroupBy(o => { var so = new SerializedObject(o); return so.FindProperty("outlineColor").colorValue.ToString() + "|" + so.FindProperty("outlineWidth").floatValue + "|" + so.FindProperty("outlineMode").enumValueIndex; }).OrderByDescending(g => g.Count()).ToList();
        foreach (var g in grupos) sb.AppendLine(g.Count() + "x " + g.Key);
        var ref_ = new SerializedObject(grupos[0].First());
        foreach (var o in todos)
        {
            string r = Ruta(o.transform);
            if (!r.Contains("Ahnk")) continue;
            var so = new SerializedObject(o);
            sb.AppendLine("ANTES " + r + " " + so.FindProperty("outlineColor").colorValue + " w=" + so.FindProperty("outlineWidth").floatValue + " mode=" + so.FindProperty("outlineMode").enumValueIndex);
            so.FindProperty("outlineColor").colorValue = ref_.FindProperty("outlineColor").colorValue;
            so.FindProperty("outlineWidth").floatValue = ref_.FindProperty("outlineWidth").floatValue;
            so.FindProperty("outlineMode").enumValueIndex = ref_.FindProperty("outlineMode").enumValueIndex;
            so.ApplyModifiedProperties();
        }
        System.IO.File.WriteAllText("ver_outline_ahnk.txt", sb.ToString());
        EditorSceneManager.MarkAllScenesDirty();
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[OutlineAhnk] listo");
    }
}
