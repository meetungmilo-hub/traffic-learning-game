using UnityEngine;
using Controller; // CharacterMover

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(CharacterMover))]
public class PedestrianWalkerWaypoints : MonoBehaviour
{
    [Header("ช่วงทางม้าลาย (index ของ waypoint)")]
    public int crossingStartIndex = 2;
    public int crossingEndIndex = 3;

    [Header("Path จุดที่ให้เดินเรียงกัน")]
    public Transform[] waypoints;

    [Header("ไฟคนข้าม (ถ้าใส่ จะหยุดรอไฟเขียวตอนอยู่บนทางม้าลาย)")]
    public PedestrianSignal signal;

    [Header("ตั้งค่าเดิน")]
    public float speed = 1.2f;
    public float arriveDist = 0.05f;

    [Header("วนลูปไหม")]
    public bool loop = true;

    CharacterController cc;
    CharacterMover mover;

    int index = 0;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        mover = GetComponent<CharacterMover>();
    }

    void Start()
    {
        if (waypoints != null && waypoints.Length > 0 && waypoints[0] != null)
        {
            transform.position = waypoints[0].position;
            index = 1; // เริ่มเดินไปจุดถัดไป
        }
    }

    void Update()
    {
        if (waypoints == null || waypoints.Length < 2)
        {
            StopAnim();
            return;
        }

        // 🔴 เช็คว่าอยู่ในช่วงข้ามถนนไหม
        bool isInCrossing =
            index >= crossingStartIndex &&
            index <= crossingEndIndex;

        // ถ้าอยู่ในช่วงข้าม + ไฟแดง → หยุด
        if (isInCrossing && signal != null && !signal.CanWalkNow)
        {
            StopAnim();
            return;
        }

        Transform target = waypoints[index];
        if (target == null)
        {
            StopAnim();
            return;
        }

        Vector3 dir = target.position - transform.position;
        dir.y = 0f;

        // ถึง waypoint แล้ว
        if (dir.magnitude < arriveDist)
        {
            index++;

            if (index >= waypoints.Length)
            {
                if (loop) index = 0;
                else
                {
                    StopAnim();
                    enabled = false;
                    return;
                }
            }
            StopAnim();
            return;
        }

        // เดิน
        Vector3 move = dir.normalized * speed * Time.deltaTime;
        cc.Move(move);

        Vector3 lookTarget = transform.position + dir;
        mover.SetInput(new Vector2(0f, 1f), lookTarget, false, false);
    }


    void StopAnim()
    {
        mover.SetInput(Vector2.zero, transform.position + transform.forward, false, false);
    }
}
