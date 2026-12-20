using UnityEngine;
using UnityEditor;

public static class LlevarJugador
{
    [MenuItem("Tepet/aa Llevar jugador a sala arena _F10")]
    static void Llevar()
    {
        var fps = Object.FindFirstObjectByType<FPSController>();
        if (fps == null) { Debug.LogError("No hay FPSController"); return; }
        var cc = fps.GetComponent<CharacterController>();
        if (cc) cc.enabled = false;
        fps.transform.position = new Vector3(170.5f, -18.4f, -27f);
        fps.transform.rotation = Quaternion.Euler(0, 0, 0);
        if (cc) cc.enabled = true;
        Physics.SyncTransforms();
        Debug.Log("Jugador en sala arena");
    }
}
