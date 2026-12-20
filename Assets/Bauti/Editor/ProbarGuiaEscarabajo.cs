using UnityEngine;
using UnityEditor;

public static class ProbarGuiaEscarabajo
{
    [MenuItem("Tepet/Nivel 1/Probar escarabajo guia (Play) _F5")]
    static void Probar()
    {
        var g = Object.FindFirstObjectByType<GuiaEscarabajo>();
        var fps = Object.FindFirstObjectByType<FPSController>();
        if (g == null || fps == null) { Debug.LogError("Falta GuiaEscarabajo o jugador (hay que estar en Play)"); return; }
        var cc = fps.GetComponent<CharacterController>();
        if (cc) cc.enabled = false;
        var d = g.destino != null ? g.destino.position : g.transform.position;
        var pos = d + g.normalPared.normalized * 9f; pos.y = fps.transform.position.y;
        fps.transform.position = new Vector3(pos.x, d.y - 0.6f, pos.z);
        fps.transform.rotation = Quaternion.LookRotation(-g.normalPared, Vector3.up);
        if (cc) cc.enabled = true;
        Physics.SyncTransforms();
        g.Probar();
        Debug.Log("Probando escarabajo guia");
    }
}
