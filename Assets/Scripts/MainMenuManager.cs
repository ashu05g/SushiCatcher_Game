using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    public TextMeshProUGUI highScoreText;

    void Start()
    {
        // Load and display best score
        int bestScore = PlayerPrefs.GetInt("HighScore", 0);
        if (highScoreText != null)
            highScoreText.text = "Best: " + bestScore;
    }

    public void OnPlayClicked()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void OnQuitClicked()
    {
        Application.Quit();
        // In editor this won't quit, so:
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}