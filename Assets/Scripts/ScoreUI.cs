using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    private void Update()
    {
        if (PlayerData.Instance == null)
            return;

        scoreText.text =
            PlayerData.Instance.Score.ToString();
    }
}