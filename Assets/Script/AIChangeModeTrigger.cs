using UnityEngine;

public class AIChangeModeTrigger : MonoBehaviour
{
    public Direction newDirection = Direction.NS;
    public LaneType newLaneType = LaneType.Straight;
    public string carTag = "CarAI";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(carTag)) return;

        var ai = other.GetComponent<CarAIController>();
        if (ai == null) return;

        ai.direction = newDirection;
        ai.laneType = newLaneType;
    }
}

