using UnityEngine;
using UnityEditor;
using System.Text;
using System.IO;
using System.Linq;

public static class VerArenas
{
    [MenuItem("Tepet/Vasijas/Ver materiales de arena _F4")]
    static void Ver()
    {
        var sb = new StringBuilder();
        foreach (var g in AssetDatabase.FindAssets("ArenaVasija t:Material")) sb.AppendLine("MAT " + AssetDatabase.GUIDToAssetPath(g));
        for (int i = 1; i <= 5; i++)
        {
            var p = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Prefabs/Vasija" + i + "_Pivot.prefab");
            var pv = p.GetComponentInChildren<PlateVase>(true);
            var so = new SerializedObject(pv); var sv = so.FindProperty("sandVisuals");
            for (int k = 0; k < sv.arraySize; k++)
            {
                var go = sv.GetArrayElementAtIndex(k).objectReferenceValue as GameObject;
                if (!go) { sb.AppendLine("Vasija" + i + " arena" + k + " null"); continue; }
                foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                    sb.AppendLine("Vasija" + i + " " + go.name + "/" + r.name + " -> " + string.Join(",", r.sharedMaterials.Select(m => m ? m.name + "(" + AssetDatabase.GetAssetPath(m) + ")" : "null")));
            }
        }
        var hv = Object.FindFirstObjectByType<HandVaseVisual>(FindObjectsInactive.Include);
        if (hv)
        {
            var so = new SerializedObject(hv); var arr = so.FindProperty("handVases");
            for (int i = 0; i < arr.arraySize; i++)
            {
                var sl = arr.GetArrayElementAtIndex(i).FindPropertyRelative("sandLevels");
                if (sl == null) continue;
                for (int k = 0; k < sl.arraySize; k++)
                {
                    var go = sl.GetArrayElementAtIndex(k).objectReferenceValue as GameObject;
                    if (!go) continue;
                    foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                        sb.AppendLine("Mano" + i + " " + go.name + " -> " + string.Join(",", r.sharedMaterials.Select(m => m ? m.name : "null")));
                }
            }
        }
        File.WriteAllText("ver_arenas.txt", sb.ToString());
        Debug.Log("ver arenas ok");
    }
}
