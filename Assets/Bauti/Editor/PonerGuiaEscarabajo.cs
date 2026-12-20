using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public static class PonerGuiaEscarabajo
{
    [MenuItem("Tepet/Nivel 1/Poner escarabajo guia en el boton escondido")]
    static void Poner()
    {
        var boton = Object.FindFirstObjectByType<FakeButtonBehaviour>(FindObjectsInactive.Include);
        if (boton == null) { Debug.LogError("No encontre FakeButtonBehaviour"); return; }
        var t = boton.transform;
        var r = boton.GetComponent<Renderer>();
        var c = r != null ? r.bounds.center : t.position;
        float ext = r != null ? r.bounds.extents.z : 0.7f;

        // la pared del boton mira hacia +Z (hacia la sala donde arranca el jugador)
        Vector3 n = Vector3.forward;
        Vector3 caraBoton = new Vector3(c.x, c.y, c.z + ext);

        foreach (var nombre in new[] { "SalidaEscarabajo", "DestinoEscarabajo" })
        {
            var v = t.Find(nombre); if (v != null) Object.DestroyImmediate(v.gameObject);
        }
        var destino = new GameObject("DestinoEscarabajo").transform;
        Undo.RegisterCreatedObjectUndo(destino.gameObject, "Escarabajo guia");
        destino.SetParent(t, true);
        destino.position = caraBoton;

        var salida = new GameObject("SalidaEscarabajo").transform;
        Undo.RegisterCreatedObjectUndo(salida.gameObject, "Escarabajo guia");
        salida.SetParent(t, true);
        // rendija al costado, del lado contrario a las velas, un poco mas abajo
        Vector3 pos = caraBoton + Vector3.left * 1.0f - Vector3.up * 0.35f;
        if (Physics.Raycast(pos + n * 0.6f, -n, out var hit, 1.2f, ~0, QueryTriggerInteraction.Ignore)) pos = hit.point;
        salida.position = pos;

        var g = boton.GetComponent<GuiaEscarabajo>();
        if (g == null) g = Undo.AddComponent<GuiaEscarabajo>(boton.gameObject);
        g.salida = salida;
        g.destino = destino;
        g.normalPared = n;
        g.escarabajoPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Assets/EgyptAssets/Escarabajo Jugador/Escarabajo Jugador.prefab");
        EditorUtility.SetDirty(g);

        EditorSceneManager.MarkSceneDirty(boton.gameObject.scene);
        EditorSceneManager.SaveScene(boton.gameObject.scene);
        Selection.activeGameObject = salida.gameObject;
        File.WriteAllText("ver_guia.txt", "cara=" + caraBoton + " salida=" + salida.position + " hit=" + (hit.collider ? hit.collider.name : "-"));
        Debug.Log("Escarabajo guia puesto. Podes mover SalidaEscarabajo / DestinoEscarabajo a mano.");
    }
}
