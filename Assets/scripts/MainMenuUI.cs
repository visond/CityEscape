using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("Score Display")]
    public TextMeshProUGUI bestScoreText;
    public TextMeshProUGUI lastScoreText;

    [Header("Buttons")]
    public GameObject audioOnIcon;
    public GameObject audioOffIcon;

    private bool isMuted = false;

    void Start()
    {
        // Load saved scores
        bestScoreText.text = "BEST: " + PlayerPrefs.GetInt("highscore", 0).ToString();
        lastScoreText.text = "LAST: " + PlayerPrefs.GetInt("lastscore", 0).ToString();

        // Load saved mute state
        isMuted = PlayerPrefs.GetInt("Muted", 0) == 1;
        AudioListener.pause = isMuted;
        UpdateAudioIcon();
    }

    public void OnPlayPressed()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void OnAudioPressed()
    {
        isMuted = !isMuted;
        AudioListener.pause = isMuted;
        PlayerPrefs.SetInt("Muted", isMuted ? 1 : 0);
        PlayerPrefs.Save();
        UpdateAudioIcon();
    }

    public void OnQuitPressed()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    void UpdateAudioIcon()
    {
        if (audioOnIcon) audioOnIcon.SetActive(!isMuted);
        if (audioOffIcon) audioOffIcon.SetActive(isMuted);
    }
}