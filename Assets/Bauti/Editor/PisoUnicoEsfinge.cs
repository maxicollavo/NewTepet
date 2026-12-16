using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class PisoUnicoEsfinge
{
    [MenuItem("Tepet/aa Piso unico esfinge")]
    static void Hacer()
    {
        var sala = GameObject.Find("Sala SUBTERRANEA");
        if (!sala) { Debug.LogError("[Piso] no encuentro Sala SUBTERRANEA"); return; }
        int n = 0; BoxCollider muestra = null;
        foreach (var grupo in new[] { "cueva/Pisos", "Piso extra Sala Esfinge" })
        {
            var g = sala.transform.Find(grupo);
            if (!g) { Debug.LogWarning("[Piso] falta " + grupo); continue; }
            foreach (var bc in g.GetComponentsInChildren<BoxCollider>(true))
            {
                if (!muestra) muestra = bc;
                Undo.RecordObject(bc, "piso");
                bc.enabled = false; EditorUtility.SetDirty(bc); n++;
            }
        }
        var go = GameObject.Find("Collider Piso Esfinge");
        if (!go) { go = new GameObject("Collider Piso Esfinge"); Undo.RegisterCreatedObjectUndo(go, "piso"); }
        go.transform.SetParent(null);
        go.transform.SetPositionAndRotation(new Vector3(180.12f, -20.12f, -24.205f), Quaternion.identity);
        go.transform.localScale = Vector3.one;
        var box = go.GetComponent<BoxCollider>(); if (!box) box = go.AddComponent<BoxCollider>();
        box.center = Vector3.zero;
        box.size = new Vector3(39.62f, 1f, 41.37f);   // arriba queda en y = -19.62, igual que las baldosas
        if (muestra) { go.layer = muestra.gameObject.layer; go.tag = muestra.gameObject.tag; box.sharedMaterial = muestra.sharedMaterial; }
        go.isStatic = true;
        EditorSceneManager.MarkAllScenesDirty();
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[Piso] listo: " + n + " colliders de baldosas apagados, 1 collider grande");
    }
}
