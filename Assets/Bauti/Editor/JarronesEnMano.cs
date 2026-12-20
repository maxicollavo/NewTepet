using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Text;
using System.IO;
using System.Collections.Generic;

// Arma las 5 vasijas en la mano (hijas de HandInventory), cada una con su arena,
// y las conecta a HandInventory (entrada Vase) y a HandVaseVisual.
public static class JarronesEnMano
{
    const float TAMANO_EN_MANO = 0.22f;   // tamaño maximo (m) de cada vasija en la mano
    const float INCLINACION = 35f;        // grados que se inclina la boca hacia el jugador

    [MenuItem("Tepet/Vasijas/Armar vasijas en la mano")]
    static void Armar()
    {
        var log = new StringBuilder();
        var inv = Object.FindFirstObjectByType<HandInventory>(FindObjectsInactive.Include);
        var hv = Object.FindFirstObjectByType<HandVaseVisual>(FindObjectsInactive.Include);
        if (inv == null || hv == null) { Debug.LogError("Falta HandInventory o HandVaseVisual"); return; }

        // referencia de posicion y layer: la vasija vieja de la mano (Vase_0) o el Canopo
        Transform refT = inv.transform.Find("Vase_0");
        if (refT == null) refT = inv.transform.Find("Canopo");
        int layer = refT != null ? refT.gameObject.layer : inv.gameObject.layer;
        var refRend = refT != null ? refT.GetComponentInChildren<Renderer>(true) : null;

        // borrar contenedor anterior si ya se corrio
        var viejo = inv.transform.Find("Vasijas_Mano");
        if (viejo != null) Undo.DestroyObjectImmediate(viejo.gameObject);

        var cont = new GameObject("Vasijas_Mano");
        Undo.RegisterCreatedObjectUndo(cont, "Vasijas mano");
        cont.transform.SetParent(inv.transform, false);
        cont.transform.localPosition = refT != null ? refT.localPosition : new Vector3(-0.386f, -0.172f, 0.612f);
        cont.layer = layer;

        // orientacion: parada, con la boca inclinada hacia la camara
        var cam = inv.GetComponentInParent<Camera>(true);
        Transform camT = cam != null ? cam.transform : inv.transform.parent;
        cont.transform.rotation = camT.rotation * Quaternion.Euler(-INCLINACION, 0f, 0f);
        cont.SetActive(false);

        var soHV = new SerializedObject(hv);
        var arr = soHV.FindProperty("handVases");
        arr.arraySize = 5;

        for (int i = 1; i <= 5; i++)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Prefabs/Vasija" + i + "_Pivot.prefab");
            if (prefab == null) { log.AppendLine("falta prefab " + i); continue; }
            var pvPrefab = prefab.GetComponentInChildren<PlateVase>(true);
            if (pvPrefab == null) { log.AppendLine("sin PlateVase " + i); continue; }
            int idx = pvPrefab.vaseIndex;

            // copiar solo la vasija (el objeto con PlateVase) con sus hijos de arena
            var copia = Object.Instantiate(pvPrefab.gameObject);
            copia.name = "VasijaMano_" + i;
            Undo.RegisterCreatedObjectUndo(copia, "Vasijas mano");

            // mapear arenas antes de sacar el componente
            var soPV = new SerializedObject(pvPrefab);
            var sv = soPV.FindProperty("sandVisuals");
            var rutas = new List<string>();
            for (int k = 0; k < sv.arraySize; k++)
            {
                var g = sv.GetArrayElementAtIndex(k).objectReferenceValue as GameObject;
                rutas.Add(g != null ? RutaRel(pvPrefab.transform, g.transform) : null);
            }

            foreach (var c in copia.GetComponentsInChildren<PlateVase>(true)) Object.DestroyImmediate(c);
            foreach (var c in copia.GetComponentsInChildren<PickToInventory>(true)) Object.DestroyImmediate(c);
            foreach (var c in copia.GetComponentsInChildren<Outline>(true)) Object.DestroyImmediate(c);
            foreach (var c in copia.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
            foreach (var c in copia.GetComponentsInChildren<Rigidbody>(true)) Object.DestroyImmediate(c);

            // pivote para centrar la vasija en el contenedor
            var piv = new GameObject("Vasija_" + idx);
            Undo.RegisterCreatedObjectUndo(piv, "Vasijas mano");
            piv.transform.SetParent(cont.transform, false);
            copia.transform.SetParent(piv.transform, false);
            copia.transform.localPosition = Vector3.zero;
            copia.transform.localRotation = Quaternion.identity;

            // escala: que todas midan lo mismo en la mano
            copia.transform.localScale = Vector3.one;
            var b = Limites(copia, piv.transform);
            float max = Mathf.Max(b.size.x, b.size.y, b.size.z);
            float s = max > 0.0001f ? TAMANO_EN_MANO / max : 1f;
            copia.transform.localScale = Vector3.one * s;
            b = Limites(copia, piv.transform);
            copia.transform.localPosition = -b.center;

            foreach (var t in copia.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
            piv.layer = layer;
            if (refRend != null)
                foreach (var r in copia.GetComponentsInChildren<Renderer>(true)) { r.shadowCastingMode = refRend.shadowCastingMode; r.receiveShadows = refRend.receiveShadows; }

            // arenas apagadas al inicio
            var arenas = new List<GameObject>();
            foreach (var ru in rutas)
            {
                var t = ru != null ? copia.transform.Find(ru) : null;
                if (t != null) { t.gameObject.SetActive(false); arenas.Add(t.gameObject); }
                else arenas.Add(null);
            }

            var e = arr.GetArrayElementAtIndex(idx);
            e.FindPropertyRelative("vaseRoot").objectReferenceValue = piv;
            var sl = e.FindPropertyRelative("sandLevels");
            sl.arraySize = arenas.Count;
            for (int k = 0; k < arenas.Count; k++) sl.GetArrayElementAtIndex(k).objectReferenceValue = arenas[k];
            log.AppendLine("Vasija" + i + " idx=" + idx + " escala=" + s.ToString("F4") + " arenas=" + arenas.Count + " (" + string.Join(",", rutas) + ")");
        }
        soHV.ApplyModifiedProperties();

        // HandInventory: una sola entrada Vase -> el contenedor
        var soInv = new SerializedObject(inv);
        var list = soInv.FindProperty("handObjectList");
        for (int i = list.arraySize - 1; i >= 0; i--)
        {
            var k = list.GetArrayElementAtIndex(i).FindPropertyRelative("key");
            if (k.enumNames[k.enumValueIndex] == "Vase") list.DeleteArrayElementAtIndex(i);
        }
        list.arraySize++;
        var nueva = list.GetArrayElementAtIndex(list.arraySize - 1);
        var key = nueva.FindPropertyRelative("key");
        key.enumValueIndex = System.Array.IndexOf(key.enumNames, "Vase");
        nueva.FindPropertyRelative("value").objectReferenceValue = cont;
        soInv.ApplyModifiedProperties();

        // las vasijas viejas de la mano quedan apagadas y renombradas (no se borran)
        for (int i = 0; i < 4; i++)
        {
            var v = inv.transform.Find("Vase_" + i);
            if (v != null) { Undo.RecordObject(v.gameObject, "Vasijas mano"); v.gameObject.SetActive(false); v.name = "zz_viejo_Vase_" + i; }
        }

        EditorSceneManager.MarkSceneDirty(inv.gameObject.scene);
        EditorSceneManager.SaveScene(inv.gameObject.scene);
        log.AppendLine("cont world pos=" + cont.transform.position + " layer=" + LayerMask.LayerToName(layer) + " cam=" + (cam ? cam.name : "-"));
        File.WriteAllText("ver_vasijas_mano.txt", log.ToString());
        Debug.Log("Vasijas en la mano armadas");
    }

    [MenuItem("Tepet/Vasijas/Ver vasijas en la mano (toggle)")]
    static void Toggle()
    {
        var inv = Object.FindFirstObjectByType<HandInventory>(FindObjectsInactive.Include);
        var c = inv != null ? inv.transform.Find("Vasijas_Mano") : null;
        if (c == null) return;
        bool on = !c.gameObject.activeSelf;
        c.gameObject.SetActive(on);
        for (int i = 0; i < c.childCount; i++) c.GetChild(i).gameObject.SetActive(on && i == 0);
        Selection.activeGameObject = c.gameObject;
    }

    static string RutaRel(Transform root, Transform t)
    {
        string s = t.name;
        while (t.parent != null && t.parent != root) { t = t.parent; s = t.name + "/" + s; }
        return s;
    }

    static Bounds Limites(GameObject g, Transform espacio)
    {
        // limites de los renderers en el espacio local de 'espacio'
        var rs = g.GetComponentsInChildren<Renderer>(true);
        bool hay = false; Bounds b = new Bounds();
        foreach (var r in rs)
        {
            if (r.gameObject != g && !r.gameObject.activeSelf) { } // las arenas cuentan igual, estan dentro
            var mf = r.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) continue;
            var mb = mf.sharedMesh.bounds;
            for (int x = -1; x <= 1; x += 2) for (int y = -1; y <= 1; y += 2) for (int z = -1; z <= 1; z += 2)
            {
                var p = mb.center + Vector3.Scale(mb.extents, new Vector3(x, y, z));
                var w = espacio.InverseTransformPoint(r.transform.TransformPoint(p));
                if (!hay) { b = new Bounds(w, Vector3.zero); hay = true; } else b.Encapsulate(w);
            }
        }
        return b;
    }
}
