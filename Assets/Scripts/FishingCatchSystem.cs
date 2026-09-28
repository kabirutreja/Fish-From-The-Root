using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FishingCatchSystem : MonoBehaviour
{
    [Header("Catch Sounds")]
[SerializeField] private AudioSource audioSource;
[SerializeField] private AudioClip fishWonSound;
[SerializeField] private AudioClip fishLostSound;
    
    [Header("UI")]
    [SerializeField] private GameObject catchUI;
    [SerializeField] private TMP_Text clicksText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text fishCountText;
    [SerializeField] private TMP_Text resultText;

    [Header("Catch Settings")]
    [SerializeField] private AudioSource warningAudioSource;
[SerializeField] private float warningStartPercent = 0.5f;
[SerializeField] private Slider catchTimerSlider;
private bool warningSoundPlaying;
    [SerializeField] private float catchTime = 5f;

    [Header("Click Calculation")]
    [SerializeField] private float clicksPerWeight = 5f;

    [Header("Points")]
    [SerializeField] private int pointsPerWeight = 10;

    [Header("Result Message")]
    [SerializeField] private float resultMessageTime = 1.5f;

    private List<fish> targetFish =
        new List<fish>();

    private int requiredClicks;
    private int currentClicks;

    private float remainingTime;

    private bool catching;

    private FishingController fishingController;

    private int totalPoints;

    private void Awake()
    {
        if (catchUI != null)
            catchUI.SetActive(false);

        if (resultText != null)
            resultText.gameObject.SetActive(false);
    }

    // ---------------------------------------------------------
    // SETUP
    // ---------------------------------------------------------

    public void SetFishingController(
        FishingController controller)
    {
        fishingController = controller;
    }

    // ---------------------------------------------------------
    // UPDATE
    // ---------------------------------------------------------

    private void Update()
    {
        if (!catching)
            return;

        HandleCatchInput();
        UpdateTimer();
    }

    // ---------------------------------------------------------
    // START CATCH
    // ---------------------------------------------------------

    public void StartCatch(List<fish> fishes)
    {
        if (fishes == null || fishes.Count == 0)
            return;

        targetFish.Clear();

        foreach (fish fish in fishes)
        {
            if (fish != null)
            {
                targetFish.Add(fish);
            }
        }

        if (targetFish.Count == 0)
            return;

        requiredClicks = 0;

        foreach (fish fish in targetFish)
        {
            

    if (fish != null)
    {
        fish.FreezeForCatch();
    }

            int fishClicks = Mathf.CeilToInt(
                fish.Weight * clicksPerWeight
            );

            requiredClicks += fishClicks;
        }

        currentClicks = 0;
remainingTime = catchTime;
catching = true;

if (catchTimerSlider != null)
{
    catchTimerSlider.minValue = 0f;
    catchTimerSlider.maxValue = 1f;
    catchTimerSlider.value = 1f;
}

StopWarningSound();

        if (catchUI != null)
            catchUI.SetActive(true);

        if (resultText != null)
            resultText.gameObject.SetActive(false);

        UpdateUI();

        Debug.Log(
            "Catch started! " +
            "Fish: " + targetFish.Count +
            " | Required clicks: " +
            requiredClicks
        );
    }

    // ---------------------------------------------------------
    // INPUT
    // ---------------------------------------------------------

    private void HandleCatchInput()
    {
        if (!Input.GetMouseButtonDown(0))
            return;

        currentClicks++;

        UpdateUI();

        if (currentClicks >= requiredClicks)
        {
            SuccessfulCatch();
        }
    }

    // ---------------------------------------------------------
    // TIMER
    // ---------------------------------------------------------

    private void UpdateTimer()
{
    remainingTime -= Time.deltaTime;

    if (remainingTime <= 0f)
    {
        remainingTime = 0f;

        if (catchTimerSlider != null)
            catchTimerSlider.value = 0f;

        StopWarningSound();

        FailedCatch();
        return;
    }

    // Convert remaining time into 0-1 value.
    float normalizedTime =
        Mathf.Clamp01(remainingTime / catchTime);

    if (catchTimerSlider != null)
    {
        catchTimerSlider.value = normalizedTime;
    }

    // Start warning sound at half time.
    if (normalizedTime <= warningStartPercent)
    {
        StartWarningSound();
    }

    UpdateTimerUI();
}
private void StartWarningSound()
{
    if (warningAudioSource == null)
        return;

    if (!warningAudioSource.isPlaying)
    {
        warningAudioSource.loop = true;
        warningAudioSource.Play();
        warningSoundPlaying = true;
    }
}

private void StopWarningSound()
{
    if (warningAudioSource == null)
        return;

    if (warningSoundPlaying || warningAudioSource.isPlaying)
    {
        warningAudioSource.Stop();
    }

    warningSoundPlaying = false;
}

    // ---------------------------------------------------------
    // UI
    // ---------------------------------------------------------

    private void UpdateUI()
    {
        int remainingClicks =
            Mathf.Max(
                requiredClicks - currentClicks,
                0
            );

        if (clicksText != null)
        {
            clicksText.text =
                remainingClicks.ToString();
        }

        if (fishCountText != null)
        {
            fishCountText.text =
                "FISH: " +
                targetFish.Count;
        }

        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text =
                "TIME: " +
                remainingTime.ToString("0.0");
        }
    }

    // ---------------------------------------------------------
    // SUCCESS
    // ---------------------------------------------------------

    private void SuccessfulCatch()
    {
        if (audioSource != null && fishWonSound != null)
{
    audioSource.PlayOneShot(fishWonSound);
}
        if (!catching)
            return;
            StopWarningSound();

        catching = false;

        int earnedPoints = 0;

foreach (fish fish in targetFish)
{
    if (fish == null)
        continue;

    earnedPoints += Mathf.RoundToInt(
        fish.Weight * pointsPerWeight
    );

    Destroy(fish.gameObject);
}

PlayerData.Instance.AddScore(earnedPoints);

        

        totalPoints += earnedPoints;

        Debug.Log(
            "SUCCESS! +" +
            earnedPoints +
            " points"
        );

        ShowResult(
            "CAUGHT! +" +
            earnedPoints +
            " POINTS"
        );

        EndCatchAfterResult();
    }

    // ---------------------------------------------------------
    // FAILURE
    // ---------------------------------------------------------

    private void FailedCatch()
{
    if (audioSource != null && fishLostSound != null)
{
    audioSource.PlayOneShot(fishLostSound);
}
    if (!catching)
        return;
        StopWarningSound();

    catching = false;

    // RELEASE ALL FISH
    foreach (fish fish in targetFish)
    {
        if (fish != null)
        {
            fish.ReleaseFromCatch();
        }
    }

    ShowResult("FISH ESCAPED!");

    EndCatchAfterResult();
}

    // ---------------------------------------------------------
    // RESULT
    // ---------------------------------------------------------

    private void ShowResult(string message)
    {
        if (resultText == null)
            return;

        resultText.text = message;

        resultText.gameObject.SetActive(true);

        CancelInvoke(nameof(HideResult));

        Invoke(
            nameof(HideResult),
            resultMessageTime
        );
    }

    private void HideResult()
    {
        if (resultText != null)
            resultText.gameObject.SetActive(false);
    }

    // ---------------------------------------------------------
    // END CATCH
    // ---------------------------------------------------------

    private void EndCatchAfterResult()
    {
        if (catchUI != null)
            catchUI.SetActive(false);

        targetFish.Clear();

        currentClicks = 0;
        requiredClicks = 0;
        remainingTime = 0f;
        if (catchTimerSlider != null)
{
    catchTimerSlider.value = 0f;
}
        if (fishingController != null)
        {
            fishingController.CatchFinished();
        }
    }

    // ---------------------------------------------------------
    // STATE
    // ---------------------------------------------------------

    public bool IsCatching()
    {
        return catching;
    }

    // ---------------------------------------------------------
    // POINTS
    // ---------------------------------------------------------

    public int GetTotalPoints()
    {
        return totalPoints;
    }
}