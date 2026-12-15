using UnityEngine;

public class RedLightChecker : MonoBehaviour
{
    [Header("อ้างอิง Traffic Controller แบบ 4 แยก")]
    public BKKTrafficLightController controller;      // ต้องลากให้ไม่เป็น None

    [Header("เลือกทิศของเลนนี้")]
    public Direction direction;                       // NS หรือ EW
    public LaneType laneType;                         // Straight หรือ Turn

    [Header("UI & คะแนน")]
    public RedLightPenaltyUI penaltyUI;               // ลาก Canvas ที่มี RedLightPenaltyUI
    public int penaltyPoints = 100;                   // หัก 100 ตามที่ต้องการ
    public string carTag = "Car";                     // Tag ของรถ

    [Header("ถือว่าเหลืองผิดไหม")]
    public bool yellowIsViolation = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[RLC] OnTriggerEnter with {other.name}, tag = {other.tag}");

        // 1) ต้องเป็นรถเท่านั้น
        if (!other.CompareTag(carTag))
        {
            Debug.Log("[RLC] ออกจากฟังก์ชัน เพราะ tag ไม่ใช่ Car");
            return;
        }

        if (controller == null)
        {
            Debug.LogError("[RLC] controller == null (ยังไม่ได้ลาก BKKTrafficLightController)");
            return;
        }

        // 2) ดูสถานะไฟ
        bool isGreen = controller.IsGreen(direction, laneType);
        bool redOn = IsRedOn();
        bool yellowOn = IsYellowOn();

        Debug.Log($"[RLC] dir={direction}, lane={laneType}, Green={isGreen}, Red={redOn}, Yellow={yellowOn}");

        // ถ้าไฟเขียว = ไม่ผิด
        if (isGreen)
        {
            Debug.Log("[RLC] ผ่านได้ เพราะไฟเขียว");
            return;
        }

        bool violated = false;

        if (redOn) violated = true;
        if (yellowIsViolation && yellowOn) violated = true;

        Debug.Log($"[RLC] violated = {violated}");

        if (!violated)
        {
            Debug.Log("[RLC] ไม่ถือว่าฝ่า เพราะไม่เข้าเงื่อนไขไฟแดง/เหลือง");
            return;
        }

        // 3) หักคะแนน
        // 3) หักคะแนน
        if (ScoreManager.Instance != null)
        {
            Debug.Log($"[RLC] เรียกหักคะแนนไฟแดง {penaltyPoints}");
            ScoreManager.Instance.AddRedLightViolation(penaltyPoints);
        }
        else
        {
            Debug.LogError("[RLC] ScoreManager.Instance == null");
        }


        // 4) แสดง UI
        if (penaltyUI != null)
        {
            Debug.Log("[RLC] เรียก penaltyUI.ShowWarning()");
            penaltyUI.ShowWarning();
        }
        else
        {
            Debug.LogWarning("[RLC] penaltyUI ยังไม่ถูกเซ็ตใน Inspector");
        }
    }

    private bool IsRedOn()
    {
        Light[] reds = (direction == Direction.NS)
            ? (laneType == LaneType.Straight ? controller.nsStraightRed : controller.nsTurnRed)
            : (laneType == LaneType.Straight ? controller.ewStraightRed : controller.ewTurnRed);

        return CheckLightArray("[RLC] Red", reds);
    }

    private bool IsYellowOn()
    {
        Light[] yellows = (direction == Direction.NS)
            ? (laneType == LaneType.Straight ? controller.nsStraightYellow : controller.nsTurnYellow)
            : (laneType == LaneType.Straight ? controller.ewStraightYellow : controller.ewTurnYellow);

        return CheckLightArray("[RLC] Yellow", yellows);
    }

    private bool CheckLightArray(string label, Light[] lights)
    {
        if (lights == null)
        {
            Debug.LogWarning($"{label} array == null");
            return false;
        }

        bool anyOn = false;
        foreach (var l in lights)
        {
            if (l == null)
            {
                Debug.LogWarning($"{label} มี element เป็น null");
                continue;
            }

            if (l.enabled)
            {
                anyOn = true;
            }
        }

        Debug.Log($"{label} anyOn = {anyOn}");
        return anyOn;
    }
}
