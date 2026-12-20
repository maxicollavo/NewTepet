using UnityEngine;
using UnityEditor;
using System.Linq;

public static class SimularVasijas
{
    static int vasija = 4; // indice (0-4) para probar: la de 3 niveles

    [MenuItem("Tepet/aa Simular: agarrar vasija _F6")]
    static void Agarrar()
    {
        var pv = Object.FindObjectsByType<PlateVase>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(v => v.vaseIndex == vasija);
        if (pv == null) { Debug.LogError("No hay vasija " + vasija); return; }
        if (!pv.gameObject.activeInHierarchy) pv.transform.parent.gameObject.SetActive(true);
        pv.gameObject.SetActive(true);
        var pick = pv.GetComponent<PickToInventory>();
        pick.canBePicked = true;
        pick.Interact();
        Debug.Log("[Sim] agarrada vasija " + vasija + " held=" + (PlateVase.HeldVase ? PlateVase.HeldVase.name : "null"));
    }

    [MenuItem("Tepet/aa Simular: llenar en cascada _F7")]
    static void Llenar()
    {
        var c = Object.FindFirstObjectByType<SandWaterfallInteract>();
        c.Interact();
        Debug.Log("[Sim] llenar -> nivel " + (PlateVase.HeldVase ? PlateVase.HeldVase.sandLevel.ToString() : "sin vasija"));
    }

    [MenuItem("Tepet/aa Simular: apoyar en placa 5 _F8")]
    static void Apoyar()
    {
        var p = GameObject.Find("PressurePlate5");
        var it = p.GetComponent<PressurePlateInteractor>();
        if (it != null) it.Interact(); else Debug.LogError("PressurePlate5 sin PressurePlateInteractor");
        Debug.Log("[Sim] apoyada");
    }

    [MenuItem("Tepet/aa Simular: cambiar vasija a probar")]
    static void Cambiar() { vasija = (vasija + 1) % 5; Debug.Log("[Sim] vasija a probar = " + vasija); }
}
