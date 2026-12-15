using UnityEngine;
using UnityEngine.UI;

public class GameOverManaget : MonoBehaviour
{
    public TimeManager TimeScript;
    public ScoreManager ScoreScript;

    [Header("UI")]
    public GameObject gameOverPanel;
    public Image Result;

    [Header("ResultText")]
    public Image TimePass;
    public Image TimeFail;
    public Image ScorePass;
    public Image ScoreFail;

    private bool isGameOver = false;

    private void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (isGameOver) return;

        float time = TimeScript != null ? TimeScript.CurrentTime : 0f;
        int score = ScoreScript != null ? ScoreScript.score : 0;
        if (time <= 0f || score <= 0)
            GameOver(time, score);
    }

    public void GameOver(float time, int score)
    {
        if (isGameOver) return;
        isGameOver = true;
        Time.timeScale = 0f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        bool endedByScore = score <= 0 && time > 0f;
        bool isTimeOK = !endedByScore && time > 0f;
        bool isScoreOK = ScoreScript != null && ScoreScript.IsScorePass();

        if (TimePass != null) TimePass.gameObject.SetActive(isTimeOK);
        if (TimeFail != null) TimeFail.gameObject.SetActive(!isTimeOK);
        if (ScorePass != null) ScorePass.gameObject.SetActive(isScoreOK);
        if (ScoreFail != null) ScoreFail.gameObject.SetActive(!isScoreOK);

        Debug.Log($"GameOver -> endedByScore={endedByScore}, TimeOK={isTimeOK}, ScoreOK={isScoreOK}, time={time}, score={score}");
    }
}
