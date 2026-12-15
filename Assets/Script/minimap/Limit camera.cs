using UnityEngine;

public class Limitcamera : MonoBehaviour
{
    public GameObject Player;

    [Header("Minimap follow")]
    [SerializeField] private float followHeight = 680f;
    [SerializeField, Min(0f)] private float followSharpness = 10f;

    private void LateUpdate()
    {
        if (Player == null) return;

        Vector3 target = new Vector3(Player.transform.position.x, followHeight, Player.transform.position.z);
        float blend = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, target, blend);
    }
}