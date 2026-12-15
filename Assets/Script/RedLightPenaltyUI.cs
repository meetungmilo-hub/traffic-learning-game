using System.Collections;
using UnityEngine;
using TMPro;

public class RedLightPenaltyUI : MonoBehaviour
{
    [Header("UI เตือน")]
    [SerializeField] private TextMeshProUGUI warningText;  // ลาก Text เตือนมาใส่
    [SerializeField] private float showTime = 2f;

    private Coroutine showRoutine;

    private void Awake()
    {
        if (warningText == null)
            Debug.LogError("[UI] warningText ยังไม่ถูกเซ็ตใน Inspector");
    }

    private void Start()
    {
        if (warningText != null)
            warningText.gameObject.SetActive(false);
    }

    // เรียกแบบเดิม ใช้ข้อความเดิมใน Text
    public void ShowWarning()
    {
        ShowWarning(null);
    }

    // เรียกแบบกำหนดข้อความเอง (ใช้กับป้ายความเร็ว)
    public void ShowWarning(string overrideText)
    {
        Debug.Log("[UI] ShowWarning() ถูกเรียก");

        if (warningText == null) return;

        if (!string.IsNullOrEmpty(overrideText))
            warningText.text = overrideText;

        if (showRoutine != null)
            StopCoroutine(showRoutine);

        showRoutine = StartCoroutine(ShowCo());
    }

    private IEnumerator ShowCo()
    {
        warningText.gameObject.SetActive(true);
        yield return new WaitForSeconds(showTime);
        warningText.gameObject.SetActive(false);
    }
}
