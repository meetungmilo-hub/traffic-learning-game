using System.Collections;
using UnityEngine;

public class IntersectionTrafficLightTurn : MonoBehaviour
{
    [Header("NS Straight")]
    public GameObject[] nsStraightGreen;
    public GameObject[] nsStraightRed;

    [Header("NS Left")]
    public GameObject[] nsLeftGreen;
    public GameObject[] nsLeftRed;

    [Header("EW Straight")]
    public GameObject[] ewStraightGreen;
    public GameObject[] ewStraightRed;

    [Header("EW Left")]
    public GameObject[] ewLeftGreen;
    public GameObject[] ewLeftRed;

    [Header("Timing")]
    public float straightGreenTime = 8f;
    public float leftGreenTime = 4f;
    public float allRedTime = 1f;

    public enum Phase
    {
        NS_Straight,
        NS_Left,
        EW_Straight,
        EW_Left
    }

    public Phase currentPhase { get; private set; }

    void Start()
    {
        StartCoroutine(TrafficCycle());
    }

    IEnumerator TrafficCycle()
    {
        while (true)
        {
            // 1) NS ตรง
            currentPhase = Phase.NS_Straight;
            SetAllRed();
            SetGroup(nsStraightGreen, nsStraightRed, true);
            yield return new WaitForSeconds(straightGreenTime);

            SetAllRed();
            yield return new WaitForSeconds(allRedTime);

            // 2) NS เลี้ยว
            currentPhase = Phase.NS_Left;
            SetAllRed();
            SetGroup(nsLeftGreen, nsLeftRed, true);
            yield return new WaitForSeconds(leftGreenTime);

            SetAllRed();
            yield return new WaitForSeconds(allRedTime);

            // 3) EW ตรง
            currentPhase = Phase.EW_Straight;
            SetAllRed();
            SetGroup(ewStraightGreen, ewStraightRed, true);
            yield return new WaitForSeconds(straightGreenTime);

            SetAllRed();
            yield return new WaitForSeconds(allRedTime);

            // 4) EW เลี้ยว
            currentPhase = Phase.EW_Left;
            SetAllRed();
            SetGroup(ewLeftGreen, ewLeftRed, true);
            yield return new WaitForSeconds(leftGreenTime);

            SetAllRed();
            yield return new WaitForSeconds(allRedTime);
        }
    }

    void SetAllRed()
    {
        // ปิดเขียวหมด เปิดแดงหมด
        SetGroup(nsStraightGreen, nsStraightRed, false);
        SetGroup(nsLeftGreen, nsLeftRed, false);
        SetGroup(ewStraightGreen, ewStraightRed, false);
        SetGroup(ewLeftGreen, ewLeftRed, false);
    }

    void SetGroup(GameObject[] green, GameObject[] red, bool greenOn)
    {
        foreach (var g in green) if (g) g.SetActive(greenOn);
        foreach (var r in red) if (r) r.SetActive(!greenOn);
    }

    //ให้ StopLine เรียกใช้
    public bool IsGreen(Direction dir, LaneType lane)
    {
        switch (dir)
        {
            case Direction.NS:
                if (lane == LaneType.Straight)
                    return currentPhase == Phase.NS_Straight;
                else
                    return currentPhase == Phase.NS_Left;

            case Direction.EW:
                if (lane == LaneType.Straight)
                    return currentPhase == Phase.EW_Straight;
                else
                    return currentPhase == Phase.EW_Left;
        }
        return false;
    }
}

// enum แยกออกมาไว้ไฟล์อื่นก็ได้
public enum Direction { NS, EW }
public enum LaneType { Straight, Left }
