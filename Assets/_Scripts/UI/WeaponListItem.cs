using TMPro;
using UnityEngine;
using UnityEngine.UI;

// UI object for displaying weapon data

// By OS

public class WeaponListItem : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] TextMeshProUGUI weaponName;
    [SerializeField] TextMeshProUGUI ammoCount;

    WeaponInstance _weapon;

    // Assign weapon reference and display name
    public void Setup(WeaponInstance weapon)
    {
        _weapon = weapon;
        image.sprite = _weapon.Data.weaponUI;
        weaponName.text = _weapon.Data.weaponName;
    }
    
    // Display and update ammo count
    private void Update()
    {
        ammoCount.text = $"AMM: {_weapon.Ammo}";
    }
}
