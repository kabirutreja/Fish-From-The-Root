using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    private static BackgroundMusic instance;

    private void Awake()
    {
        // If another music object already exists,
        // destroy this one.
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Keep this object when changing scenes.
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}