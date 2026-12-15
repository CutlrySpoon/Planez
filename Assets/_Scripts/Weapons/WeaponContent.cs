using TMPro;
using UnityEngine;
using static GameManager;

public class WeaponContent : MonoBehaviour
{
    [SerializeField] LoadoutEntry[] loadout;
    [Space(5)]

    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI damageText;
    [SerializeField] TextMeshProUGUI costText;
    [SerializeField] TextMeshProUGUI fireRateText;
    [SerializeField] TextMeshProUGUI ammoText;

    private void Start()
    {
        WeaponObject weapon = loadout[0].weapon;

        nameText.text = $"{weapon.weaponName} (x{loadout.Length})";
        damageText.text = $"Damage: {weapon.damage}";
        costText.text = $"Cost: ${weapon.weaponCost * loadout.Length}";
        fireRateText.text = $"Fire Rate: {weapon.fireRate}";
        ammoText.text = $"Ammo: {weapon.maxAmmo}";
    }

    public void OnContentButtonPress()
    {
        float cost = loadout[0].weapon.weaponCost * loadout.Length;
        gm.SetPlayerLoadout(loadout, cost);
    }
}
