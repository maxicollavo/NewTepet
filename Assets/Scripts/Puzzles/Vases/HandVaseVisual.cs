using UnityEngine;

public class HandVaseVisual : MonoBehaviour
{
    public static HandVaseVisual Instance { get; private set; }

    [System.Serializable]
    public struct HandVaseEntry
    {
        public GameObject vaseRoot;      // El mesh de esa vasija en la mano (si tienes los 5)
        public GameObject[] sandLevels;  // Sus 3 hijos de nivel de arena (0, 1 y 2)
    }

    [Header("Configuración de Vasijas en Mano")]
    [SerializeField] private HandVaseEntry[] handVases;

    private void Awake()
    {
        Instance = this;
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
}
