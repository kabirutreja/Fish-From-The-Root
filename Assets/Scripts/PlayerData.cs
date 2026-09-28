using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance;

    [Header("Player")]
    [SerializeField] private int score;

    public int Score => score;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Load();
    }

    public void AddScore(int amount)
    {
        score += amount;

        Save();
    }

    public bool SpendScore(int amount)
    {
        if (score < amount)
            return false;

        score -= amount;

        Save();

        return true;
    }

    public void Save()
    {
        PlayerPrefs.SetInt("PlayerScore", score);
        PlayerPrefs.Save();
    }

    public void Load()
    {
        score = PlayerPrefs.GetInt("PlayerScore", 0);
    }
}