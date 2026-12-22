using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesManager : MonoBehaviour
{
    [SerializeField] GameObject creditMenuUI;
    [SerializeField] GameObject AreYouSureUI;
    [SerializeField] GameObject PauseMenuUI;
    [SerializeField] GameObject OptionMainMenu;
    [SerializeField] GameObject canvasBlackScreen;
    [SerializeField] AudioSource ClickAudio;
    public AudioSource brickAudio;
    public BGSound bgSound;

    public bool isMenu;
    private bool isStartingScene;

    private void Start()
    {
        Time.timeScale = 1f;

        if (isMenu)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void StartScene()
    {
        if (isStartingScene) return;
        StartCoroutine(StartSceneCoroutine());
    }

    private IEnumerator StartSceneCoroutine()
    {
        isStartingScene = true;
        Time.timeScale = 1f;

        if (canvasBlackScreen != null)
        {
            canvasBlackScreen.SetActive(true);
        }

        yield return null;

        if (FadeBlackImage.Instance != null)
        {
            FadeBlackImage.Instance.StartFadeToBlack(2f);
        }

        yield return new WaitForSecondsRealtime(2.25f);

        if (BGSound.instance != null)
        {
            BGSound.instance.PlayBG();
        }
        else if (bgSound != null)
        {
            bgSound.PlayBG();
        }

        SceneManager.LoadScene("Level_One");
    }

    public void BackToMenu()
    {
        creditMenuUI.SetActive(false);
        OptionMainMenu.SetActive(false);
    }

    public void Credits()
    {
        creditMenuUI.SetActive(true);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuScene");
    }

    public void AreYouSureMenu()
    {
        AreYouSureUI.SetActive(true);
    }

    public void DisableAreYouSure()
    {
        AreYouSureUI.SetActive(false);
    }

    public void UnPause()
    {
        Time.timeScale = 1f;
        PauseMenuUI.SetActive(false);
    }

    public void OptionMenu()
    {
        OptionMainMenu.SetActive(true);
    }

    public void Sound()
    {
        ClickAudio.Play();
    }

    public void OnPointerMouseEnter()
    {
        brickAudio.Play();
    }
}
