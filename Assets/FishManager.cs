using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishManager : MonoBehaviour
{
    [Header("Fish Prefabs")]
    [SerializeField] private fish[] fishPrefabs;

    [Header("Fish Count")]
    [SerializeField] private int maxFish = 15;

    [Header("Spawn Timing")]
    [SerializeField] private float minSpawnTime = 2f;
    [SerializeField] private float maxSpawnTime = 6f;

    [Header("Spawn Height")]
    [SerializeField] private float minY = -1.5f;
    [SerializeField] private float maxY = 1.5f;

    [Header("Spawn Outside Screen")]
    [SerializeField] private float spawnOutsideDistance = 1f;

    [Header("Fish Movement Area")]
    [SerializeField] private float screenPadding = 0.5f;

    [Header("Fish Cleanup")]
[SerializeField] private float cleanupCheckInterval = 1f;

[SerializeField] private float cleanupOutsideScreen = 2f;

    private Camera mainCamera;

    private readonly List<fish> activeFish = new List<fish>();

    private Coroutine spawnRoutine;
    private Coroutine cleanupRoutine;

    private float leftSpawnX;
    private float rightSpawnX;

    private float leftMovementLimit;
    private float rightMovementLimit;

    private void Awake()
    {
        mainCamera = Camera.main;

        CalculateScreenBounds();
    }

    private void Start()
    {
        spawnRoutine = StartCoroutine(SpawnLoop());
        cleanupRoutine = StartCoroutine(CleanupLoop());
    }

    private void OnDisable()
    {
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }

        if (cleanupRoutine != null)
        {
            StopCoroutine(cleanupRoutine);
            cleanupRoutine = null;
        }
    }

    // ---------------------------------------------------------
    // SPAWNING
    // ---------------------------------------------------------

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(
                minSpawnTime,
                maxSpawnTime
            );

            yield return new WaitForSeconds(waitTime);

            RemoveNullFish();

            if (activeFish.Count >= maxFish)
                continue;

            SpawnFish();
        }
    }

    private void SpawnFish()
    {
        if (fishPrefabs == null || fishPrefabs.Length == 0)
        {
            Debug.LogWarning("FishManager: No fish prefabs assigned.");
            return;
        }

        fish prefab =
            fishPrefabs[Random.Range(0, fishPrefabs.Length)];

        if (prefab == null)
            return;

        // Randomly choose left or right side.
        bool spawnFromLeft = Random.value < 0.5f;

        int direction;

        float spawnX;

        if (spawnFromLeft)
        {
            spawnX = leftSpawnX;
            direction = 1;
        }
        else
        {
            spawnX = rightSpawnX;
            direction = -1;
        }

        // Random Y within our configured fishing area.
        float spawnY = Random.Range(minY, maxY);

        fish fish = Instantiate(
            prefab,
            new Vector3(spawnX, spawnY, prefab.transform.position.z),
            Quaternion.identity
        );

        fish.Initialize(
            direction
            
        );

        activeFish.Add(fish);
    }

    // ---------------------------------------------------------
    // SCREEN BOUNDS
    // ---------------------------------------------------------

    private void CalculateScreenBounds()
    {
        if (mainCamera == null)
            return;

        float distance = Mathf.Abs(
            mainCamera.transform.position.z
            - transform.position.z
        );

        Vector3 left =
            mainCamera.ViewportToWorldPoint(
                new Vector3(0f, 0.5f, distance)
            );

        Vector3 right =
            mainCamera.ViewportToWorldPoint(
                new Vector3(1f, 0.5f, distance)
            );

        leftSpawnX =
            left.x - spawnOutsideDistance;

        rightSpawnX =
            right.x + spawnOutsideDistance;

        leftMovementLimit =
            left.x + screenPadding;

        rightMovementLimit =
            right.x - screenPadding;
    }

    // ---------------------------------------------------------
    // CLEANUP
    // ---------------------------------------------------------

    private IEnumerator CleanupLoop()
{
    while (true)
    {
        yield return new WaitForSeconds(
            cleanupCheckInterval
        );

        CleanupFish();
    }
}

    private void CleanupFish()
{
    RemoveNullFish();

    for (int i = activeFish.Count - 1; i >= 0; i--)
    {
        fish fish = activeFish[i];

        if (fish == null)
        {
            activeFish.RemoveAt(i);
            continue;
        }

        if (IsFishFarOutsideScreen(fish))
        {
            activeFish.RemoveAt(i);

            Destroy(fish.gameObject);
        }
    }
}
private bool IsFishFarOutsideScreen(fish fish)
{
    if (mainCamera == null)
        return false;

    Vector3 viewportPosition =
        mainCamera.WorldToViewportPoint(
            fish.transform.position
        );

    float distance = cleanupOutsideScreen;

    return
        viewportPosition.x < -distance ||
        viewportPosition.x > 1f + distance;
}

    private bool IsOutsideCamera(Vector3 worldPosition)
    {
        Vector3 viewportPosition =
            mainCamera.WorldToViewportPoint(worldPosition);

        return
            viewportPosition.x < -0.1f ||
            viewportPosition.x > 1.1f ||
            viewportPosition.y < -0.1f ||
            viewportPosition.y > 1.1f;
    }

    private void RemoveNullFish()
{
    activeFish.RemoveAll(
        fish => fish == null
    );
}
}