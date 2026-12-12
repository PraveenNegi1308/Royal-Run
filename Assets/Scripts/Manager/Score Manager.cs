using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TMPro.TextMeshProUGUI scoreText;
    [SerializeField] GameManager gameManager;
    int score = 0;

    public void IncreaseScore(int amount)
    {
        if(gameManager.GameOver) return;
        score += amount;
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        scoreText.text = score.ToString();
    }
}
