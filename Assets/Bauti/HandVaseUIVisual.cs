using UnityEngine;
using UnityEngine.UI;

public class HandVaseUIVisual : MonoBehaviour
{
    public static HandVaseUIVisual Instance { get; private set; }

    [Header("Objeto padre de la UI del jarrón en el Canvas")]
    [SerializeField] private GameObject uiContainer;

    [Header("Imágenes UI en orden (Element 0 = JarronUI_0, 1 = Nivel 1, 2 = Nivel 2, 3 = Nivel 3)")]
    [SerializeField] private Image[] uiLevelImages;

    [Header("UI nueva de Valen (Base, Nivel 1, Nivel 2, Nivel 3) segun cuantos niveles tiene la vasija")]
    [SerializeField] private Sprite[] spritesVasija1Nivel;    // FULL  (vasijas 1 y 2)
    [SerializeField] private Sprite[] spritesVasija2Niveles;  // HALF  (vasijas 3 y 4)
    [SerializeField] private Sprite[] spritesVasija3Niveles;  // THREE (vasija 5)
    private int layoutActual = -1;

    private void Awake()
    {
        Instance = this;
        HideUI();
    }

    public void UpdateVaseUI(int sandLevel, float normalizedDrainProgress)
    {
        if (PlateVase.HeldVase != null) AplicarLayout(PlateVase.HeldVase.maxSandLevel);

        if (uiContainer != null && !uiContainer.activeSelf)
        {
            uiContainer.SetActive(true);
        }

        if (uiLevelImages == null || uiLevelImages.Length == 0) return;

        float currentLevelAlpha = Mathf.Clamp01(1f - normalizedDrainProgress);

        for (int i = 0; i < uiLevelImages.Length; i++)
        {
            if (uiLevelImages[i] == null) continue;

            if (i == 0)
            {
                uiLevelImages[i].gameObject.SetActive(true);
                SetImageAlpha(uiLevelImages[i], 1f);
            }
            else if (i < sandLevel)
            {
                uiLevelImages[i].gameObject.SetActive(true);
                SetImageAlpha(uiLevelImages[i], 1f);
            }
            else if (i == sandLevel)
            {
                uiLevelImages[i].gameObject.SetActive(true);
                SetImageAlpha(uiLevelImages[i], currentLevelAlpha);
            }
            else
            {
                uiLevelImages[i].gameObject.SetActive(false);
            }
        }
    }

    public void HideUI()
    {
        if (uiLevelImages != null)
        {
            for (int i = 0; i < uiLevelImages.Length; i++)
            {
                if (uiLevelImages[i] != null)
                {
                    uiLevelImages[i].gameObject.SetActive(false);
                }
            }
        }

        if (uiContainer != null && uiContainer.activeSelf)
        {
            uiContainer.SetActive(false);
        }
    }

    // cambia los dibujos de la UI segun la vasija que se tiene en la mano (1, 2 o 3 niveles)
    private void AplicarLayout(int maxNiveles)
    {
        if (maxNiveles == layoutActual || uiLevelImages == null) return;
        Sprite[] set = maxNiveles <= 1 ? spritesVasija1Nivel : maxNiveles == 2 ? spritesVasija2Niveles : spritesVasija3Niveles;
        if (set == null || set.Length == 0) return;
        layoutActual = maxNiveles;
        for (int i = 0; i < uiLevelImages.Length && i < set.Length; i++)
            if (uiLevelImages[i] != null && set[i] != null) uiLevelImages[i].sprite = set[i];
    }

    private void SetImageAlpha(Image img, float alpha)
    {
        Color c = img.color;
        c.a = alpha;
        img.color = c;
    }
}
