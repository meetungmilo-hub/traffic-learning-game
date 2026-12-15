using UnityEngine;

public enum DrivePickupType
{
    SpeedBoost
}

public class DrivePickup : MonoBehaviour
{
    public DrivePickupType type;
    public float boostDuration = 8f;
    public float boostMultiplier = 1.5f;

    private Vector3 startPosition;
    private HitPopupUI popup;

    private void Start()
    {
        startPosition = transform.position;
        popup = FindFirstObjectByType<HitPopupUI>(FindObjectsInactive.Include);
    }

    private void Update()
    {
        transform.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World);
        transform.position = startPosition + Vector3.up * (0.15f + Mathf.Sin(Time.time * 2.5f) * 0.15f);
    }

    private void OnTriggerEnter(Collider other)
    {
        Carcontroller1 car = other.GetComponentInParent<Carcontroller1>();
        if (car == null) return;

        car.ApplySpeedBoost(boostDuration, boostMultiplier);
        if (popup != null) popup.Show("TURBO BOOST!");
        Destroy(gameObject);
    }
}
