using UnityEngine;
using TMPro;

public class SpeedWarningUI : MonoBehaviour
{
    public static SpeedWarningUI Instance;

    public TextMeshProUGUI warningText;
    public float defaultShowTime = 1.2f;

    float timer = 0f;

    
    private void Awake()
    {
        Instance = this;

        if (warningText != null)
            warningText.gameObject.SetActive(false);
    }

    public void Show(string message, float duration = -1f)
    {
        if (warningText == null) return;

        if (duration <= 0)
            duration = defaultShowTime;

        warningText.text = message;
        warningText.gameObject.SetActive(true);
        timer = duration;
    }

    private void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            if (timer <= 0 && warningText != null)
            {
                warningText.gameObject.SetActive(false);
            }
        }
    }
}
