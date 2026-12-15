using UnityEngine;

public class CarCameraOrbit : MonoBehaviour
{
    public Transform target; // ลากตัวรถใส่ช่องนี้
    public float distance = 10f; // ระยะห่างของกล้องกับตัวรถ
    public float sensitivity = 5.0f; // ความไวของเม้าส์


    private float currentX = 0.0f;
    private float currentY = 20.0f;// มุมเงยเริ่มต้น
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       Cursor.lockState = CursorLockMode.Locked;//ซ่อนเม้าส์และล็อคไว้กลางจอ(กด esc เพื่อยกเลิกตอนเลิกเล่น)

       Cursor.visible = false;
    }
    void LateUpdate()
    {
        if (target != null) {

            //รับค่าจากตัวเม้าส
            currentX += Input.GetAxis("Mouse X") * sensitivity;
            currentY -= Input.GetAxis("Mouse Y") * sensitivity;

            // จำกัดมุมเงย
            currentY = Mathf.Clamp(currentY, 5, 80);

            //คำนวณการหมุนและตำแหน่ง
            Vector3 dir = new Vector3(0, 0, -distance);
            Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);

            // อัปเดตตำแหน่งกล้อง (เอาตำแหน่งรถ + ระยะห่างที่หมุนแล้ว)
            transform.position = target.position + rotation * dir;

            // ทำให้กล้องหันไปมองที่รถเสมอ
            transform.LookAt(target.position);

        }  
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
