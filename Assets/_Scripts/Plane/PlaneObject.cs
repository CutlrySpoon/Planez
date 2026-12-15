using UnityEngine;

// Scriptable object for unique planes

//By OS

[CreateAssetMenu(fileName = "Plane", menuName = "ScriptableObjects/Planes", order = 1)]
public class PlaneObject : ScriptableObject
{
    [Header("Plane Settings")]
    public int maxHealth; // Max health of the plane
    public float planeCost; // Credits price of the plane
    public float maxThrust; // Speed multiplier at full throttle
    public float turnSpeed; // Max turn rate
    public float turnGrip; // Strength of cancelling slide
    public float turnSensitivity; // Weight of turning
    public AnimationCurve steeringCurve; // Steering sensitivity relative to speed
    [Space(5)]

    [Header("Visuals")]
    public PlanePrefab plane;
    public WeaponContent[] availableWeapons;
    public AnimationCurve rollCurve;
    public float maxRollAngle;
    public float rollSensitivity;
}
