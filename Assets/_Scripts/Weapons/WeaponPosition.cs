using UnityEngine;

// Modular weapon positions for the origin of shooting weapons

// By OS

// Name for placement of weapon on plane, used for loadout and mount selection
// I didnt want to find a better way to do this
// 12 enums it is. (I dont even use all of them)
public enum WeaponPlacement
{
    Wing_Left1,
    Wing_Left2,
    Wing_Left3,
    Wing_Left4,
    Wing_Right1,
    Wing_Right2,
    Wing_Right3,
    Wing_Right4,
    Mid_Bottom1,
    Mid_Bottom2,
    Mid_Top1,
    Mid_Top2
}

// Weapon position for shooting weapons, which is a transform on the plane
public class WeaponPosition : MonoBehaviour
{
    [SerializeField] WeaponPlacement placement;
    public WeaponPlacement GetPlacement() { return placement; }

    public Transform Transform => transform;
}
