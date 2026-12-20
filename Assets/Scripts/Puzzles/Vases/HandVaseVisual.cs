using UnityEngine;

public class HandVaseVisual : MonoBehaviour
{
    public static HandVaseVisual Instance { get; private set; }

    [System.Serializable]
    public struct HandVaseEntry
    {
        public GameObject vaseRoot;
        public GameObject[] sandLevels;
    }

    [Header("Configuración de Vasijas en Mano")]
    [SerializeField] private HandVaseEntry[] handVases;

    private void Awake()
    {
        Instance = this;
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
    }
}
