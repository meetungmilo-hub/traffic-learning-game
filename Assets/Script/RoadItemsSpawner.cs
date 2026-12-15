using Controller;
using UnityEngine;

public class RoadItemsSpawner : MonoBehaviour
{
    [SerializeField] private Transform pathRoot;
    [SerializeField] private GameObject[] pedestrianPrefabs;
    [SerializeField] private int[] pedestrianWaypointIndices = { 4, 9, 14, 19, 24, 29, 34, 39, 44 };
    [SerializeField] private float sidewalkOffset = 9f;

    private void Start()
    {
        if (pathRoot == null) pathRoot = GameObject.Find("Path_MainRoad")?.transform;
        if (pathRoot == null || pathRoot.childCount < 20)
        {
            Debug.LogWarning("RoadItemsSpawner: Path_MainRoad is missing or too short.");
            return;
        }

        SpawnPickup(8, "Turbo Orb A");
        SpawnPickup(32, "Turbo Orb B");
        SpawnRoadsidePedestrians();
    }

    private void SpawnPickup(int waypointIndex, string label)
    {
        if (waypointIndex >= pathRoot.childCount) return;
        Transform point = pathRoot.GetChild(waypointIndex);
        GameObject item = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        item.name = label;
        item.transform.position = point.position + Vector3.up * 1f;
        item.transform.localScale = Vector3.one * 0.9f;

        SphereCollider trigger = item.GetComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 0.8f;
        SetGlow(item.GetComponent<Renderer>(), new Color(1f, 0.65f, 0.05f));
        item.AddComponent<DrivePickup>();
    }

    private void SpawnRoadsidePedestrians()
    {
        if (pedestrianPrefabs == null || pedestrianPrefabs.Length == 0) return;

        GameObject crowd = new GameObject("Roadside Pedestrians");
        foreach (Transform child in crowd.transform) Destroy(child.gameObject);

        for (int i = 0; i < pedestrianWaypointIndices.Length; i++)
        {
            int index = pedestrianWaypointIndices[i];
            if (index < 0 || index + 1 >= pathRoot.childCount) continue;

            GameObject prefab = pedestrianPrefabs[i % pedestrianPrefabs.Length];
            if (prefab == null) continue;

            Transform point = pathRoot.GetChild(index);
            Vector3 direction = pathRoot.GetChild(index + 1).position - point.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f) continue;
            direction.Normalize();

            float side = i % 2 == 0 ? 1f : -1f;
            Vector3 lateral = Vector3.Cross(Vector3.up, direction).normalized * (side * sidewalkOffset);
            Vector3 center = point.position + lateral;
            Vector3 start = center - direction * 6f;
            Vector3 end = center + direction * 6f;

            GameObject pedestrian = Instantiate(prefab, start, Quaternion.LookRotation(direction));
            pedestrian.name = $"Roadside Pedestrian {i + 1}";
            pedestrian.transform.SetParent(crowd.transform, true);

            MovePlayerInput playerInput = pedestrian.GetComponent<MovePlayerInput>();
            if (playerInput != null) playerInput.enabled = false;

            GameObject firstPoint = new GameObject($"Walker {i + 1} A");
            firstPoint.transform.SetParent(crowd.transform, true);
            firstPoint.transform.position = start;
            GameObject secondPoint = new GameObject($"Walker {i + 1} B");
            secondPoint.transform.SetParent(crowd.transform, true);
            secondPoint.transform.position = end;

            PedestrianWalkerWaypoints walker = pedestrian.AddComponent<PedestrianWalkerWaypoints>();
            walker.waypoints = new[] { firstPoint.transform, secondPoint.transform };
            walker.speed = 1.1f + (i % 3) * 0.15f;
            walker.arriveDist = 0.35f;
            walker.loop = true;

            GameObject hitbox = new GameObject("Pedestrian Hitbox", typeof(CapsuleCollider));
            hitbox.transform.SetParent(pedestrian.transform, false);
            CapsuleCollider capsule = hitbox.GetComponent<CapsuleCollider>();
            capsule.isTrigger = true;
            capsule.center = new Vector3(0f, 0.9f, 0f);
            capsule.height = 1.8f;
            capsule.radius = 0.42f;
            hitbox.AddComponent<PedestrianHitPenalty>();
        }
    }

    private void SetGlow(Renderer renderer, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return;

        Material material = new Material(shader);
        material.color = color;
        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 1.4f);
        }
        renderer.material = material;
    }
}


