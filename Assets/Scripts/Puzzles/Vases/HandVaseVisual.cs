using UnityEngine;
using UnityEngine.UI;

public class HandVaseVisual : MonoBehaviour
{
    public static HandVaseVisual Instance { get; private set; }

    [System.Serializable]
    public struct HandVaseEntry
    {
        public GameObject vaseRoot;
        public GameObject[] sandLevels;

        [Header("UI Propia de esta vasija")]
        public GameObject uiContainer;
        [Tooltip("Orden: [0 = Vacío, 1 = Nivel 1, 2 = Nivel 2, 3 = Nivel 3]")]
        public Image[] uiLevelImages;
    }

    [Header("Configuración de Vasijas en Mano")]
    [SerializeField] private HandVaseEntry[] handVases;

    private void Awake()
    {
        Instance = this;
        HideAllVaseUIs();
    }

    private void Update()
    {
        for (int i = 0; i < PlateVase.AllVases.Count; i++)
        {
            if (PlateVase.AllVases[i] != null)
            {
                PlateVase.AllVases[i].TickSandDrain(Time.deltaTime);
            }
        }
    }

    public Transform GetHandVaseTransform(int vaseIndex)
    {
        if (handVases != null && vaseIndex >= 0 && vaseIndex < handVases.Length && handVases[vaseIndex].vaseRoot != null)
        {
            return handVases[vaseIndex].vaseRoot.transform;
        }
        return null;
    }

    public void UpdateHandVase(int vaseIndex, int sandLevel)
    {
        if (handVases == null || handVases.Length == 0) return;

        for (int v = 0; v < handVases.Length; v++)
        {
            bool isCurrentVase = (v == vaseIndex);

            if (handVases[v].vaseRoot != null)
            {
                handVases[v].vaseRoot.SetActive(isCurrentVase);
            }

            if (isCurrentVase && handVases[v].sandLevels != null)
            {
                for (int s = 0; s < handVases[v].sandLevels.Length; s++)
                {
                    if (handVases[v].sandLevels[s] != null)
                    {
                        handVases[v].sandLevels[s].SetActive(s == sandLevel - 1);
                    }
                }
            }
        }
    }

    public void UpdateVaseUI(int vaseIndex, int sandLevel, float normalizedDrainProgress)
    {
        if (handVases == null || handVases.Length == 0) return;

        float currentLevelAlpha = Mathf.Clamp01(1f - normalizedDrainProgress);

        for (int v = 0; v < handVases.Length; v++)
        {
            bool isCurrentVase = (v == vaseIndex);

            if (!isCurrentVase)
            {
                HideSingleVaseUI(v);
                continue;
            }

            if (handVases[v].uiContainer != null && !handVases[v].uiContainer.activeSelf)
            {
                handVases[v].uiContainer.SetActive(true);
            }

            Image[] images = handVases[v].uiLevelImages;
            if (images == null || images.Length == 0) continue;

            for (int i = 0; i < images.Length; i++)
            {
                if (images[i] == null) continue;

                if (i == 0)
                {
                    images[i].gameObject.SetActive(true);
                    SetImageAlpha(images[i], 1f);
                }
                else if (i < sandLevel)
                {
                    images[i].gameObject.SetActive(true);
                    SetImageAlpha(images[i], 1f);
                }
                else if (i == sandLevel)
                {
                    images[i].gameObject.SetActive(true);
                    SetImageAlpha(images[i], currentLevelAlpha);
                }
                else
                {
                    images[i].gameObject.SetActive(false);
                }
            }
        }
    }

    public void HideAllHandVases()
    {
        if (handVases == null) return;

        for (int v = 0; v < handVases.Length; v++)
        {
            if (handVases[v].vaseRoot != null)
            {
                handVases[v].vaseRoot.SetActive(false);
            }
        }

        HideAllVaseUIs();
    }

    public void HideAllVaseUIs()
    {
        if (handVases == null) return;

        for (int v = 0; v < handVases.Length; v++)
        {
            HideSingleVaseUI(v);
        }
    }

    private void HideSingleVaseUI(int vaseIndex)
    {
        if (vaseIndex < 0 || vaseIndex >= handVases.Length) return;

        Image[] images = handVases[vaseIndex].uiLevelImages;
        if (images != null)
        {
            for (int i = 0; i < images.Length; i++)
            {
                if (images[i] != null)
                {
                    images[i].gameObject.SetActive(false);
                }
            }
        }

        if (handVases[vaseIndex].uiContainer != null && handVases[vaseIndex].uiContainer.activeSelf)
        {
            handVases[vaseIndex].uiContainer.SetActive(false);
        }
    }

    private void SetImageAlpha(Image img, float alpha)
    {
        Color c = img.color;
        c.a = alpha;
        img.color = c;
    }
}
