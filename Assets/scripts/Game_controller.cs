using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Game_controller : MonoBehaviour
{
    public TMP_Text highscoreText;
    public TMP_Text scoreText;
    public int score;
    public int highscore;

    public Score_manager score_manager;
    public GameObject gamePausePanel;
    public GameObject gamePauseButton;
    public GameObject gameOverPanel;

    void Start()
    {
        Time.timeScale = 1;

        // find everything automatically
        score_manager = FindFirstObjectByType<Score_manager>();

        if (gamePausePanel == null)
            gamePausePanel = GameObject.Find("game pause panel");
        if (gamePauseButton == null)
            gamePauseButton = GameObject.Find("Pause Button");
        if (gameOverPanel == null)
            gameOverPanel = GameObject.Find("gameover panel");
        if (highscoreText == null)
            highscoreText = GameObject.Find("highscore").GetComponent<TMP_Text>();
        if (scoreText == null)
            scoreText = GameObject.Find("Score").GetComponent<TMP_Text>();

        // safety checks
        if (gamePausePanel != null) gamePausePanel.SetActive(false);
        if (gamePauseButton != null) gamePauseButton.SetActive(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (score_manager == null) return;
        if (highscoreText == null) return;
        if (scoreText == null) return;

        highscore = PlayerPrefs.GetInt("highscore");
        score = score_manager.score;
        highscoreText.text = "HIGHSCORE: " + highscore.ToString();
        scoreText.text = "YOUR SCORE: " + score.ToString();
    }

    public void GameOver()
    {
        Time.timeScale = 0;

        if (score_manager != null)
            score_manager.SaveLastScore();

        if (gamePauseButton != null)
            gamePauseButton.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("mainmenu");
    }

    public void PauseGame()
    {
        Time.timeScale = 0;
        if (gamePausePanel != null) gamePausePanel.SetActive(true);
        if (gamePauseButton != null) gamePauseButton.SetActive(false);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1;
        if (gamePausePanel != null) gamePausePanel.SetActive(false);
        if (gamePauseButton != null) gamePauseButton.SetActive(true);
    }
}