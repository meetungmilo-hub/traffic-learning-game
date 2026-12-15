using UnityEngine;

public class CarAIController : MonoBehaviour
{
    [Header("Path")]
    public Transform pathRoot;              // GameObject ที่มีลูกเป็น P0, P1, ...
    public float maxSpeed = 10f;
    public float acceleration = 5f;
    public float turnSpeed = 5f;
    public float waypointReachDistance = 1.0f;

    [Header("Traffic Light")]
    public BKKTrafficLightController controller;   // ตัวควบคุมไฟ (BKKTrafficLightController / TIntersection)
    public Direction direction;                   // NS / EW ของเลนนี้
    public LaneType laneType = LaneType.Straight; // ส่วนใหญ่ใช้ Straight
    public string trafficStopTag = "TrafficStop"; // tag ของ Trigger หน้าไฟแดง

    [Header("Follow Front Car")]
    public float frontCheckDistance = 8f;      // ระยะมองหารถคันหน้า
    public float minFollowDistance = 3f;       // ระยะใกล้สุดที่ยอมให้เข้าไปจ่อ
    public LayerMask carLayer;                 // Layer ของรถ (เช่น CarAI)

    private Transform[] waypoints;
    private int currentIndex = 0;
    private float currentSpeed = 0f;
    private bool mustStopByLight = false;      // หยุดเพราะไฟแดง
    private bool mustSlowByCar = false;        // ต้องชะลอเพราะรถคันหน้า
    private float targetSpeed = 0f;


    private void Start()
    {
       
        if (pathRoot == null)
        {
            Debug.LogError("[CarAI] pathRoot ยังว่างอยู่!");
            return;
        }

        // เก็บ waypoint
        int count = pathRoot.childCount;
        waypoints = new Transform[count];
        for (int i = 0; i < count; i++)
        {
            waypoints[i] = pathRoot.GetChild(i);
        }

        // ✅ เลือก index ที่ใกล้ตำแหน่งรถที่สุด
        currentIndex = GetClosestWaypointIndex();
    

}

    private void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        // 1) เช็คคันหน้าก่อน
        CheckFrontCar();

        // 2) คำนวณ targetSpeed จากไฟแดง + รถคันหน้า
        if (mustStopByLight)
        {
            targetSpeed = 0f;
        }
        else if (mustSlowByCar)
        {
            // ถ้าเจอรถคันหน้า → ชะลอ
            targetSpeed = Mathf.Min(targetSpeed, maxSpeed * 0.3f); // ช้าลงเหลือประมาณ 30%
        }
        else
        {
            // ปกติวิ่งที่ maxSpeed
            targetSpeed = maxSpeed;
        }

        // 3) ปรับ currentSpeed เข้าใกล้ targetSpeed
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime);

        // 4) เดินตาม path
        MoveAlongPath();
    }

    private void MoveAlongPath()
    {
        Transform target = waypoints[currentIndex];

        // ทิศทางไป waypoint
        Vector3 dir = (target.position - transform.position);
        dir.y = 0f; // ไม่เอาความสูง

        if (dir.magnitude < waypointReachDistance)
        {
            // ถึงจุดนี้แล้ว ไปจุดถัดไป (วนลูป)
            currentIndex = (currentIndex + 1) % waypoints.Length;
            return;
        }

        // หมุนไปหาทิศทาง
        if (dir != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
        }

        // เคลื่อนที่ไปข้างหน้า
        transform.position += transform.forward * currentSpeed * Time.deltaTime;
    }

    // ---------- ส่วนหยุดไฟแดง ----------

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag(trafficStopTag)) return;
        if (controller == null) return;

        // ถ้าไฟไม่เขียว = ต้องหยุด
        bool isGreen = controller.IsGreen(direction, laneType);
        mustStopByLight = !isGreen;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(trafficStopTag)) return;
        // ออกจากโซนหยุดไฟแดงแล้ว → ไม่ต้องหยุดเพราะไฟแดง
        mustStopByLight = false;
    }

    // ---------- ส่วนกันชนคันหน้า ----------

    private void CheckFrontCar()
    {
        // จุดยิง Ray จากจมูกรถนิดนึง
        Vector3 origin = transform.position + transform.forward * 1.5f + Vector3.up * 0.5f;
        Ray ray = new Ray(origin, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, frontCheckDistance, carLayer))
        {
            // เจอรถคันหน้าในระยะ frontCheckDistance
            float dist = hit.distance;

            if (dist < minFollowDistance)
            {
                // ถ้าใกล้มาก → ตั้ง targetSpeed ใกล้ 0
                mustSlowByCar = true;
                targetSpeed = 0f;
            }
            else
            {
                // ถ้าห่างพอสมควร → ลดความเร็วตามระยะ
                float t = Mathf.InverseLerp(minFollowDistance, frontCheckDistance, dist);
                targetSpeed = maxSpeed * t; // ยิ่งใกล้ยิ่งช้า
                mustSlowByCar = true;
            }
        }
        else
        {
            // ไม่เจออะไรข้างหน้า → ไม่ต้องชะลอจากรถ
            mustSlowByCar = false;
        }

        // (ถ้าอยากดีบักดู ray)
        Debug.DrawRay(origin, transform.forward * frontCheckDistance, Color.red);
    }
private int GetClosestWaypointIndex()
{
    int closestIndex = 0;
    float closestDist = Mathf.Infinity;
    Vector3 pos = transform.position;

    for (int i = 0; i < waypoints.Length; i++)
    {
        float d = Vector3.SqrMagnitude(waypoints[i].position - pos);
        if (d < closestDist)
        {
            closestDist = d;
            closestIndex = i;
        }
    }

    return closestIndex;
}
}
    