using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

[RequireComponent(typeof(LineRenderer))]
public class PathVisualizer : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform waypoint;

    [Header("NavMesh")]
    public float searchRadius = 2f;

    [Header("Line Settings")]
    public float lineHeight = 0.25f;

    [Header("Update Settings")]
    [Tooltip("How often path recalculates (seconds)")]
    public float updateInterval = 0.02f;

    [Header("Reach Settings")]
    public float reachDistance = 0.6f;
    public UnityEvent OnReachedDestination;

    private LineRenderer line;
    private NavMeshPath path;
    private float updateTimer;
    private bool hasReached;

    void Start()
    {
        line = GetComponent<LineRenderer>();
        path = new NavMeshPath();
    }

    void Update()
    {
        // 🔍 Find Player by tag until found
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
                player = p.transform;
            return;
        }

        if (!waypoint || hasReached) return;

        updateTimer += Time.deltaTime;
        if (updateTimer < updateInterval) return;
        updateTimer = 0f;

        Vector3 closestNavPoint;
        if (!TryGetClosestNavMeshPoint(waypoint.position, out closestNavPoint))
        {
            line.positionCount = 0;
            return;
        }

        // ✅ Check reach condition
        float distance = Vector3.Distance(player.position, closestNavPoint);
        if (distance <= reachDistance)
        {
            hasReached = true;
            line.positionCount = 0;
            OnReachedDestination?.Invoke();
            return;
        }

        NavMesh.CalculatePath(
            player.position,
            closestNavPoint,
            NavMesh.AllAreas,
            path
        );

        DrawPath();
    }

    bool TryGetClosestNavMeshPoint(Vector3 target, out Vector3 navPoint)
    {
        NavMeshHit hit;
        if (NavMesh.SamplePosition(target, out hit, searchRadius, NavMesh.AllAreas))
        {
            navPoint = hit.position;
            return true;
        }

        navPoint = Vector3.zero;
        return false;
    }

    void DrawPath()
    {
        if (path.corners == null || path.corners.Length < 2)
        {
            line.positionCount = 0;
            return;
        }

        line.positionCount = path.corners.Length;

        for (int i = 0; i < path.corners.Length; i++)
        {
            Vector3 pos = path.corners[i];
            pos.y += lineHeight;
            line.SetPosition(i, pos);
        }
    }

    // 🔁 Call this when assigning a NEW waypoint
    public void ResetReachState()
    {
        hasReached = false;
    }
}
