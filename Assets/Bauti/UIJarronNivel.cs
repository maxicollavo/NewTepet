using UnityEngine;
using UnityEngine.UI;

// Muestra en pantalla cuanta arena tiene la vasija que el jugador lleva en la mano.
// Solo lee el estado (PickedObjData + PlateVase.HeldVase), no cambia nada del puzzle.
public class UIJarronNivel : MonoBehaviour
{
    [SerializeField] private Image imagen;
    [Tooltip("0 = vacio, 1..4 = niveles")]
    [SerializeField] private Sprite[] niveles;
    [SerializeField] private float fade = 6f;

    private CanvasGroup grupo;
    private int ultimoNivel = -1;

    private void Awake()
    {
        if (imagen == null) imagen = GetComponentInChildren<Image>(true);
        grupo = imagen.GetComponent<CanvasGroup>();
        if (grupo == null) grupo = imagen.gameObject.AddComponent<CanvasGroup>();
        grupo.alpha = 0f;
    }

    private void Update()
    {
        bool tiene = PickedObjData.Instance != null
                     && PickedObjData.Instance.WasPicked(ObjectsToPick.Vase)
                     && PlateVase.HeldVase != null;

        if (tiene)
        {
            int n = Mathf.Clamp(PlateVase.HeldVase.sandLevel, 0, niveles.Length - 1);
            if (n != ultimoNivel && niveles.Length > 0)
            {
                imagen.sprite = niveles[n];
                ultimoNivel = n;
            }
        }
        else ultimoNivel = -1;

        grupo.alpha = Mathf.MoveTowards(grupo.alpha, tiene ? 1f : 0f, Time.deltaTime * fade);
    }
}
