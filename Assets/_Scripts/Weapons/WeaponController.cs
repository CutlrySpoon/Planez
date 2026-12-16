using System.Collections.Generic;
using UnityEngine;

// Weapon controller for managing weapons
// Weapon selection, weapon mounts and input handling

// By OS


// The weapon and its placement on the plane
[System.Serializable]
public struct LoadoutEntry
{
    public WeaponObject weapon;
    public WeaponPlacement placement;
}

public class WeaponController : MonoBehaviour
{
    readonly List<WeaponInstance> _weapons = new List<WeaponInstance>();
    int _selected;

    public IReadOnlyList<WeaponInstance> Weapons => _weapons;
    
    public int SelectedIndex => _selected;
    public float GetResuplyCost() => Current != null ? Current.GetResupplyCost() : 0;

    public event System.Action OnLoadoutChanged;
    public event System.Action<int> OnSelectionChanged;

    // First weapon in the list is the current weapon, or null if no weapons
    public WeaponInstance Current => _weapons.Count > 0 ? _weapons[_selected] : null;

    // Setup the weapon controller with a loadout and mounts
    public void Setup(LoadoutEntry[] loadout, WeaponPosition[] mounts)
    {
        // Clear previous weapons and selection
        _weapons.Clear();
        _selected = 0;

        // Create a lookup for mounts by placement
        var mountLookup = new Dictionary<WeaponPlacement, WeaponPosition>();

        foreach (WeaponPosition m in mounts)
        {
            if (mountLookup.ContainsKey(m.GetPlacement()))
                Debug.LogWarning($"Duplicate mount placement {m.GetPlacement()} on {m.name}", m);
            mountLookup[m.GetPlacement()] = m;
        }

        var byAsset = new Dictionary<WeaponObject, WeaponInstance>();

        // Create weapon instances for each loadout entry and assign mounts
        foreach (LoadoutEntry entry in loadout)
        {
            if (entry.weapon == null) continue;

            // Log a warning if no mount is found for the placement
            if (!mountLookup.TryGetValue(entry.placement, out WeaponPosition mount))
            {
                Debug.LogWarning($"No mount for {entry.placement}, skipping {entry.weapon.name}");
                continue;
            }

            // Create or retrieve the weapon instance for the weapon asset
            if (!byAsset.TryGetValue(entry.weapon, out WeaponInstance instance))
            {
                instance = new WeaponInstance(entry.weapon);
                byAsset.Add(entry.weapon, instance);
                _weapons.Add(instance);
            }

            // Add the mount to the weapon instance
            instance.AddMount(mount);
        }

        OnLoadoutChanged?.Invoke();
    }

    // Fire the current weapon
    public void Fire(bool pressedThisFrame)
    {
        WeaponInstance weapon = Current;
        if (weapon == null) return;
        if (!weapon.Data.automatic && !pressedThisFrame) return;

        weapon.TryFire(transform.rotation);
    }

    // Select the next weapon in the loadout. Loop back to the first weapon if at the end of the list.
    public void SelectNext()
    {
        if (_weapons.Count == 0) return;
        _selected = (_selected + 1) % _weapons.Count;
        OnSelectionChanged?.Invoke(_selected);
    }

    // Set max ammo for every weapon
    public void Resupply()
    {
        foreach (var entry in _weapons)
        {
            entry.SetAmmo();
        }
    }
}