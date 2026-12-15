using UnityEngine;
using TMPro;
using Unity.VisualScripting;//ใช้คุมข้อคสาามบนหน้าจอ
public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header(" ตั้งค่าเกม ")]
    public int score = 100;
    public float timeRemaining = 60f;
    public bool isGameover = false;

    [Header(" UI ")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI resultText;


    void Update()
    {
        if(!isGameover)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
            }
            else {
                timeRemaining = 0;
                GameOver();
            }
            UpdateUI();// อัปเดตตัวเลขบนจอ
        }

    }

    void UpdateUI()
    {
        if(scoreText != null) scoreText.text = "Score : "+ score;

        if (timeText != null) timeText.text = "time : " + timeRemaining.ToString("F0");
    }

    public void Addtime(float amount)
    {
        timeRemaining += amount;
        UpdateUI();
    }
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateUI();
    }

    public void Debugscore(int amount)
    {
        if (isGameover) return;

        score -= amount;
        Debug.Log("โดนหักคะแนน  เหลือ" + score);

        if (score <= 0)
        {
            score = 0; //ล็อคไว้ที่ 0 ไม่ให้ติดบลบ
            GameOver();
        }
        UpdateScoretext();
    }

    // Update is called once per frame
    void UpdateScoretext()
    {
        if(scoreText != null)
        {
            scoreText.text = "Score : " + score;
        }
    }

    public void GameOver()
    {
        isGameover = true;
        Debug.Log("-- Game Over --");
    }
    public void GameWin()
    {
        if (isGameover) return;
        isGameover = true; // หยุดเวลา
        Debug.Log("-- YOU WIN --");

        // คำนวณคะแนนโบนัสจากเวลาที่เหลือ (Optional)
        score += (int)timeRemaining * 10;
        UpdateUI();

        if (resultText != null)
        {
            resultText.text = "YOU WIN!";
            resultText.color = Color.green;
        }
    }
    // ซ่อน text ตอนระเบิด
    public void HideGameUI()
    {
        if (scoreText != null) scoreText.gameObject.SetActive(false); // ปิดคะแนน
        if (timeText != null) timeText.gameObject.SetActive(false);   // ปิดเวลา
    }
}
