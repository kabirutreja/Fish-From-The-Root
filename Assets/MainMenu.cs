using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clickSound;

    [Header("Fade")]
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 0.5f;

   

    private bool isLoading = false;

    private void Start()
    {
        // When this scene starts, fade from black to normal.
        if (fadeImage != null)
        {
            isLoading = false;
            StartCoroutine(FadeFromBlack());
        }
    }

    // =========================
    // PLAY
    // =========================

    public void PlayGame()
    {
        if (isLoading)
            return;

        PlayClickSound();

        StartCoroutine(LoadNextScene());
    }
    public void NoGame()
    {
        if (isLoading)
            return;

        PlayClickSound();

        StartCoroutine(LoadPreScene());
    }

    private IEnumerator LoadNextScene()
    {
        isLoading = true;

        // Fade screen to black.
        yield return StartCoroutine(FadeToBlack());

        // IMPORTANT:
        // Scene loads only after screen is completely black.
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex + 1
        );
    }
    private IEnumerator LoadPreScene()
    {
        isLoading = true;

        // Fade screen to black.
        yield return StartCoroutine(FadeToBlack());

        // IMPORTANT:
        // Scene loads only after screen is completely black.
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex - 1
        );
    }

    // =========================
    // EXIT
    // =========================

    public void ExitGame()
    {
        PlayClickSound();

        Debug.Log("Game Exited");

        Application.Quit();
    }

    // =========================
    // FADE
    // =========================

    private IEnumerator FadeToBlack()
    {
        float time = 0f;

        Color color = fadeImage.color;
        color.a = 0f;
        fadeImage.color = color;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;

            color.a = Mathf.Lerp(0f, 1f, time / fadeDuration);
            fadeImage.color = color;

            yield return null;
        }

        color.a = 1f;
        fadeImage.color = color;
    }

    private IEnumerator FadeFromBlack()
    {
        float time = 0f;

        Color color = fadeImage.color;
        color.a = 1f;
        fadeImage.color = color;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;

            color.a = Mathf.Lerp(1f, 0f, time / fadeDuration);
            fadeImage.color = color;

            yield return null;
        }

        color.a = 0f;
        fadeImage.color = color;
    }

    // =========================
    // BUTTON HOVER
    // =========================


   

    // =========================
    // SOUND
    // =========================

    private void PlayClickSound()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
}