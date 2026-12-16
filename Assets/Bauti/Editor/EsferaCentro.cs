using UnityEngine;
using UnityEditor;

public static class EsferaCentro
{
    [MenuItem("Tepet/aa Oscurecer esfera centro")]
    static void Oscurecer()
    {
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (r.name != "Goal" || !r.transform.parent || r.transform.parent.name != "Elevator") continue;
            var m = r.sharedMaterial;
            Undo.RecordObject(m, "esfera centro");
            Debug.Log("[Centro] antes base=" + m.GetColor("_BaseColor") + " em=" + m.GetColor("_EmissionColor") + " metallic=" + m.GetFloat("_Metallic") + " smooth=" + m.GetFloat("_Smoothness"));
            m.SetColor("_BaseColor", new Color(0.35f, 0.33f, 0.3f, 1f));
            m.SetColor("_EmissionColor", Color.black);
            m.DisableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
            EditorUtility.SetDirty(m);
            AssetDatabase.SaveAssets();
            Selection.activeObject = r.gameObject;
            Debug.Log("[Centro] oscurecida " + m.name);
        }
    }
}
