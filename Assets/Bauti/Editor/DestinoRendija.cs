using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class DestinoRendija
{
    [MenuItem("Tepet/Nivel 1/Poner destino del escarabajo en la rendija")]
    static void Poner()
    {
        var g = Object.FindFirstObjectByType<GuiaEscarabajo>(FindObjectsInactive.Include);
        if (g == null || g.destino == null) { Debug.LogError("Falta GuiaEscarabajo o DestinoEscarabajo"); return; }
        Undo.RecordObject(g.destino, "Destino rendija");
        // rendija del costado del boton (posicion que paso Bauti); Z en la cara de la pared
        float caraZ = 244.55f;
        g.destino.position = new Vector3(175.114f, 2.978f, caraZ);
        g.profundidadRendija = caraZ - 243.8247f;
        EditorUtility.SetDirty(g);
        EditorSceneManager.MarkSceneDirty(g.gameObject.scene);
        EditorSceneManager.SaveScene(g.gameObject.scene);
        Debug.Log("Destino en la rendija: " + g.destino.position + " profundidad " + g.profundidadRendija);
    }
}
