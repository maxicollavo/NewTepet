using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SarcoInteract : MonoBehaviour, Interactor
{
    Outline outline;
    BoxCollider coll;

    Animator elevateAnim;
    [SerializeField] Animator openAnim;
    [SerializeField] GameObject canvasBlackScreen;

    [SerializeField] VasePuzzleManager vasePuzzleManager;

    public bool canInteract = false;

    private void Awake()
    {
        outline = GetComponent<Outline>();
        coll = GetComponent<BoxCollider>();
        elevateAnim = GetComponent<Animator>();
    }

    private void Start()
    {
        outline.enabled = false;

        vasePuzzleManager.OnWin += VasesOnWin;
    }

    private void OnDestroy()
    {
        vasePuzzleManager.OnWin -= VasesOnWin;
    }

    private void VasesOnWin(VasePuzzleManager manager)
    {
        StartCoroutine(VasesOnWinCoroutine());
    }

    private IEnumerator VasesOnWinCoroutine()
    {
        yield return new WaitForSeconds(1.5f);
        elevateAnim.SetTrigger("GoUp");
        yield return new WaitForSeconds(3.25f);
        canInteract = true;
    }

    public void Interact()
    {
        if (!canInteract) return;

        StartCoroutine(OpenSarco());
    }

    public IEnumerator OpenSarco()
    {
        coll.enabled = false;
        canInteract = false;
        DisableOutline();

        openAnim.SetTrigger("Open");
        yield return new WaitForSeconds(1.25f);

        canvasBlackScreen.SetActive(true);
        FadeBlackImage.Instance.StartFadeToBlack(2f);
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("Endgame");
    }

    public void DisableOutline()
    {
        outline.enabled = false;
        UIManager.Instance.ChangeCursorOnInteract(false);
    }

    void EnableOutline()
    {
        outline.enabled = true;
    }

    public void Aiming()
    {
        if (!canInteract) return;

        EnableOutline();
        UIManager.Instance.ChangeCursorOnInteract(true);
    }
}