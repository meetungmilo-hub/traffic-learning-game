using UnityEngine;

public class CarCollisionPenalty : MonoBehaviour
{
    [Header("Penalty Settings")]
    public int collisionPenalty = 150;         // จำนวนแต้มที่ถูกหัก
    public string aiCarTag = "CarAI";         // Tag ของรถ AI

    [Header("UI แจ้งเตือน")]
    public CarPenaltyUI uiWarning;            // ลากสคริปต์ UI มาใส่

    private void OnCollisionEnter(Collision collision)
    {
        // ถ้าชนรถ AI
        if (collision.collider.CompareTag(aiCarTag))
        {
            Debug.Log("[Penalty] Player ชนรถ AI! หักคะแนน " + collisionPenalty);

            // หักคะแนน
            ScoreManager.Instance.AddRedLightViolation(collisionPenalty);

            // แสดง UI ถ้ามี
            if (uiWarning != null)
                uiWarning.ShowPenalty("Hit another car! -150");

        }
    }
}
