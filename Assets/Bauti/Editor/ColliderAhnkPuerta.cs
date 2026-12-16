using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class ColliderAhnkPuerta
{
    [MenuItem("Tepet/aa Agrandar collider ahnk puerta")]
    static void Agrandar()
    {
        foreach (var tm in Object.FindObjectsByType<TrackerManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (tm.name != "DoorTrackerManager") continue;
            var lista = new SerializedObject(tm).FindProperty("interactors");
            for (int i = 0; i < lista.arraySize; i++)
            {
                var pi = lista.GetArrayElementAtIndex(i).objectReferenceValue as Component;
                if (!pi) continue;
                var bc = pi.GetComponent<BoxCollider>();
                if (!bc) continue;
                Undo.RecordObject(bc, "collider ahnk");
                var antes = bc.size;
                // mas grande en todas las direcciones (sobre todo de frente, que es donde apunta el jugador)
                bc.size = new Vector3(antes.x * 1.8f, antes.y * 1.8f, antes.z * 1.8f);
                EditorUtility.SetDirty(bc);
                Debug.Log("[Ahnk] " + pi.name + " collider " + antes + " -> " + bc.size);
            }
        }
        EditorSceneManager.MarkAllScenesDirty();
        EditorSceneManager.SaveOpenScenes();
    }
}
