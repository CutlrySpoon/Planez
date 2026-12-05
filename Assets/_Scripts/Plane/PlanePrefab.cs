using UnityEngine;

// Logic on plane prefab for weapon positions

// By OS

public class PlanePrefab : MonoBehaviour
{
    [SerializeField] WeaponPosition[] weaponPositions;
    public WeaponPosition[] GetWeaponPos() { return weaponPositions; }
}
