using UnityEngine;

public class FishLifetime : MonoBehaviour
{
    private FishSpawner spawner;

    public void Initialize(FishSpawner owner)
    {
        spawner = owner;
    }

    private void OnDestroy()
    {
        if (spawner != null)
            spawner.NotifyFishDestroyed();
    }
}
