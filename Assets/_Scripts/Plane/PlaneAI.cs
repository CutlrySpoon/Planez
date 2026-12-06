using UnityEngine;

// Plane AI controller

// By OS


// TO DO: (States)
public enum EnemyState
{
    Patrolling,
    Chasing,
    Fleeing
}

public enum EnemyType
{
    Neutral,
    Friendly,
    Hostile
}

public class PlaneAI : MonoBehaviour
{
    [Header("STATE Patrolling")]
    [SerializeField] float patrolRadius; // How far from spawn point to patrol
    [SerializeField] float arriveDistance; // How close to patrol point before picking a new one
    [SerializeField, Range (0.15f, 1f)] float patrolThrottle; // Speed to fly at while patrolling
    [Space(10)]

    [Header("Settings")]
    [SerializeField] float maxTurnAngle; // Max angle to turn at full steer input


    PlaneController _plane;

    Vector3 _spawn;
    Vector3 _patrolPoint;


    private void Awake()
    {
        _plane = GetComponent<PlaneController>();
    }

    // Set spawn location
    private void Start()
    {
        _spawn = transform.position;
    }


    private void Update()
    {
        // Pick a patrol point if none is set
        if (FlatDistance(_patrolPoint) < arriveDistance)
            PickPatrolPoint();

        // Steer towards patrol point
        _plane.Steer = SteerTowards(_patrolPoint);
        _plane.Throttle = patrolThrottle;
    }

    // Get flat distance to point
    float FlatDistance(Vector3 point)
    {
        Vector3 flatPoint = point - transform.position;
        flatPoint.y = 0f;
        return flatPoint.magnitude;
    }

    // Pick a random point within patrol radius
    void PickPatrolPoint()
    {
        Vector2 offset = Random.insideUnitCircle * patrolRadius;
        _patrolPoint = _spawn + new Vector3(offset.x, 0f, offset.y);
    }

    // Return steer input to turn towards point
    float SteerTowards(Vector3 target)
    {
        Vector3 point = target - transform.position;
        point.y = 0f;

        if (point.magnitude < 0.1f) return 0f;

        float angle = Vector3.SignedAngle(transform.forward, point, Vector3.up);
        return Mathf.Clamp(angle / maxTurnAngle, -1f, 1f);
    }
}
