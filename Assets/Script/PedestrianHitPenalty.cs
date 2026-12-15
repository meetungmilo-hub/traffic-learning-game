using UnityEngine;

public class PedestrianHitPenalty : MonoBehaviour
{
    public int penalty = 200;
    public string carTag = "Car";

    public HitPopupUI popup;
    public float cooldown = 1f;
    float lastHitTime = -999f;

    private void Start()
    {
        if (popup == null)
            popup = FindFirstObjectByType<HitPopupUI>(FindObjectsInactive.Include);
    }

    private bool IsCar(Collider other)
    {
        if (other.CompareTag(carTag)) return true;
        if (other.GetComponentInParent<Carcontroller1>() != null) return true;

        Transform root = other.attachedRigidbody ? other.attachedRigidbody.transform : other.transform.root;
        return root.CompareTag(carTag);
    }
    private void OnTriggerEnter(Collider other)
    {
        TryHit(other);
    }

    void TryHit(Collider other)
    {
        if (Time.time - lastHitTime < cooldown) return;
        if (!IsCar(other)) return;

        lastHitTime = Time.time;

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.AddPedestrianHitViolation(penalty);

        if (popup != null)
            popup.Show($"PEDESTRIAN HIT!\n-{penalty} POINTS");
    }

}

