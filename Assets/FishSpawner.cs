using System.Collections;
using UnityEngine;
using Cainos.InteractivePixelWater;

public class FishSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PixelWater water;

    [Header("Fish Prefabs")]
    [SerializeField] private fish[] fishPrefabs;

    [Header("Spawn Timing")]
    [SerializeField] private float minimumSpawnTime = 2f;
    [SerializeField] private float maximumSpawnTime = 6f;

    [Header("Spawn Amount")]
    [SerializeField] private int maximumFishAlive = 10;

    [Header("Water Spawn")]
    [SerializeField] private float topWaterPadding = 0.3f;
    [SerializeField] private float bottomWaterPadding = 0.5f;

    private int currentFishCount;

    private void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(
                minimumSpawnTime,
                maximumSpawnTime
            );

            yield return new WaitForSeconds(waitTime);

            if (currentFishCount >= maximumFishAlive)
                continue;

            SpawnFish();
        }
    }

    private void SpawnFish()
    {
        if (water == null)
            return;

        if (fishPrefabs == null || fishPrefabs.Length == 0)
            return;

        fish prefab = fishPrefabs[
            Random.Range(0, fishPrefabs.Length)
        ];

        float x = Random.Range(
            water.LeftPos,
            water.RightPos
        );

        float surfaceY = water.GetWavePos(x);

        float bottomY = water.BottomPos + bottomWaterPadding;
        float topY = surfaceY - topWaterPadding;

        if (topY <= bottomY)
            return;

        float y = Random.Range(
            bottomY,
            topY
        );

        fish fish = Instantiate(
            prefab,
            new Vector3(x, y, 0f),
            Quaternion.identity
        );

        currentFishCount++;

        FishLifetime lifetime = fish.gameObject.AddComponent<FishLifetime>();
        lifetime.Initialize(this);
    }

    public void NotifyFishDestroyed()
    {
        currentFishCount = Mathf.Max(
            0,
            currentFishCount - 1
        );
    }
}
