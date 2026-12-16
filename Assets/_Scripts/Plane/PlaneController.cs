using UnityEngine;
using static GameManager;
using static MapManager;

// Plane flying physics controller

// By OS


public class PlaneController : MonoBehaviour
{
    [Header("Plane")]
    [SerializeField] PlaneObject plane;
    [SerializeField] Transform meshParent;
    [Space(5)]

    [Header("Weapons")]
    [SerializeField] WeaponController weapons;
    [SerializeField] LoadoutEntry[] loadout;


    // Input
    const float MinThrottle = 0.15f;
    float _throttle = MinThrottle;
    float _steer;


    public float Speed => _rb.linearVelocity.magnitude;
    public Vector3 Velocity => _rb.linearVelocity;

    GameObject _currentMesh;
    GameObject _mesh;
    Rigidbody _rb;
    AnimationCurve _steeringCurve;
    AnimationCurve _rollCurve;
    Vector3 _localVelocity;
    float _maxThrust;
    float _turnSpeed; 
    float _turnGrip;
    float _turnSensitivity;
    float _maxRollAngle;
    float _rollSensitivity;
    float _localYaw;
    float _steeringPower;
    float _currentRoll;
    float _rollVelocity;


    public PlaneObject GetPlaneObject() { return plane; }

    PlaneHealth _health;


    // Register player with gm
    private void OnEnable()
    {
        if (gm.Player == null)
            gm.RegisterPlayer(this);
    }

    private void OnDisable()
    {
        if (this == gm.Player)
            gm.UnregisterPlayer(this);
    }

    // Assign references from local components
    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _health = GetComponent<PlaneHealth>();

        // ##### TEMP #####
        // This is no longer temp
        // It assigns weapons from inspector to loadout (used only on ai planes)
        if (_currentMesh == null && plane != null)
        {
            SetPlane(plane);

            if (loadout != null && loadout.Length > 0)
                SetLoadout(loadout);
        }
    }

    // Update visual roll
    private void LateUpdate()
    {
        if (plane == null) return;

        UpdateRoll();
    }

    private void FixedUpdate()
    {
        if (plane == null) return;

        float time = Time.fixedDeltaTime;

        UpdateLocalState();
        UpdateThrust();
        UpdateSteer(time);
        UpdateGrip();
    }

    // Set local data based on plane object 
    public void SetPlane(PlaneObject planeObject)
    {
        if (_currentMesh != null)
            Destroy(_currentMesh);

        plane = planeObject;

        _maxThrust = plane.maxThrust;
        _turnSpeed = plane.turnSpeed;
        _turnGrip = plane.turnGrip;
        _turnSensitivity = plane.turnSensitivity;
        _steeringCurve = plane.steeringCurve;

        _mesh = plane.plane.gameObject;
        _rollCurve = plane.rollCurve;
        _maxRollAngle = plane.maxRollAngle;
        _rollSensitivity = plane.rollSensitivity;

        _currentMesh = Instantiate(_mesh, transform.position, transform.rotation, meshParent);
    }

    // Public function to set loadout from outside this script
    public void SetLoadout(LoadoutEntry[] loadout)
    {
        weapons.Setup(loadout, _currentMesh.GetComponent<PlanePrefab>().GetWeaponPos());
    }

    // Converts world space velocity to local
    void UpdateLocalState()
    {
        Quaternion invRotation = Quaternion.Inverse(_rb.rotation);

        // Forward velocity relative to where the plane is pointing
        _localVelocity = invRotation * _rb.linearVelocity;

        // Sideways velocity drift
        _localYaw = _rb.angularVelocity.y * Mathf.Rad2Deg;
    }

    // Pushes plane forward based on throttle input
    void UpdateThrust()
    {
        _rb.AddRelativeForce(Vector3.forward * (Throttle * _maxThrust));
    }

    // Pushes plane angular velocity to induce turning 
    void UpdateSteer(float time)
    {
        // Get speed and value from steering curve
        float speed = Mathf.Max(0, _localVelocity.z);
        float steeringPower = _steeringCurve.Evaluate(speed);
        _steeringPower = steeringPower;

        // Set the target rotation based on input and settings with a min value
        float targetYaw = _steer * _turnSpeed * steeringPower;
        float authority = Mathf.Max(steeringPower, 0.2f);
        float newYaw = Mathf.MoveTowards(_localYaw, targetYaw, _turnSensitivity * authority * time);


        _rb.angularVelocity = Vector3.up * (newYaw * Mathf.Deg2Rad);
    }

    // Pushes plane in opposite direction of angular velocity
    // This ensures the plane travels forward instead of drifting
    void UpdateGrip()
    {
        _rb.AddRelativeForce(Vector3.right * (-_localVelocity.x * _turnGrip), ForceMode.Acceleration);
    }

    // Visually moves plane mesh to simulate roll
    void UpdateRoll()
    {
        if (meshParent == null) return;

        // Get speed and value from rolling curve
        float speed = Mathf.Max(0f, _localVelocity.z);
        float rollPower = _rollCurve.Evaluate(speed);

        // Set max roll speed, angle and roll target
        float availableYaw = _turnSpeed * Mathf.Max(_steeringPower, 0.01f);
        float turnAmount = Mathf.Clamp(_localYaw / availableYaw, -1f, 1f);
        float targetRoll = -turnAmount * _maxRollAngle * rollPower;

        _currentRoll = Mathf.SmoothDampAngle(_currentRoll, targetRoll, ref _rollVelocity, _rollSensitivity);
        meshParent.localRotation = Quaternion.Euler(0f, 0f, _currentRoll);
    }


    // Input to be set by outside scripts allowing universal plane controller
    // For both player input and plane ai state machine
    public float Throttle
    {
        get => _throttle;
        set => _throttle = Mathf.Clamp(value, MinThrottle, 1f);
    }

    public float Steer
    {
        get => _steer;
        set => _steer = Mathf.Clamp(value, -1f, 1f);
    }

    public void Fire(bool pressedThisFrame)
    {
        if (weapons != null)
            weapons.Fire(pressedThisFrame);
    }

    // Reset ammo and health on player input at player base
    public void Resupply()
    {
        if (mm.CurrentTile.Faction != ObjectFaction.Faction.Player) return;

        if (gm.PlayerCredits < weapons.GetResuplyCost()) return;

        // Max out currently selected ammo
        // And take the players money based on ammo price and count
        gm.TakeCredits(weapons.GetResuplyCost());
        weapons.Resupply();
    }

    public void Fix()
    {
        if (mm.CurrentTile.Faction != ObjectFaction.Faction.Player) return;

        float healthAmount = plane.maxHealth - _health.Health;
        float cost = (plane.planeCost / plane.maxHealth) * healthAmount;

        if (gm.PlayerCredits < cost) return;

        // Max out plane health
        // And take the players money based on plane price and health lost
        gm.TakeCredits(cost);
        _health.SetHealth();
    }
}
