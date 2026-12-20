using UnityEngine;
using UnityEngine.UI;

public class HandVaseUIVisual : MonoBehaviour
{
    public static HandVaseUIVisual Instance { get; private set; }

    [Header("Objeto padre de la UI del jarrón en el Canvas")]
    [SerializeField] private GameObject uiContainer;

    [Header("Imágenes UI en orden (Element 0 = JarronUI_0, 1 = Nivel 1, 2 = Nivel 2, 3 = Nivel 3)")]
    [SerializeField] private Image[] uiLevelImages;

    private void Awake()
    {
        Instance = this;
        HideUI();
    }

    public void UpdateVaseUI(int sandLevel, float normalizedDrainProgress)
    {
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

    private void SetImageAlpha(Image img, float alpha)
    {
        Color c = img.color;
        c.a = alpha;
        img.color = c;
    }
}
