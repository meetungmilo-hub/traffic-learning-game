using UnityEngine;

public class TimeItem : MonoBehaviour
{
    public float bonusTime = 20f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<Carcontroller1>() == null && !other.CompareTag("Car")) return;

        if (TimeManager.Instance != null)
            TimeManager.Instance.AddTime(bonusTime);

        HitPopupUI popup = FindFirstObjectByType<HitPopupUI>(FindObjectsInactive.Include);
        if (popup != null)
            popup.Show($"CLOCK +{bonusTime:0} SECONDS");

        Destroy(gameObject);
    }
}

