using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    [SerializeField] TextMeshProUGUI scoreText;
    int score = 0;
    public void AddPoints(int amount)
    {
        if (gameManager.GameOver) return;
        score += amount;
        scoreText.text = score.ToString();
    }
}
