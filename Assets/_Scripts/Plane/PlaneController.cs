using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using static GameManager;

// Plane flying physics controller

// By OS


public class PlaneController : MonoBehaviour
{
    [Header("Plane")]
    [SerializeField] PlaneObject plane;
    [SerializeField] Transform meshParent;
    [SerializeField] WeaponObject[] testingWeapons;
    [SerializeField] WeaponPlacement[] testingWeaponPlacement;

    [Header("Input")]
    [SerializeField] InputActionReference steerAction;
    [SerializeField] InputActionReference throttleAction;
    [SerializeField] InputActionReference shootAction;

    // Get plane settings from object
    GameObject _mesh;
    float _maxThrust;
    float _turnSpeed; 
    float _turnGrip;
    float _turnSensitivity;
    float _maxRollAngle;
    float _rollSensitivity;
    AnimationCurve _steeringCurve;
    AnimationCurve _rollCurve;

    GameObject _currentMesh;

    // Private var
    Rigidbody rb;

    Vector3 _localVelocity;

    float _steerInput;
    float _localYaw;

    float _steeringPower;
    float _currentRoll;
    float _rollVelocity;

    // Weapon
    List <WeaponObject> _weapons = new List<WeaponObject>();
    WeaponObject _currentWeapon;
    int _weaponCount = 0;


    public float Speed => rb.linearVelocity.magnitude;
    public float Throttle { get; private set; }


    private void OnEnable()
    {
        steerAction.action.Enable();
        throttleAction.action.Enable();
        shootAction.action.Enable();
        gm.RegisterPlayer(this);
    }

    private void OnDisable()
    {
        steerAction.action.Disable();
        throttleAction.action.Disable();
        shootAction.action.Disable();
        gm.UnregisterPlayer(this);
    }

    // Assign references from local components
    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (plane != null)
            SetPlane(plane);

        // ##### TEMP #####
        foreach (WeaponObject weapon in testingWeapons)
        {
            AddWeapon(weapon);
            SetWeapon(weapon, testingWeaponPlacement);
        }

        if (_weaponCount > 0)
            _currentWeapon = _weapons[0];
    }

    private void Update()
    {
        if (plane == null) return;

        UpdateInput();

        // ##### TEMP #####
        // To check top speed
        //Debug.Log(rb.linearVelocity.magnitude.ToString("F0"));
    }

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

    void SetPlane(PlaneObject planeObject)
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

    void SetWeapon(WeaponObject weapon, WeaponPlacement[] pos)
    {
        weapon.SetWeapon(pos);
    }

    void AddWeapon(WeaponObject weapon)
    {
        Debug.Log(weapon);
        _weapons.Add(weapon);
        _weaponCount++;
    }

    void UpdateInput()
    {
        _steerInput = steerAction.action.ReadValue<float>();
        float throttleInput = throttleAction.action.ReadValue<float>();

        Throttle = Mathf.Clamp(Throttle + throttleInput * Time.deltaTime, 0.15f, 1f);

        if (shootAction.action.ReadValue<float>() > 0)
        {
            _currentWeapon?.Shoot();
        }
            
    }

    // Converts world space velocity to local
    void UpdateLocalState()
    {
        Quaternion invRotation = Quaternion.Inverse(rb.rotation);

        // Forward velocity relative to where the plane is pointing
        _localVelocity = invRotation * rb.linearVelocity;

        // Sideways velocity drift
        _localYaw = rb.angularVelocity.y * Mathf.Rad2Deg;
    }

    // Pushes plane forward based on throttle input
    void UpdateThrust()
    {
        rb.AddRelativeForce(Vector3.forward * (Throttle * _maxThrust));
    }

    // Pushes plane angular velocity to induce turning 
    void UpdateSteer(float time)
    {
        // Get speed and value from steering curve
        float speed = Mathf.Max(0, _localVelocity.z);
        float steeringPower = _steeringCurve.Evaluate(speed);
        _steeringPower = steeringPower;

        // Set the target rotation based on input and settings with a min value
        float targetYaw = _steerInput * _turnSpeed * steeringPower;
        float authority = Mathf.Max(steeringPower, 0.2f);
        float newYaw = Mathf.MoveTowards(_localYaw, targetYaw, _turnSensitivity * authority * time);


        rb.angularVelocity = Vector3.up * (newYaw * Mathf.Deg2Rad);
    }

    // Pushes plane in opposite direction of angular velocity
    // This ensures the plane travels forward instead of drifting
    void UpdateGrip()
    {
        rb.AddRelativeForce(Vector3.right * (-_localVelocity.x * _turnGrip), ForceMode.Acceleration);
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
}
