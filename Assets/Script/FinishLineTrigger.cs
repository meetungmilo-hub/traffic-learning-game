using UnityEngine;

public class FinishLineTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // ให้รถของเราใส่ Tag = "Player"
        if (!other.CompareTag("Car"))
            return;

        // ดึงเวลาและคะแนนปัจจุบัน
        float time = TimeManager.Instance != null ? TimeManager.Instance.CurrentTime : 0f;
        int score = ScoreManager.Instance != null ? ScoreManager.Instance.score : 0;

        // หา GameOverManaget ในฉาก
        GameOverManaget gm = FindObjectOfType<GameOverManaget>();
        if (gm != null)
        {
            gm.GameOver(time, score);
            Debug.Log($"FinishLineTrigger -> เข้าเส้นชัยแล้ว! time = {time}, score = {score}");
        }
        else
        {
            Debug.LogError("FinishLineTrigger: หา GameOverManaget ไม่เจอในฉาก!");
        }
    }
}


