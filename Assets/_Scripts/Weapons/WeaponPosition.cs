using UnityEngine;

// Modular weapon positions for the origin of shooting weapons

// By OS

// Name for placement of weapon on plane, used for loadout and mount selection
public enum WeaponPlacement
{
    Wing_Left,
    Wing_Right,
    Mid_Bottom,
    Mid_Top
}

// Weapon position for shooting weapons, which is a transform on the plane
public class WeaponPosition : MonoBehaviour
{
    [SerializeField] WeaponPlacement placement;
    public WeaponPlacement GetPlacement() { return placement; }

    public Vector3 position => transform.position;
}
