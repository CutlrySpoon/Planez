using TMPro;
using UnityEngine;
using static GameManager;

// Simple UI for displaying weapon data to select weapon in main menu

// By OS

public class WeaponContent : MonoBehaviour
{
    [SerializeField] LoadoutEntry[] loadout;
    [Space(5)]

    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI damageText;
    [SerializeField] TextMeshProUGUI costText;
    [SerializeField] TextMeshProUGUI fireRateText;
    [SerializeField] TextMeshProUGUI ammoText;

    // Set UI to display weapon data
    private void Start()
    {
        WeaponObject weapon = loadout[0].weapon;

        nameText.text = $"{weapon.weaponName} (x{loadout.Length})";
        damageText.text = $"Damage: {weapon.damage}";
        costText.text = $"Cost: ${weapon.weaponCost * loadout.Length}";
        fireRateText.text = $"Fire Rate: {weapon.fireRate}";
        ammoText.text = $"Ammo: {weapon.maxAmmo}";
    }

    // Assing weapons to game manager to store loadout data between scenes
    public void OnContentButtonPress()
    {
        foreach (LoadoutEntry entry in loadout)
            gm.SetPlayerLoadout(entry);
    }
}
