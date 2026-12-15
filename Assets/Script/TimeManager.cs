using UnityEngine;
using TMPro;  // ถ้าใช้ TextMeshPro

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;   // เอาไว้ให้สคริปต์อื่นเรียก AddTime ได้ง่าย

    [Header("ตั้งเวลาเริ่มต้น (วินาที)")]
    public float startTime = 120f;        // ตั้งจาก Inspector ได้ เช่น 120 วิ

    [Header("UI")]
    public TextMeshProUGUI timerText;     // ลาก Text ที่แสดงเวลาใส่ช่องนี้
    public GameObject GameoverPanel;
    public GameObject TimePass;
    public GameObject TimeFail;
    

    private float currentTime;
    private bool isCounting = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        // ถ้าอยากให้ข้ามฉากแล้วยังอยู่
        //DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        currentTime = startTime;
        UpdateTimerUI();
    }

    private void Update()
    {
        if (!isCounting) return;

        currentTime -= Time.deltaTime;
        if (currentTime <= 0f)
        {
            currentTime = 0f;
            isCounting = false;
            TimeUp();
        }

        UpdateTimerUI();
    }

    // เรียกตอนเก็บไอเท็มเพิ่มเวลา
    public void AddTime(float amount)
    {
        currentTime += amount;
        UpdateTimerUI();
    }

    // ใช้ถ้าต้องการเซ็ตเวลาใหม่ตรง ๆ
    public void SetTime(float seconds)
    {
        currentTime = Mathf.Max(0, seconds);
        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        if (timerText == null) return;

        int seconds = Mathf.CeilToInt(currentTime);
        int minutes = seconds / 60;
        int secs = seconds % 60;

        timerText.text = $"{minutes:00}:{secs:00}";
    }

    private void TimeUp()
    {
        Debug.Log("หมดเวลาแล้ว!");
        GameoverPanel.SetActive(true);
        // TODO: ใส่ Game Over / หยุดรถ / เปิดหน้า UI หมดเวลา
    }

    public float CurrentTime
    {
        get { return currentTime; }
    }

}
