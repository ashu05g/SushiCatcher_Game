using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game State")]
    public int score = 0;
    public int lives = 3;
    public bool isGameOver = false;

    private UIManager uiManager;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        uiManager = FindFirstObjectByType<UIManager>();
        uiManager?.UpdateScore(score);
        uiManager?.UpdateLives(lives);
    }

    public void AddPoints(int points)
    {
        if (isGameOver) return;
        score += points;
        if (score < 0) score = 0;
        uiManager?.UpdateScore(score);
    }

    public void LoseLife()
    {
        if (isGameOver) return;
        lives--;
        uiManager?.UpdateLives(lives);

        if (lives <= 0)
            TriggerGameOver();
    }

    void TriggerGameOver()
    {
        isGameOver = true;

        // Save high score
        int previousBest = PlayerPrefs.GetInt("HighScore", 0);
        if (score > previousBest)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();
        }

        uiManager?.ShowGameOver(score);
    }
}