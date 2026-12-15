using System.Collections;
using TMPro;
using UnityEngine;

public class HitPopupUI : MonoBehaviour
{
    public TextMeshProUGUI text;      // ลาก HitPopupText (TMP) มาใส่ช่องนี้
    public float showTime = 2f;
    public float floatUp = 60f;

    RectTransform rt;
    Vector2 startPos;
    Coroutine routine;

    private void Awake()
    {
        if (text == null) text = GetComponent<TextMeshProUGUI>(); // เผื่อเผลอใส่ script ไว้ที่ตัว Text
        rt = text.GetComponent<RectTransform>();
        startPos = rt.anchoredPosition;

        // ✅ ซ่อนเฉพาะข้อความ ไม่ปิด GameObject
        text.gameObject.SetActive(false);
    }

    public void Show(string message)
    {
        text.gameObject.SetActive(true);
        text.text = message;

        rt.anchoredPosition = startPos;

        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(ShowRoutine());
    }

    IEnumerator ShowRoutine()
    {
        float t = 0f;

        while (t < showTime)
        {
            t += Time.deltaTime;
            rt.anchoredPosition += Vector2.up * (floatUp * Time.deltaTime);
            yield return null;
        }

        text.gameObject.SetActive(false);
    }
}
