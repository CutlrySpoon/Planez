using UnityEngine;

public class PlanePrefab : MonoBehaviour
{
    [SerializeField] WeaponPosition[] weaponPositions;


    public WeaponPosition[] GetWeaponPos() { return weaponPositions; }
}
