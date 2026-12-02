using UnityEngine;

public enum WeaponPlacement
{
    Wing_Left,
    Wing_Right,
    Mid_Bottom,
    Mid_Top
}

public class WeaponPosition : MonoBehaviour
{
    [SerializeField] WeaponPlacement placement;

    public Vector3 position => transform.position;


    public WeaponPlacement GetPlacement() { return placement; }
}
