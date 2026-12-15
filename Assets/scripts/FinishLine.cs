using UnityEngine;

public class FinishLine : MonoBehaviour
{
    // ฟังก์ชันนี้จะทำงานเมื่อมีอะไรวิ่งผ่านเส้นชัย
    private void OnTriggerEnter(Collider other)
    {
        // พยายามหาว่าสิ่งที่ชน มีสคริปต์ SpeedBomb ติดอยู่ไหม
        SpeedBomb carScript = other.GetComponent<SpeedBomb>();

        // ถ้าหาไม่เจอที่ตัวรถ ลองหาที่ตัวแม่ (เผื่อ Collider ไปติดที่ล้อหรือตัวถัง)
        if (carScript == null)
        {
            carScript = other.GetComponentInParent<SpeedBomb>();
        }

        // ถ้าเจอสคริปต์ระเบิด แปลว่ารถของผู้เล่นเข้ามาชนแล้ว
        if (carScript != null)
        {
            carScript.WinGame(); // สั่งให้ชนะทันที!

            // (Optional) อยากให้มีเสียงชนะ หรือเอฟเฟกต์พลุ ใส่ตรงนี้ได้เลย
        }
    }
}