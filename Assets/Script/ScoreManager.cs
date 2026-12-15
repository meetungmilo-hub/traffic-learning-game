using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [SerializeField] private TextMeshProUGUI scoreText;
    public GameObject GameoverPanel;
    public GameObject ScorePass;
    public GameObject ScoreFail;

    [Header("คะแนน")]
    public int score = 1000;
    public int passScore = 800;

    [Header("โบนัสขับปลอดภัย")]
    [SerializeField, Min(1f)] private float safeDriveInterval = 30f;
    [SerializeField, Min(0)] private int safeDriveBonus = 25;
    [SerializeField] private HitPopupUI feedbackPopup;

    private float cleanDriveTimer;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (feedbackPopup == null)
            feedbackPopup = FindFirstObjectByType<HitPopupUI>(FindObjectsInactive.Include);
        UpdateScoreUI();
    }

    private void Update()
    {
        if (Time.timeScale <= 0f || safeDriveInterval <= 0f) return;

        cleanDriveTimer += Time.deltaTime;
        if (cleanDriveTimer < safeDriveInterval) return;

        cleanDriveTimer = 0f;
        int bonus = Mathf.Max(0, safeDriveBonus);
        if (bonus == 0) return;

        score += bonus;
        UpdateScoreUI();
        if (feedbackPopup != null)
            feedbackPopup.Show($"SAFE DRIVE STREAK!\n+{bonus} POINTS");
    }

    public void AddRedLightViolation(int penalty)
    {
        ApplyPenalty(penalty, "ไฟแดง");
    }

    public void AddSpeedViolation(int penalty)
    {
        ApplyPenalty(penalty, "ความเร็ว");
    }

    public void AddPedestrianHitViolation(int penalty)
    {
        ApplyPenalty(penalty, "ชนคนเดินถนน");
    }

    private void ApplyPenalty(int penalty, string reason)
    {
        cleanDriveTimer = 0f;
        int appliedPenalty = Mathf.Max(0, penalty);
        score = Mathf.Max(0, score - appliedPenalty);
        Debug.Log($"[ScoreManager] {reason} -{appliedPenalty}, เหลือ {score}");
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"{score}";
    }

    public bool IsScorePass()
    {
        return score >= passScore;
    }
}
