using UnityEngine;

public class TrafficStopZone : MonoBehaviour
{
    [Header("แยกนี้ใช้ไฟไหน")]
    public BKKTrafficLightController controller;   // หรือ TIntersectionTrafficLight ก็ได้
    public Direction direction;                   // NS / EW ตามเลนของกล่องนี้
    public LaneType laneType = LaneType.Straight;

    private void OnDrawGizmos()
    {
        // วาดกรอบให้เห็นเวลาเลือกใน Scene (ไม่จำเป็น แต่อำนวยความสะดวก)
        Gizmos.color = Color.red;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
    }
}
