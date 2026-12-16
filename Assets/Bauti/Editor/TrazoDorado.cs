using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Text;

public static class TrazoDorado
{
    static string Ruta(Transform t) { string s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
    static Renderer PathPuerta()
    {
        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (r.name == "Path" && Ruta(r.transform).Contains("EnterLevel_Door") && Ruta(r.transform).Contains("Ahnk")) return r;
        return null;
    }

    [MenuItem("Tepet/aa Ver trazo ahnk puerta")]
    static void Ver()
    {
        var sb = new StringBuilder();
        var r = PathPuerta();
        sb.AppendLine("path " + (r ? Ruta(r.transform) : "null"));
        if (r) foreach (var m in r.sharedMaterials)
        {
            if (!m) continue;
            var s = m.shader;
            sb.AppendLine("MAT " + m.name + " " + AssetDatabase.GetAssetPath(m) + " shader=" + s.name + " " + AssetDatabase.GetAssetPath(s));
            for (int i = 0; i < s.GetPropertyCount(); i++)
            {
                var n = s.GetPropertyName(i); var ty = s.GetPropertyType(i); string v;
                switch (ty)
                {
                    case UnityEngine.Rendering.ShaderPropertyType.Color: v = m.GetColor(n).ToString(); break;
                    case UnityEngine.Rendering.ShaderPropertyType.Float: case UnityEngine.Rendering.ShaderPropertyType.Range: v = m.GetFloat(n).ToString(); break;
                    case UnityEngine.Rendering.ShaderPropertyType.Texture: var t = m.GetTexture(n); v = t ? t.name : "-"; break;
                    default: v = m.GetVector(n).ToString(); break;
                }
                sb.AppendLine("   " + n + " (" + s.GetPropertyDescription(i) + ") " + ty + " = " + v);
            }
        }
        // quien mas usa ese material
        if (r && r.sharedMaterial)
            foreach (var o in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                foreach (var m in o.sharedMaterials) if (m == r.sharedMaterial) sb.AppendLine("USA " + Ruta(o.transform));
        System.IO.File.WriteAllText("ver_trazo.txt", sb.ToString());
        Debug.Log("[Trazo] ver_trazo.txt");
    }

    // copia del material del trazado que rellena en dorado, solo para el ankh de la puerta
    [MenuItem("Tepet/aa Trazo dorado ahnk puerta")]
    static void Hacer()
    {
        var r = PathPuerta();
        if (!r) { Debug.LogError("[Trazo] no encuentro el Path del ankh de la puerta"); return; }
        var orig = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Assets/EgyptAssets/Jeroglificos/JeroglificoDeArriba.mat");
        const string ruta = "Assets/Art/Assets/EgyptAssets/Jeroglificos/JeroglificoDeArriba_Dorado.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (!mat) { mat = new Material(orig); AssetDatabase.CreateAsset(mat, ruta); }
        mat.CopyPropertiesFromMaterial(orig);
        mat.SetColor("_FillingColor", orig.GetColor("_GoldColor"));
        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssets();
        Undo.RecordObject(r, "trazo dorado");
        r.sharedMaterial = mat;
        EditorUtility.SetDirty(r);
        EditorSceneManager.MarkAllScenesDirty();
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[Trazo] ankh de la puerta con relleno dorado");
    }
}
