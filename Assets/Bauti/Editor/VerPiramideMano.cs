using UnityEditor;
using UnityEngine;

public static class VerPiramideMano
{
    [MenuItem("Tepet/zz Ver piramide en la mano")]
    static void Ver()
    {
        var sb = new System.Text.StringBuilder();
        string Ruta(Transform t) { string p = t.name; var q = t.parent; while (q) { p = q.name + "/" + p; q = q.parent; } return p; }
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!t.name.ToLower().Contains("arm") || t.parent == null || !t.parent.name.Contains("PyramidCam")) continue;
            sb.AppendLine($"BRAZO {Ruta(t)} activo={t.gameObject.activeSelf} locPos={t.localPosition} locRot={t.localEulerAngles}");
            foreach (var c in t.GetComponentsInChildren<Transform>(true))
            {
                if (c == t) continue;
                var r = c.GetComponent<Renderer>();
                sb.AppendLine($"   {Ruta(c).Replace(Ruta(t), "")} activo={c.gameObject.activeSelf} locPos={c.localPosition} locRot={c.localEulerAngles} locEsc={c.localScale} {(r ? "R:" + r.bounds.size : "")}");
            }
        }
        foreach (var f in Object.FindObjectsByType<FollowMouseClick>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            sb.AppendLine($"TRAZO {Ruta(f.transform)} emisor={(f.emitterObject ? Ruta(f.emitterObject) : "-")}");
        System.IO.File.WriteAllText("ver_piramide.txt", sb.ToString());
        Debug.Log("[Piramide] ver_piramide.txt");
    }

    static Transform Buscar(string ruta) { var go = GameObject.Find(ruta); return go ? go.transform : null; }

    // La piramide no esta en el hueso de la mano: esta suelta en RightArm. La acomodo arriba de la palma.
    [MenuItem("Tepet/zz Piramide sobre la palma (y mostrarla)")]
    static void Palma()
    {
        var arm = GameObject.Find("Camera/PyramidCam/RightArm");
        if (!arm) { Debug.LogWarning("no encuentro RightArm"); return; }
        Transform pir = arm.transform.Find("Hand Pyramid");
        Transform palma = arm.transform.Find("brazoconSkin (3)/Main/Muñeca/Palma");
        Transform dedo = arm.transform.Find("brazoconSkin (3)/Main/Muñeca/Palma/Finger2");
        if (!pir || !palma) { Debug.LogWarning("falta piramide o palma"); return; }
        Undo.RecordObject(pir, "Piramide");
        Undo.RecordObject(pir.gameObject, "Piramide");
        pir.gameObject.SetActive(true);
        Vector3 centro = dedo ? Vector3.Lerp(palma.position, dedo.position, 0.5f) : palma.position;
        var cam = Camera.main.transform;
        // flota apenas arriba de la palma (el pivote de la piramide es su base)
        pir.position = centro + cam.up * 0.06f;
        var anim = pir.GetComponent<PyramidAnimations>();
        if (anim) { Undo.RecordObject(anim, "Piramide"); anim.amplitude = 0.02f; }
        Debug.Log($"[Piramide] palma {centro} -> piramide {pir.localPosition}");
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
    }

    [MenuItem("Tepet/zz Ocultar piramide de la mano")]
    static void Ocultar()
    {
        var arm = GameObject.Find("Camera/PyramidCam/RightArm");
        var pir = arm ? arm.transform.Find("Hand Pyramid") : null;
        if (pir) { Undo.RecordObject(pir.gameObject, "Piramide"); pir.gameObject.SetActive(false); }
    }

    [MenuItem("Tepet/zz Ver trazos")]
    static void Trazos()
    {
        var sb = new System.Text.StringBuilder();
        string Ruta(Transform t) { string p = t.name; var q = t.parent; while (q) { p = q.name + "/" + p; q = q.parent; } return p; }
        foreach (var m in Object.FindObjectsByType<TrackerManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var so = new SerializedObject(m);
            var cam = so.FindProperty("CM_PuzzleCamera").objectReferenceValue as GameObject;
            sb.AppendLine($"MANAGER {Ruta(m.transform)}");
            if (m.trail) sb.AppendLine($"   trail pos={m.trail.transform.position} rot={m.trail.transform.eulerAngles} activo={m.trail.gameObject.activeSelf}");
            if (cam) sb.AppendLine($"   cam pos={cam.transform.position} fwd={cam.transform.forward}");
            foreach (var n in m.GetComponentsInChildren<Node>(true)) { sb.AppendLine($"   nodo {n.name} pos={n.transform.position}"); break; }
            var trs = Object.FindObjectsByType<Tracker>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var t in trs) if (t.manager == m) sb.AppendLine($"   tracker {Ruta(t.transform)} pos={t.transform.position}");
        }
        System.IO.File.WriteAllText("ver_trazos.txt", sb.ToString());
        Debug.Log("[Trazos] ver_trazos.txt");
    }

    [MenuItem("Tepet/zz Piramide punto medio")]
    static void Medio()
    {
        var arm = GameObject.Find("Camera/PyramidCam/RightArm");
        var pir = arm ? arm.transform.Find("Hand Pyramid") : null;
        if (!pir) return;
        Undo.RecordObject(pir, "Piramide");
        pir.localPosition = new Vector3(-0.09f, 0.10f, 0.66f);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
    }

    [MenuItem("Tepet/zz Ver gemas anillos")]
    static void Gemas()
    {
        var sb = new System.Text.StringBuilder();
        string Ruta(Transform t) { string p = t.name; var q = t.parent; while (q) { p = q.name + "/" + p; q = q.parent; } return p; }
        foreach (var l in Object.FindObjectsByType<Laser>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            sb.AppendLine($"LASER {Ruta(l.transform)} mirror={l.mirrorMask.value} winner={l.winnerMask.value}");
            foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                int bit = 1 << c.gameObject.layer;
                if ((l.mirrorMask.value & bit) == 0 && (l.winnerMask.value & bit) == 0) continue;
                sb.AppendLine($"  {((l.mirrorMask.value & bit) != 0 ? "GEMA" : "WIN ")} {Ruta(c.transform)} layer={LayerMask.LayerToName(c.gameObject.layer)}");
                foreach (var r in c.GetComponentsInChildren<Renderer>(true))
                    foreach (var m in r.sharedMaterials) if (m) sb.AppendLine($"      R {r.name} mat={m.name} shader={m.shader.name} emis={(m.HasProperty("_EmissionColor") ? m.GetColor("_EmissionColor").ToString() : "-")} kw={string.Join(",", m.shaderKeywords)}");
                var pr = c.transform.parent;
                if (pr) foreach (Transform h in pr) { var r = h.GetComponent<Renderer>(); var li = h.GetComponent<Light>(); if (h != c.transform && (r || li)) sb.AppendLine($"      hermano {h.name} {(r && r.sharedMaterial ? r.sharedMaterial.name + "/" + r.sharedMaterial.shader.name : "")} {(li ? "LUZ " + li.color + " " + li.intensity + " on=" + li.enabled : "")}"); }
            }
        }
        System.IO.File.WriteAllText("ver_gemas.txt", sb.ToString());
        Debug.Log("[Gemas] ver_gemas.txt");
    }
}
