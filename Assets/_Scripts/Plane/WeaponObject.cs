using UnityEngine;
using System.Collections.Generic;

// Scriptable object for unique weapons

//By OS

[CreateAssetMenu(fileName = "Weapon", menuName = "ScriptableObjects/Weapons/TestWeapon", order = 1)]
public class WeaponObject : ScriptableObject
{
    [Header("Weapon Settings")]
    [SerializeField] float damage;
    [SerializeField] float speed;
    [SerializeField] int fireRate;
    [SerializeField] int maxAmmo;
    [Space(10)]

    [Header("Visuals")]
    [SerializeField] GameObject tracer;

    List <WeaponPlacement> weaponPos = new List<WeaponPlacement>();

    public void SetWeapon(WeaponPlacement pos)
    {
        weaponPos.Add(pos);
    }

    public void Shoot()
    {
        Debug.Log("Shooting");
        Instantiate(tracer);
    }
}
