using System.Collections.Generic;
using UnityEngine;

public class FishingCatchZone : MonoBehaviour
{
    [Header("Sounds")]

    private readonly List<fish> fishInside =
        new List<fish>();

    public IReadOnlyList<fish> FishInside => fishInside;

    private void OnTriggerEnter2D(Collider2D other)
    {
        fish fish = other.GetComponent<fish>();

        if (fish == null)
            fish = other.GetComponentInParent<fish>();

        if (fish == null)
            return;

        if (!fishInside.Contains(fish))
        {
            fishInside.Add(fish);
        }
        
        
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        fish fish = other.GetComponent<fish>();

        if (fish == null)
            fish = other.GetComponentInParent<fish>();

        if (fish == null)
            return;

        fishInside.Remove(fish);
    }

    public List<fish> GetAllFish()
    {
        RemoveNullFish();

        // Return a copy of the list.
        // This prevents other scripts from accidentally
        // modifying our internal list.
        return new List<fish>(fishInside);
    }

    private void RemoveNullFish()
    {
        fishInside.RemoveAll(
            fish => fish == null
        );
    }
}