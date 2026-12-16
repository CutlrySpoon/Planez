using System.Collections.Generic;
using UnityEngine;

// Shooting logic for a weapon instance, which is a combination of a WeaponObject and its mounts

// By OS

public class WeaponInstance
{
    public WeaponObject Data { get; }
    public int Ammo { get; private set; }

    readonly List<WeaponPosition> _mounts = new List<WeaponPosition>();
    float _nextFireTime;

    // Set data
    public WeaponInstance(WeaponObject data)
    {
        Data = data;
        Ammo = data.maxAmmo;
    }

    // Add a mount to the weapon instance
    public void AddMount(WeaponPosition mount) => _mounts.Add(mount);

    // Try shoot based on fire rate and ammo
    public bool TryFire(Quaternion aim)
    {
        if (Ammo <= 0 || Time.time < _nextFireTime) return false;

        _nextFireTime = Time.time + 1f / Mathf.Max(Data.fireRate, 0.01f);

        // Shoot from all mounts
        foreach (WeaponPosition mount in _mounts)
            Data.Fire(mount.Transform.position, aim);

        if (Data.shootSound != null && _mounts.Count > 0)
            AudioManager.am.Play(Data.shootSound, _mounts[0].Transform, Data.shootVolume);

        Ammo--;
        return true;
    }

    public float GetResupplyCost()
    {
        int ammoAmount = Data.maxAmmo - Ammo;
        float costPer = Data.costPerRound * Mathf.Max(1, _mounts.Count);

        return ammoAmount * costPer;
    }

    // Set ammo back to max
    public void SetAmmo()
    {
        Ammo = Data.maxAmmo;
    }
}