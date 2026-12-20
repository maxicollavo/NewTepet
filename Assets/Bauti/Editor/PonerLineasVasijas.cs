using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Text;
using System.IO;
using System.Collections.Generic;

public static class PonerLineasVasijas
{
    [MenuItem("Tepet/Vasijas/Poner lineas emisivas en las vasijas")]
    static void Poner()
    {
        var sb = new StringBuilder();
        var porIndice = new Dictionary<int, Texture[]>();
        for (int v = 1; v <= 5; v++)
        {
            string ruta = "Assets/Resources/Prefabs/Vasija" + v + "_Pivot.prefab";
            var root = PrefabUtility.LoadPrefabContents(ruta);
            var pv = root.GetComponentInChildren<PlateVase>(true);
            var texs = new List<Texture>();
            for (int k = 1; k <= 3; k++)
            {
                var t = AssetDatabase.LoadAssetAtPath<Texture>("Assets/Bauti/VasijasLineas/Vasija" + v + "_nivel" + k + ".png");
                if (t != null) texs.Add(t);
            }
            porIndice[pv.vaseIndex] = texs.ToArray();

            // material: habilitar emision (en negro, el script la prende)
            var mat = pv.GetComponent<Renderer>().sharedMaterial;
            mat.EnableKeyword("_EMISSION");
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            mat.SetColor("_EmissionColor", Color.black);
            EditorUtility.SetDirty(mat);

            var vl = pv.GetComponent<VasijaLineas>();
            if (vl == null) vl = pv.gameObject.AddComponent<VasijaLineas>();
            vl.vaseIndex = -1;
            vl.lineas = texs.ToArray();
            vl.intensidad = 0.8f;
            PrefabUtility.SaveAsPrefabAsset(root, ruta);
            PrefabUtility.UnloadPrefabContents(root);
            sb.AppendLine("Vasija" + v + " idx=" + pv.vaseIndex + " lineas=" + texs.Count);
        }

        // copias de la mano
        var inv = Object.FindFirstObjectByType<HandInventory>(FindObjectsInactive.Include);
        var cont = inv != null ? inv.transform.Find("Vasijas_Mano") : null;
        if (cont != null)
        {
            foreach (Transform piv in cont)
            {
                if (!piv.name.StartsWith("Vasija_")) continue;
                int idx = int.Parse(piv.name.Substring(7));
                if (piv.childCount == 0) continue;
                var copia = piv.GetChild(0).gameObject;
                var vl = copia.GetComponent<VasijaLineas>();
                if (vl == null) vl = Undo.AddComponent<VasijaLineas>(copia);
                vl.vaseIndex = idx;
                vl.lineas = porIndice.ContainsKey(idx) ? porIndice[idx] : new Texture[0];
                vl.intensidad = 0.8f;
                EditorUtility.SetDirty(vl);
                sb.AppendLine("mano " + piv.name + " lineas=" + vl.lineas.Length);
            }
            EditorSceneManager.MarkSceneDirty(cont.gameObject.scene);
            EditorSceneManager.SaveScene(cont.gameObject.scene);
        }
        AssetDatabase.SaveAssets();
        File.WriteAllText("ver_poner_lineas.txt", sb.ToString());
        Debug.Log("Lineas emisivas puestas");
    }

    [MenuItem("Tepet/Vasijas/Probar lineas (prender nivel maximo en editor)")]
    static void Probar()
    {
        foreach (var vl in Object.FindObjectsByType<VasijaLineas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var r = vl.GetComponent<Renderer>(); var mpb = new MaterialPropertyBlock();
            r.GetPropertyBlock(mpb);
            if (vl.lineas != null && vl.lineas.Length > 0) { mpb.SetTexture("_EmissionMap", vl.lineas[vl.lineas.Length - 1]); mpb.SetColor("_EmissionColor", vl.color * vl.intensidad); }
            r.SetPropertyBlock(mpb);
        }
        SceneView.RepaintAll();
    }
}
