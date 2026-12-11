using UnityEngine;
using System.Collections;
using TMPro;

public class Score_manager : MonoBehaviour
{
    public int score = 0;
    public int highscore;
    public int currentLevel = 1;

    private TextMeshProUGUI scoreText;
    private TextMeshProUGUI highscoreText;
    private TextMeshProUGUI lastScoreText;
    private TextMeshProUGUI levelText;

    void Start()
    {
        scoreText = GameObject.Find("score").GetComponent<TextMeshProUGUI>();
        highscoreText = GameObject.Find("Highscore").GetComponentInChildren<TextMeshProUGUI>();
        lastScoreText = GameObject.Find("Lastscore").GetComponentInChildren<TextMeshProUGUI>();
        levelText = GameObject.Find("level").GetComponent<TextMeshProUGUI>();

        highscore = PlayerPrefs.GetInt("highscore", 0);
        int lastScore = PlayerPrefs.GetInt("lastscore", 0);

        scoreText.text = "Score: 0";
        highscoreText.text = "Best: " + highscore;
        lastScoreText.text = "Last: " + lastScore;
        levelText.text = "LEVEL 1";

        // hide by making transparent
        highscoreText.color = new Color(0, 0, 0, 0);
        lastScoreText.color = new Color(0, 0, 0, 0);

        StartCoroutine(ScoreCounter());
    }

    IEnumerator ScoreCounter()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.8f);
            score = score + 1;
            scoreText.text = "Score: " + score;

            if (score > highscore)
            {
                highscore = score;
                PlayerPrefs.SetInt("highscore", highscore);
                PlayerPrefs.Save();
                highscoreText.text = "Best: " + highscore;
            }

            UpdateLevel();
        }
    }

    void UpdateLevel()
    {
        if (score >= 50) currentLevel = 5;
        else if (score >= 35) currentLevel = 4;
        else if (score >= 20) currentLevel = 3;
        else if (score >= 10) currentLevel = 2;
        else currentLevel = 1;

        levelText.text = "LEVEL " + currentLevel;
    }

    public void SaveLastScore()
    {
        PlayerPrefs.SetInt("lastscore", score);
        PlayerPrefs.Save();

        // show by restoring color
        highscoreText.color = new Color(1, 1, 1, 1);
        lastScoreText.color = new Color(1, 1, 1, 1);

        // update texts
        highscoreText.text = "Best: " + highscore;
        lastScoreText.text = "Last: " + score;
    }
}