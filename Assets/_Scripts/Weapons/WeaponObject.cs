using UnityEngine;

// Base class for weapons, to be inherited by specific weapon types

//By OS

public abstract class WeaponObject : ScriptableObject
{
    [Header("Weapon Settings")]
    public string weaponName;
    public Sprite weaponUI;
    public float weaponCost;
    public float costPerRound;
    public float damage;
    public float fireRate;      // shots per second
    public int maxAmmo;
    public bool automatic;     // false = one shot per press
    [Space(5)]

    public AudioClip shootSound;
    public float shootVolume;

    public abstract void Fire(Vector3 position, Quaternion rotation);
}
