using UnityEngine;

public class PedestrianSignal : MonoBehaviour
{
    public BKKTrafficLightController controller;

    [Header("ข้ามถนนฝั่งไหน")]
    public Direction carDirectionToStop = Direction.NS; // ถ้าคนข้ามถนนแนว NS ให้รถฝั่ง NS ต้องแดง
    public LaneType lane = LaneType.Straight;

    [Header("ไฟคนข้าม")]
    public GameObject pedRed;
    public GameObject pedGreen;

    [Header("เหลืองให้ถือว่าห้ามข้าม")]
    public bool yellowAsStop = true;

    public bool CanWalkNow { get; private set; }

    void Update()
    {
        if (controller == null) return;

        bool carRed = controller.IsRed(carDirectionToStop, lane);
        bool carYellow = controller.IsYellow(carDirectionToStop, lane);

        CanWalkNow = carRed && (!yellowAsStop || !carYellow);

        if (pedGreen) pedGreen.SetActive(CanWalkNow);
        if (pedRed) pedRed.SetActive(!CanWalkNow);
    }
}
