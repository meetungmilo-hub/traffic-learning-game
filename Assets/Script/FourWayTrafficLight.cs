using System.Collections;
using UnityEngine;

public class FourWayTrafficLight : MonoBehaviour
{
    [Header("NS Lights")]
    public Light[] nsGreen;
    public Light[] nsYellow;
    public Light[] nsRed;

    [Header("EW Lights")]
    public Light[] ewGreen;
    public Light[] ewYellow;
    public Light[] ewRed;

    [Header("Timing")]
    public float greenTime = 5f;
    public float yellowTime = 2f;
    public float allRedTime = 1f;

    void Start()
    {
        StartCoroutine(Cycle());
    }

    IEnumerator Cycle()
    {
        while (true)
        {
            // เฟส 1: NS เขียว, EW แดง
            SetNS(true, false, false);
            SetEW(false, false, true);
            yield return new WaitForSeconds(greenTime);

            // เหลือง NS
            SetNS(false, true, false);
            yield return new WaitForSeconds(yellowTime);

            // แดงหมดทุกทิศ
            SetNS(false, false, true);
            SetEW(false, false, true);
            yield return new WaitForSeconds(allRedTime);

            // เฟส 2: EW เขียว, NS แดง
            SetNS(false, false, true);
            SetEW(true, false, false);
            yield return new WaitForSeconds(greenTime);

            // เหลือง EW
            SetEW(false, true, false);
            yield return new WaitForSeconds(yellowTime);

            // แดงหมดทุกทิศ
            SetNS(false, false, true);
            SetEW(false, false, true);
            yield return new WaitForSeconds(allRedTime);
        }
    }

    void SetNS(bool green, bool yellow, bool red)
    {
        foreach (var l in nsGreen) if (l) l.enabled = green;
        foreach (var l in nsYellow) if (l) l.enabled = yellow;
        foreach (var l in nsRed) if (l) l.enabled = red;
    }

    void SetEW(bool green, bool yellow, bool red)
    {
        foreach (var l in ewGreen) if (l) l.enabled = green;
        foreach (var l in ewYellow) if (l) l.enabled = yellow;
        foreach (var l in ewRed) if (l) l.enabled = red;
    }
}

