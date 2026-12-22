using UnityEngine;

public class HandVaseUIVisual : MonoBehaviour
{
    public static HandVaseUIVisual Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        HideUI();
    }

    public void UpdateVaseUI(int sandLevel, float normalizedDrainProgress)
    {
        if (PlateVase.HeldVase != null)
        {
            PlateVase.HeldVase.UpdateOwnUI(sandLevel, normalizedDrainProgress);
        }
    }

    public void HideUI()
    {
        for (int i = 0; i < PlateVase.AllVases.Count; i++)
        {
            if (PlateVase.AllVases[i] != null)
            {
                PlateVase.AllVases[i].HideOwnUI();
            }
        }
    }
}