using UnityEngine;
using UnityEngine.InputSystem;

// Player input script for plane controls

// By OS

public class PlayerPlaneInput : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] InputActionReference steerAction;
    [SerializeField] InputActionReference throttleAction;
    [SerializeField] InputActionReference shootAction;
    [SerializeField] InputActionReference switchAction;
    [SerializeField] InputActionReference resupplyAction;
    [SerializeField] InputActionReference fixAction;


    PlaneController _plane;
    WeaponController _weapon;

    private void Awake()
    {
        _plane = GetComponent<PlaneController>();
        _weapon = GetComponent<WeaponController>();
    }

    private void OnEnable()
    {
        steerAction.action.Enable();
        throttleAction.action.Enable();
        shootAction.action.Enable();
        switchAction.action.Enable();
    }

    private void OnDisable()
    {
        steerAction.action.Disable();
        throttleAction.action.Disable();
        shootAction.action.Disable();
        switchAction.action.Disable();
    }

    // Set input values to plane controller
    private void Update()
    {
        if (_plane == null) return;

        _plane.Steer = steerAction.action.ReadValue<float>();
        _plane.Throttle += throttleAction.action.ReadValue<float>() * Time.deltaTime;

        if (shootAction.action.IsPressed())
            _plane.Fire(shootAction.action.WasPressedThisFrame());

        if (switchAction.action.WasPressedThisFrame())
            _weapon.SelectNext();

        if (resupplyAction.action.WasPressedThisFrame())
            _plane.Resupply();

        if (fixAction.action.WasPressedThisFrame())
            _plane.Fix();
    }
}
