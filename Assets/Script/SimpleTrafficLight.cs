using System.Collections;
using UnityEngine;

public class SimpleTrafficLight : MonoBehaviour
{
    public GameObject[] greenLights;
    public GameObject[] yellowLights;
    public GameObject[] redLights;

    public float greenTime = 5f;
    public float yellowTime = 2f;
    public float redTime = 5f;

    void Start()
    {
        StartCoroutine(LightCycle());
    }

    IEnumerator LightCycle()
    {
        while (true)
        {
            // เขียว
            SetLights(true, false, false);
            yield return new WaitForSeconds(greenTime);

            // เหลือง
            SetLights(false, true, false);
            yield return new WaitForSeconds(yellowTime);

            // แดง
            SetLights(false, false, true);
            yield return new WaitForSeconds(redTime);
        }
    }

    void SetLights(bool greenOn, bool yellowOn, bool redOn)
    {
        foreach (var g in greenLights) if (g) g.SetActive(greenOn);
        foreach (var y in yellowLights) if (y) y.SetActive(yellowOn);
        foreach (var r in redLights) if (r) r.SetActive(redOn);
    }
}
