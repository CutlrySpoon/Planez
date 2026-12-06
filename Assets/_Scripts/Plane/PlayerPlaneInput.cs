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


    PlaneController _plane;

    private void Awake()
    {
        _plane = GetComponent<PlaneController>();
    }

    private void OnEnable()
    {
        steerAction.action.Enable();
        throttleAction.action.Enable();
        shootAction.action.Enable();
    }

    private void OnDisable()
    {
        steerAction.action.Disable();
        throttleAction.action.Disable();
        shootAction.action.Disable();
    }

    // Set input values to plane controller
    private void Update()
    {
        if (_plane == null) return;

        _plane.Steer = steerAction.action.ReadValue<float>();
        _plane.Throttle += throttleAction.action.ReadValue<float>() * Time.deltaTime;

        if (shootAction.action.IsPressed())
            _plane.Fire(shootAction.action.WasPressedThisFrame());
    }
}
