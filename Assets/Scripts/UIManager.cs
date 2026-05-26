using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Score & Lives")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;

    [Header("Game Over")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;

    [Header("Combo")]
    public GameObject comboPopup;
    public TextMeshProUGUI comboText;
    public Slider comboTimerBar;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    public void UpdateLives(int lives)
    {
        if (livesText != null)
            livesText.text = "Lives: " + lives;
    }

    public void ShowGameOver(int finalScore)
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        if (finalScoreText != null)
            finalScoreText.text = "Final Score: " + finalScore;
    }

    public void ShowComboPopup(int comboCount)
    {
        if (comboPopup != null)
            comboPopup.SetActive(true);
        if (comboText != null)
            comboText.text = "COMBO x" + comboCount;
        if (comboTimerBar != null)
            comboTimerBar.gameObject.SetActive(true);
    }

    public void HideComboPopup()
    {
        if (comboPopup != null)
            comboPopup.SetActive(false);
        if (comboTimerBar != null)
            comboTimerBar.gameObject.SetActive(false);
    }

    public void UpdateComboTimer(float normalizedValue)
    {
        if (comboTimerBar != null)
            comboTimerBar.value = normalizedValue;
    }
}