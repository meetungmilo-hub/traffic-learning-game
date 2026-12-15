using System.Collections;
using UnityEngine;

// คุมไฟตรง + ไฟเลี้ยว ของสี่แยกแบบกรุงเทพ
public class BKKTrafficLightController : MonoBehaviour
{
    [Header("NS Straight (บน-ล่าง วิ่งตรง)")]
    public Light[] nsStraightGreen;
    public Light[] nsStraightYellow;
    public Light[] nsStraightRed;

    [Header("NS Turn Right (ไฟลูกศรเลี้ยวขวา)")]
    public Light[] nsTurnGreen;
    public Light[] nsTurnYellow;
    public Light[] nsTurnRed;

    [Header("EW Straight (ซ้าย-ขวา วิ่งตรง)")]
    public Light[] ewStraightGreen;
    public Light[] ewStraightYellow;
    public Light[] ewStraightRed;

    [Header("EW Turn Right (ไฟลูกศรเลี้ยวขวา)")]
    public Light[] ewTurnGreen;
    public Light[] ewTurnYellow;
    public Light[] ewTurnRed;

    [Header("Timing (วินาที)")]
    public float straightGreenTime = 6f;  // เขียวตรง
    public float turnGreenTime = 2.5f;      // เขียวเลี้ยว
    public float yellowTime = 1.5f;         // เหลือง
    public float allRedTime = 0.5f;         // แดงหมดทุกทิศ

    // ตัวแปรไว้เก็บ Coroutine ของไฟปกติ
    private Coroutine cycleRoutine;

    // ใช้สำหรับโหมดบังคับแดง (ตอนมีคนข้ามถนน)
    public bool isForcedRed = false;

    private void Start()
    {
        cycleRoutine = StartCoroutine(TrafficCycle());
    }

    IEnumerator TrafficCycle()
    {
        while (true)
        {
            // ถ้าเข้าโหมดบังคับแดง ก็รอจนกว่าจะปลดล็อก
            while (isForcedRed)
            {
                SetAllRed();
                yield return null; // รอเฟรมถัดไป
            }

            // PHASE 1 : NS ตรง + เลี้ยวขวา เขียว
            SetAllRed();
            SetStraight(ns: true, ew: false);
            SetTurn(ns: true, ew: false);
            yield return new WaitForSeconds(straightGreenTime);

            SetStraightYellow(ns: true, ew: false);
            SetTurnYellow(ns: true, ew: false);
            yield return new WaitForSeconds(yellowTime);

            SetAllRed();
            yield return new WaitForSeconds(allRedTime);

            // PHASE 2 : NS เลี้ยวขวาอย่างเดียว
            SetAllRed();
            SetTurnOnly(ns: true, ew: false);
            yield return new WaitForSeconds(turnGreenTime);

            SetAllRed();
            yield return new WaitForSeconds(allRedTime);

            // PHASE 3 : EW ตรง + เลี้ยวขวา เขียว
            SetAllRed();
            SetStraight(ns: false, ew: true);
            SetTurn(ns: false, ew: true);
            yield return new WaitForSeconds(straightGreenTime);

            SetStraightYellow(ns: false, ew: true);
            SetTurnYellow(ns: false, ew: true);
            yield return new WaitForSeconds(yellowTime);

            SetAllRed();
            yield return new WaitForSeconds(allRedTime);

            // PHASE 4 : EW เลี้ยวขวาอย่างเดียว
            SetAllRed();
            SetTurnOnly(ns: false, ew: true);
            yield return new WaitForSeconds(turnGreenTime);

            SetAllRed();
            yield return new WaitForSeconds(allRedTime);
        }
    }

    // ---------- helpers ----------
    void SetAllRed()
    {
        SetLights(nsStraightGreen, nsStraightYellow, nsStraightRed, false, false, true);
        SetLights(nsTurnGreen, nsTurnYellow, nsTurnRed, false, false, true);
        SetLights(ewStraightGreen, ewStraightYellow, ewStraightRed, false, false, true);
        SetLights(ewTurnGreen, ewTurnYellow, ewTurnRed, false, false, true);
    }

    void SetStraight(bool ns, bool ew)
    {
        if (ns) SetLights(nsStraightGreen, nsStraightYellow, nsStraightRed, true, false, false);
        if (ew) SetLights(ewStraightGreen, ewStraightYellow, ewStraightRed, true, false, false);
    }

    void SetTurn(bool ns, bool ew)
    {
        if (ns) SetLights(nsTurnGreen, nsTurnYellow, nsTurnRed, true, false, false);
        if (ew) SetLights(ewTurnGreen, ewTurnYellow, ewTurnRed, true, false, false);
    }

    void SetStraightYellow(bool ns, bool ew)
    {
        if (ns) SetLights(nsStraightGreen, nsStraightYellow, nsStraightRed, false, true, false);
        if (ew) SetLights(ewStraightGreen, ewStraightYellow, ewStraightRed, false, true, false);
    }

    void SetTurnYellow(bool ns, bool ew)
    {
        if (ns) SetLights(nsTurnGreen, nsTurnYellow, nsTurnRed, false, true, false);
        if (ew) SetLights(ewTurnGreen, ewTurnYellow, ewTurnRed, false, true, false);
    }

    void SetTurnOnly(bool ns, bool ew)
    {
        if (ns) SetLights(nsTurnGreen, nsTurnYellow, nsTurnRed, true, false, false);
        if (ew) SetLights(ewTurnGreen, ewTurnYellow, ewTurnRed, true, false, false);
    }

    void SetLights(Light[] green, Light[] yellow, Light[] red, bool g, bool y, bool r)
    {
        foreach (var l in green) if (l) l.enabled = g;
        foreach (var l in yellow) if (l) l.enabled = y;
        foreach (var l in red) if (l) l.enabled = r;
    }

    public bool IsGreen(Direction dir, LaneType lane)
    {
        Light[] greens = null;

        if (dir == Direction.NS)
            greens = (lane == LaneType.Straight) ? nsStraightGreen : nsTurnGreen;
        else
            greens = (lane == LaneType.Straight) ? ewStraightGreen : ewTurnGreen;

        if (greens == null) return false;

        foreach (var l in greens)
        {
            if (l != null && l.enabled)
                return true;
        }
        return false;
    }

    // เรียกจาก PedestrianCrossing ตอนมีคนจะข้าม
    public void ForceRed()
    {
        if (isForcedRed) return;

        isForcedRed = true;

        // หยุด cycle ปกติ แล้วเปิดแดงทุกทิศ
        if (cycleRoutine != null)
            StopCoroutine(cycleRoutine);

        SetAllRed();
    }

    // เรียกตอนคนข้ามเสร็จ
    public void ReturnToNormalCycle()
    {
        if (!isForcedRed) return;

        isForcedRed = false;

        // เริ่ม cycle ปกติใหม่
        if (cycleRoutine != null)
            StopCoroutine(cycleRoutine);

        cycleRoutine = StartCoroutine(TrafficCycle());
    }
    public bool IsRed(Direction dir, LaneType lane)
    {
        Light[] reds = null;

        if (dir == Direction.NS)
            reds = (lane == LaneType.Straight) ? nsStraightRed : nsTurnRed;
        else
            reds = (lane == LaneType.Straight) ? ewStraightRed : ewTurnRed;

        if (reds == null) return false;

        foreach (var l in reds)
            if (l != null && l.enabled) return true;

        return false;
    }

    public bool IsYellow(Direction dir, LaneType lane)
    {
        Light[] ys = null;

        if (dir == Direction.NS)
            ys = (lane == LaneType.Straight) ? nsStraightYellow : nsTurnYellow;
        else
            ys = (lane == LaneType.Straight) ? ewStraightYellow : ewTurnYellow;

        if (ys == null) return false;

        foreach (var l in ys)
            if (l != null && l.enabled) return true;

        return false;
    }

}
