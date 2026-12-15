using System.Collections;
using UnityEngine;


public class TIntersectionTrafficLightController : MonoBehaviour
{
    [Header("กลุ่มไฟถนนหลัก (แนวบน-ล่าง : NS)")]
    public Light[] nsStraightRed;
    public Light[] nsStraightYellow;
    public Light[] nsStraightGreen;

    [Header("กลุ่มไฟถนนรอง (แนวนอนเข้ามา : EW)")]
    public Light[] ewStraightRed;
    public Light[] ewStraightYellow;
    public Light[] ewStraightGreen;

    [Header("เวลาแต่ละเฟส (วินาที)")]
    public float mainGreenTime = 12f;  // ถนนหลักเขียว
    public float sideGreenTime = 7f;   // ถนนรองเขียว
    public float yellowTime = 2f;      // เหลือง
    public float allRedTime = 1f;      // แดงทุกทางช่วงสั้น ๆ

    private Coroutine cycleRoutine;

    private void Start()
    {
        cycleRoutine = StartCoroutine(TrafficCycle());
    }

    private IEnumerator TrafficCycle()
    {
        while (true)
        {
            // 1) ถนนหลักเขียว / ถนนรองแดง
            SetNS(false, false, true);   // R, Y, G
            SetEW(true, false, false);
            yield return new WaitForSeconds(mainGreenTime);

            // 2) ถนนหลักเหลือง / ถนนรองแดง
            SetNS(false, true, false);
            SetEW(true, false, false);
            yield return new WaitForSeconds(yellowTime);

            // 3) แดงทุกทาง
            SetNS(true, false, false);
            SetEW(true, false, false);
            yield return new WaitForSeconds(allRedTime);

            // 4) ถนนรองเขียว / ถนนหลักแดง
            SetNS(true, false, false);
            SetEW(false, false, true);
            yield return new WaitForSeconds(sideGreenTime);

            // 5) ถนนรองเหลือง / ถนนหลักแดง
            SetNS(true, false, false);
            SetEW(false, true, false);
            yield return new WaitForSeconds(yellowTime);

            // 6) แดงทุกทางอีกครั้ง แล้ววนกลับข้อ 1
            SetNS(true, false, false);
            SetEW(true, false, false);
            yield return new WaitForSeconds(allRedTime);
        }
    }

    // ===== ฟังก์ชันใช้กับ AI หรือ RedLightChecker =====

    public bool IsGreen(Direction dir, LaneType laneType)
    {
        // ในสามแยกนี้มีแต่เลนตรง เลยไม่สน laneType
        if (dir == Direction.NS)
            return AnyOn(nsStraightGreen);
        else
            return AnyOn(ewStraightGreen);
    }

    public bool IsRed(Direction dir, LaneType laneType)
    {
        if (dir == Direction.NS)
            return AnyOn(nsStraightRed);
        else
            return AnyOn(ewStraightRed);
    }

    public bool IsYellow(Direction dir, LaneType laneType)
    {
        if (dir == Direction.NS)
            return AnyOn(nsStraightYellow);
        else
            return AnyOn(ewStraightYellow);
    }

    // ===== helper =====

    private void SetNS(bool red, bool yellow, bool green)
    {
        SetGroup(nsStraightRed, red);
        SetGroup(nsStraightYellow, yellow);
        SetGroup(nsStraightGreen, green);
    }

    private void SetEW(bool red, bool yellow, bool green)
    {
        SetGroup(ewStraightRed, red);
        SetGroup(ewStraightYellow, yellow);
        SetGroup(ewStraightGreen, green);
    }

    private void SetGroup(Light[] lights, bool on)
    {
        if (lights == null) return;
        foreach (var l in lights)
            if (l != null) l.enabled = on;
    }

    private bool AnyOn(Light[] lights)
    {
        if (lights == null) return false;
        foreach (var l in lights)
            if (l != null && l.enabled) return true;
        return false;
    }
}
