using UnityEngine;
using static GameManager;
using static ObjectFaction;

// Plane AI controller for a simple yet overcomplicated state machine

// By OS


public enum EnemyState
{
    Patrolling,
    Chasing,
    Fleeing
}

public enum EnemyType
{
    Neutral,
    Hostile
}

public class PlaneAI : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] int planeWeighting; // How much this plane counts towards the max plane count
    [SerializeField] float maxTurnAngle; // Max angle to turn at full steer input
    [SerializeField] float reactionTime; // How long to wait before reacting to player plane in sights
    [SerializeField] float reactionSize; // How large the sights are for the player plane to be considered in sights
    [SerializeField] float shootingRange; // How large the sights are for the player plane to be considered in sights
    [Space(10)]

    [Header("STATE Patrolling")]
    [SerializeField] float patrolRadius; // How far from spawn point to patrol
    [SerializeField] float arriveDistance; // How close to patrol point before picking a new one
    [SerializeField, Range (0.15f, 1f)] float patrolThrottle; // Speed to fly at while patrolling
    [Space(5)]

    [Header("STATE Chasing")]
    [SerializeField] float detectRange; // How far away to detect player planes
    [SerializeField] float provokedRange; // How far away to detect player planes after being provoked
    [SerializeField] float followDistance; // How close to get to player plane
    [SerializeField] float avoidDistance; // How close to get to player plane before avoiding
    [SerializeField] float avoidWidth; // How far to move away from player plane when avoiding
    [SerializeField] float distanceGain; // How much to increase throttle based on distance
    [SerializeField] float throttleResponse; // How fast the throttle reacts
    [SerializeField] float maxLeadTime; // How far ahead to lead shots when aiming
    [Space(5)]

    [Header("STATE Fleeing")]
    [SerializeField] float fleeRange; // How close the player needs to be to start fleeing
    [SerializeField] float weaveForce; // How much to weave
    [SerializeField] float weaveFrequency; // How oftent to weave

    PlaneController _plane;
    PlaneHealth _health;
    MapUI _mapUI;
    EnemyState _state;
    EnemyType _type;
    Faction _faction;


    Vector3 _spawn;
    Vector3 _patrolPoint;

    bool _provoked;

    float _loseRange => _provoked ? provokedRange : detectRange * 1.5f;
    float _elapsedReactionTime;


    PlaneController _targetPlane;


    public int GetWeighting() => planeWeighting;


    // Set references
    private void Awake()
    {
        _plane = GetComponent<PlaneController>();
        _health = GetComponent<PlaneHealth>();
        _mapUI = GetComponentInChildren<MapUI>();
    }

    // Set spawn location
    private void Start()
    {
        _spawn = transform.position;
        PickPatrolPoint();
    }

    // Subscribe to health events
    private void OnEnable()
    {
        if (_health != null)
            _health.OnDamaged += OnDamaged;
    }

    private void OnDisable()
    {
        if (_health != null)
            _health.OnDamaged -= OnDamaged;
    }

    void OnDamaged(float damage) => Provoke();

    // Update based on state
    private void Update()
    {
        switch (_state)
        {
            case EnemyState.Patrolling:

                UpdatePatrolling();
            break;

            case EnemyState.Chasing:

                UpdateChasing();
            break;

            case EnemyState.Fleeing:

                UpdateFleeing();
            break;
        }
    }

    // Update plane UI and behaviour on state
    public void SetFaction(Faction faction)
    {
        _faction = faction;

        if (_faction == Faction.Friendly)
        {
            _type = EnemyType.Neutral;
            _mapUI.SetColour(gm.friendlyColour);
        }
        else if (_faction == Faction.Enemy)
        {
            _type = EnemyType.Hostile;
            _mapUI.SetColour(gm.enemyColour);
        }
    }

    // Make the plane hunt the player
    public void Provoke()
    {
        _provoked = true;

        if (_state != EnemyState.Fleeing) 
            ChangeState(EnemyState.Chasing);

        SetFaction(Faction.Enemy);
    }

    // Adjust throttle based on distance to target plane
    void UpdateChaseThrottle(float distance)
    {
        float targetThrottle = _targetPlane.Speed + (distance - followDistance) * distanceGain;
        float speedError = targetThrottle - _plane.Speed;

        // Adjust throttle based on speed error and response rate
        _plane.Throttle += Mathf.Clamp(speedError * throttleResponse, -1f, 1f) * Time.deltaTime;
    }

    // Update patrolling state
    void UpdatePatrolling()
    {
        // Check for player plane in range
        if (_type == EnemyType.Hostile && TryGetTarget() && FlatDistance(_targetPlane.transform.position) < detectRange)
        {
            ChangeState(EnemyState.Chasing);
            return;
        }

        // Pick a patrol point if none is set
        if (FlatDistance(_patrolPoint) < arriveDistance)
            PickPatrolPoint();

        // Steer towards patrol point
        _plane.Steer = SteerTowards(_patrolPoint);
        _plane.Throttle = patrolThrottle;
    }

    // Update chasing state
    void UpdateChasing()
    {
        if (!TryGetTarget()) 
        { 
            ChangeState(EnemyState.Patrolling); return; 
        }

        Transform target = _targetPlane.transform;
        float distance = FlatDistance(target.position);

        // Lose target if too far away
        if (distance > _loseRange)
        {
            ChangeState(EnemyState.Patrolling);
            return;
        }

        // Flee from target if in danger (target behind plane)
        if (distance < fleeRange && PosDifference(target) > 0.7f)
        {
            ChangeState(EnemyState.Fleeing);
            return;
        }

        Vector3 aim = GetChasePoint(target, distance);
        _plane.Steer = SteerTowards(aim);

        // Adjust throttle based on distance to target
        UpdateChaseThrottle(distance);
        // Shoot if in sights
        UpdateShooting();
    }

    // Fleeing state where plane tries to evade the target that is now behind
    void UpdateFleeing()
    {
        if (!TryGetTarget()) { ChangeState(EnemyState.Patrolling); return; }

        Transform target = _targetPlane.transform;

        // Aim at a point behind the player and weave while going there
        Vector3 aim = target.position - target.forward * followDistance;
        aim += target.right * Mathf.Sin(Time.time * weaveFrequency) * weaveForce;

        _plane.Steer = SteerTowards(aim);
        _plane.Throttle = 0.8f;

        if (PosDifference(target) < 0f)
            ChangeState(EnemyState.Chasing);
    }

    // Update shooting logic
    void UpdateShooting()
    {
        // Check if player plane is in sights
        bool inSights = Physics.SphereCast(transform.position, reactionSize, transform.forward, out RaycastHit hit, shootingRange, LayerMask.GetMask("Player"));

        // If in sights, increment reaction time and fire if enough time has passed
        if (inSights)
        {
            _elapsedReactionTime += Time.deltaTime;
            if (_elapsedReactionTime >= reactionTime)
            {
                _plane.Fire(true);
            }
        }

        else
        {
            _elapsedReactionTime = 0f;
        }
    }

    // Change state and pick new patrol point if patrolling
    public void ChangeState(EnemyState state)
    {
        if (_state == state) return;
        _state = state;

        if (state == EnemyState.Patrolling)
            PickPatrolPoint();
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

    // Check if a target plane is set, if not try to find one
    bool TryGetTarget()
    {
        if (_targetPlane != null) return true;
        if (gm.Player == null) return false;

        _targetPlane = gm.Player.GetComponent<PlaneController>();
        return _targetPlane != null;
    }

    // Return a point to chase based on target plane position and velocity, and avoid if too close
    Vector3 GetChasePoint(Transform target, float distance)
    {
        // Lead the target based on its velocity and distance
        float leadTime = Mathf.Min(distance / Mathf.Max(_plane.Speed, 1f), maxLeadTime);
        Vector3 aim = target.position + _targetPlane.Velocity * leadTime;

        // Avoid the target if too close
        if (distance < avoidDistance)
        {
            Vector3 difference = target.position - transform.position;
            difference.y = 0f;
            Vector3 right = Vector3.Cross(Vector3.up, difference.normalized);

            // Get which side of the target to avoid and how much to move away based on distance
            // Measure the angle between the plane forward and the target
            // If target is to the right, returns a positive value, if to the left, returns a negative value
            // Flip the sign to move away from the target
            float side = -Mathf.Sign(Vector3.SignedAngle(transform.forward, difference, Vector3.up));
            float dist = 1f - distance / avoidDistance;

            // Move away from the target based on its position and distance
            aim += right * (side * avoidWidth * dist);
        }

        return aim;
    }

    // Returns the position of the plane in reference to the target
    // 1: directly in front of the target
    // 0: level with its wings
    // -1: directly behind
    float PosDifference(Transform target)
    {
        Vector3 toMe = transform.position - target.position;
        toMe.y = 0f;
        return Vector3.Dot(target.forward, toMe.normalized);
    }
}
