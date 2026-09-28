using System.Security.AccessControl;
using UnityEngine;
using System.Collections.Generic;

public class FishingController : MonoBehaviour
{
    [Header("Sounds")]
[SerializeField] private AudioSource audioSource;
[SerializeField] private AudioClip startAimSound;
[SerializeField] private AudioClip stopAimSound;
    [Header("References")]
    [SerializeField] private FishingCatchSystem catchSystem;
[SerializeField] private CatController catController;
[SerializeField] private GameObject fishingRod;
[SerializeField] private Transform rodTip;
[SerializeField] private Transform aimMarker;
[SerializeField] private LineRenderer fishingLine;
[SerializeField] private FishingCatchZone catchZone;

    [Header("Aim Position")]
    [SerializeField] private float aimY = -2f;

    [Header("Aim Movement")]
    [SerializeField] private float aimSpeed = 5f;
    [SerializeField] private float acceleration = 12f;
    [SerializeField] private float maxAimVelocity = 8f;

    [Header("Aim Wobble")]
    [SerializeField] private float wobbleAmount = 0.15f;
    [SerializeField] private float wobbleSpeed = 3f;

    [Header("Screen Limits")]
    [SerializeField] private float screenPadding = 0.5f;
    

    private Camera mainCamera;

    private bool isAiming;
    private bool castFinished;

    private float aimVelocity;
    private float aimX;

    private float minX;
    private float maxX;

    private void Awake()
{
    mainCamera = Camera.main;

    if (fishingRod != null)
        fishingRod.SetActive(false);

    if (aimMarker != null)
        aimMarker.gameObject.SetActive(false);

    if (fishingLine != null)
        fishingLine.enabled = false;

    if (catchSystem != null)
    {
        catchSystem.SetFishingController(this);
    }
}
  private void Update()
{
    if (catController == null)
        return;

    // Don't let FishingController interpret
    // catch clicks as new fishing attempts.
    if (catchSystem != null &&
        catchSystem.IsCatching())
    {
        return;
    }

    if (catController.isHovered)
    {
        if (Input.GetMouseButtonDown(0))
        {
            StartAiming();
        }
    }

    if (isAiming)
    {
        UpdateAiming();

        if (Input.GetMouseButtonUp(0))
        {
            ReleaseAim();
        }
    }
}

    // ---------------------------------------------------------
    // START
    // ---------------------------------------------------------

    private void StartAiming()
    {
        if (audioSource != null && startAimSound != null)
{
    audioSource.PlayOneShot(startAimSound);
}
        catController.SetFishingActive(true);
        isAiming = true;
        castFinished = false;

        aimVelocity = 0f;

        CalculateScreenLimits();

        aimX = Mathf.Clamp(
            GetMouseWorldPosition().x,
            minX,
            maxX
        );

        Vector3 startPosition = new Vector3(
            aimX,
            aimY,
            aimMarker.position.z
        );

        aimMarker.position = startPosition;

        fishingRod.SetActive(true);
        aimMarker.gameObject.SetActive(true);

        fishingLine.enabled = true;

        fishingLine.positionCount = 2;

        UpdateFishingLine();

        // Tell the cat to play its fishing animation.
        catController.PlayClickAnimation();
    }

    // ---------------------------------------------------------
    // AIMING
    // ---------------------------------------------------------

    private void UpdateAiming()
    {
        Vector3 mouseWorld = GetMouseWorldPosition();

        float targetX = Mathf.Clamp(
            mouseWorld.x,
            minX,
            maxX
        );

        /*
         * Instead of instantly putting the marker under
         * the mouse, accelerate it toward the mouse.
         *
         * This gives it a heavier / harder-to-control feeling.
         */
        float direction = Mathf.Sign(targetX - aimX);

        if (Mathf.Abs(targetX - aimX) > 0.05f)
        {
            aimVelocity += direction * acceleration * Time.deltaTime;
        }
        else
        {
            aimVelocity = Mathf.MoveTowards(
                aimVelocity,
                0f,
                acceleration * Time.deltaTime
            );
        }

        aimVelocity = Mathf.Clamp(
            aimVelocity,
            -maxAimVelocity,
            maxAimVelocity
        );

        aimX += aimVelocity * Time.deltaTime;

        /*
         * Keep marker inside screen.
         */
        aimX = Mathf.Clamp(
            aimX,
            minX,
            maxX
        );

        /*
         * Small wobble.
         */
        float wobble = Mathf.Sin(
            Time.time * wobbleSpeed
        ) * wobbleAmount;

        Vector3 markerPosition = new Vector3(
            aimX,
            aimY + wobble,
            aimMarker.position.z
        );

        aimMarker.position = markerPosition;

        UpdateFishingLine();
    }

    // ---------------------------------------------------------
    // RELEASE
    // ---------------------------------------------------------

    private void ReleaseAim()
{
    audioSource.PlayOneShot(stopAimSound);
    isAiming = false;

    aimVelocity = 0f;

    if (catchZone == null)
    {
        HandleFailedCast();
        return;
    }

    List<fish> targetFish =
        catchZone.GetAllFish();

    if (targetFish.Count == 0)
    {
        HandleFailedCast();
        return;
    }

    HandleFishFound(targetFish);
}
public void CatchFinished()
{
    isAiming = false;
    castFinished = false;
    aimVelocity = 0f;

    if (fishingRod != null)
        fishingRod.SetActive(false);

    if (aimMarker != null)
        aimMarker.gameObject.SetActive(false);

    if (fishingLine != null)
        fishingLine.enabled = false;

    Debug.Log("Fishing reset. Player can fish again.");
}
private void HandleFailedCast()
{
    Debug.Log("Fishing failed - no fish in catch zone.");

    castFinished = false;

    // For now we turn the fishing visuals off.
    fishingRod.SetActive(false);
    aimMarker.gameObject.SetActive(false);
    fishingLine.enabled = false;
}
private void HandleFishFound(List<fish> fishes)
{
    castFinished = true;

    if (catchSystem == null)
    {
        Debug.LogError(
            "FishingCatchSystem is not assigned!"
        );

        return;
    }

    catchSystem.StartCatch(fishes);
}

    // ---------------------------------------------------------
    // LINE
    // ---------------------------------------------------------

    private void UpdateFishingLine()
    {
        if (fishingLine == null)
            return;

        if (rodTip == null || aimMarker == null)
            return;

        fishingLine.SetPosition(
            0,
            rodTip.position
        );

        fishingLine.SetPosition(
            1,
            aimMarker.position
        );
    }

    // ---------------------------------------------------------
    // SCREEN LIMITS
    // ---------------------------------------------------------

    private void CalculateScreenLimits()
    {
        float distance = Mathf.Abs(
            mainCamera.transform.position.z -
            aimMarker.position.z
        );

        Vector3 leftWorld = mainCamera.ViewportToWorldPoint(
            new Vector3(0f, 0.5f, distance)
        );

        Vector3 rightWorld = mainCamera.ViewportToWorldPoint(
            new Vector3(1f, 0.5f, distance)
        );

        minX = leftWorld.x + screenPadding;
        maxX = rightWorld.x - screenPadding;
    }

    // ---------------------------------------------------------
    // MOUSE
    // ---------------------------------------------------------

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mouseScreen = Input.mousePosition;

        float distance = Mathf.Abs(
            mainCamera.transform.position.z -
            aimMarker.position.z
        );

        mouseScreen.z = distance;

        return mainCamera.ScreenToWorldPoint(mouseScreen);
    }
}