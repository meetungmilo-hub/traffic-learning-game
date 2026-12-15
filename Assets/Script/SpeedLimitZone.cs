using UnityEngine;

public class SpeedLimitZone : MonoBehaviour
{
    [Header("ตั้งค่าลิมิตความเร็ว")]
    [SerializeField] private float speedLimitKmh = 50f;   // ลิมิต (Km/h)
    [SerializeField] private float tolerance = 0f;        // เผื่อเกินนิดหน่อย ถ้าไม่อยากเผื่อให้ 0

    [Header("คะแนน & UI")]
    [SerializeField] private int penaltyPoints = 50;      // หักกี่คะแนนเมื่อความเร็วเกิน
    [SerializeField] private string carTag = "Car";       // Tag ของรถ
    [SerializeField] private Carcontroller1 carController;
    [SerializeField] private RedLightPenaltyUI penaltyUI;
    [SerializeField] private string warningMessage = "ความเร็วเกินลิมิต -{0} คะแนน";

    private bool hasTriggered = false; // กันโดนซ้ำหลายครั้งในครั้งเดียวกัน

    private void OnTriggerEnter(Collider other)
    {
        // กันชนซ้ำ (ถ้าต้องการให้โดนได้ทุกครั้งที่เข้าโซนนี้ ก็ลบบรรทัดนี้กับ hasTriggered = true ด้านล่าง)
        if (hasTriggered) return;

        // เช็คว่าเป็นรถไหม (ลูก Body ก็ได้ หรือ root ก็ได้)
        if (!IsCar(other))
        {
            Debug.Log("[SpeedLimit] ออกจากฟังก์ชัน เพราะ tag ไม่ใช่ Car");
            return;
        }

        if (carController == null)
        {
            Debug.LogError("[SpeedLimit] carController ยังไม่ถูกเซ็ต");
            return;
        }

        float currentSpeed = carController.GetSpeed();
        Debug.Log($"[SpeedLimit] ความเร็วปัจจุบัน = {currentSpeed} Km/h, Limit = {speedLimitKmh}");

        if (currentSpeed > speedLimitKmh + tolerance)
        {
            hasTriggered = true;

            // หักคะแนน
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddRedLightViolation(penaltyPoints);
            }
            else
            {
                Debug.LogError("[SpeedLimit] ScoreManager.Instance == null");
            }

            // เตือนบนจอ
            if (penaltyUI != null)
            {
                string msg = string.Format(warningMessage, penaltyPoints);
                penaltyUI.ShowWarning(msg);
            }
            else
            {
                Debug.LogWarning("[SpeedLimit] ยังไม่ได้เซ็ต penaltyUI");
            }
        }
    }

    private bool IsCar(Collider other)
    {
        if (other.CompareTag(carTag)) return true;

        Transform root = other.attachedRigidbody
            ? other.attachedRigidbody.transform
            : other.transform.root;

        return root.CompareTag(carTag);
    }

    // ถ้าอยากให้โดนใหม่ทุกครั้งที่ออก–เข้า ให้ reset flag ตอนออกจาก trigger
    private void OnTriggerExit(Collider other)
    {
        if (IsCar(other))
            hasTriggered = false;
    }
}
