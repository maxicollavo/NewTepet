using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("Singleton")]
    public GameObject idleCH;
    public GameObject interactCH;

    public static UIManager Instance { get; set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        interactCH.SetActive(false);
    }

    public void ChangeCursorOnInteract(bool OnInteract)
    {
        if (OnInteract)
        {
            interactCH.SetActive(true);
            idleCH.SetActive(false);
        }
        else
        {
            idleCH.SetActive(true);
            interactCH.SetActive(false);
        }
    }
}
