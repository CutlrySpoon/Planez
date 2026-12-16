using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using static GameManager;

// UI manager for main menu scene

// By OS

public class MainUIManager : MonoBehaviour
{
    [SerializeField] GameObject playMenu;
    [SerializeField] GameObject planeMenu;
    [SerializeField] GameObject weaponMenu;
    [SerializeField] GameObject errorObject;
    [Space(5)]

    [SerializeField] TextMeshProUGUI totalCostText;
    [SerializeField] TextMeshProUGUI planeCostText;
    [SerializeField] TextMeshProUGUI weaponCostText;
    [SerializeField] TextMeshProUGUI playerCreditsText;
    [SerializeField] TextMeshProUGUI errorText;
    [Space(5)]

    [SerializeField] Transform planePreviewParent;
    [SerializeField] Transform weaponsContentParent;

    GameObject _currentPlanePreview;
    List<WeaponContent> _currentWeapons = new List<WeaponContent>();

    float _totalCost;
    float _planeCost;
    float _weaponCost;

    
    // Set panels and UI at start
    private void Start()
    {
        playMenu.SetActive(true);
        planeMenu.SetActive(false);
        weaponMenu.SetActive(false);
        errorObject.SetActive(false);

        playerCreditsText.text = $"Available Credits: ${gm.PlayerCredits}";
    }

    // Update UI based on player selection
    // (I could have made this better by using events)
    // But that is too much effort rn and icba
    private void FixedUpdate()
    {
        _weaponCost = gm.LoadoutCost;
        _totalCost = _planeCost + _weaponCost;

        weaponCostText.text = $"${_weaponCost}";
        totalCostText.text = $"${_totalCost}";
        planeCostText.text = $"${_planeCost}";

        UpdateError();
    }

    // Set weapons scroll view content list based on chosen plane
    void UpdateWeaponsUI(PlaneObject plane)
    {
        // Clear content
        foreach (WeaponContent weapon in _currentWeapons)
            Destroy(weapon.gameObject);

        // Clear any previous player selected weapons as new plane has new weapons
        _currentWeapons.Clear();

        // Populate scroll view with new weapons
        foreach (WeaponContent prefab in plane.availableWeapons)
            _currentWeapons.Add(Instantiate(prefab, weaponsContentParent));
    }

    // Update error message to prevent player from starting game
    // Either without a plane / gun or selection is too expensive
    void UpdateError()
    {
        bool notSet = !gm.PlayerSet;
        bool tooExpensive = gm.PlayerCredits < _totalCost;

        errorObject.SetActive(notSet || tooExpensive);

        // Update error message
        if (notSet)
            errorText.text = "Insufficient Selection";

        else if (tooExpensive)
            errorText.text = "Insufficient Funds";
    }

    // BUTTONS!!!
    public void OnPlayMenuButtonPress()
    {
        playMenu.SetActive(true);
        planeMenu.SetActive(false);
        weaponMenu.SetActive(false);
    }

    public void OnPlaneMenuButtonPress()
    {
        playMenu.SetActive(false);
        planeMenu.SetActive(true);
        weaponMenu.SetActive(false);
    }

    public void OnWeaponMenuButtonPress()
    {
        playMenu.SetActive(false);
        planeMenu.SetActive(false);
        weaponMenu.SetActive(true);
    }

    public void OnPlaneSelectButtonPress(PlaneObject plane)
    {
        gm.SetPlayerPlane(plane);
        _planeCost = plane.planeCost;

        UpdateWeaponsUI(plane);

        if (_currentPlanePreview != null)
            Destroy(_currentPlanePreview.gameObject);

        _currentPlanePreview = Instantiate(plane.plane.gameObject, planePreviewParent);
    }

    public void OnPlayButtonPress()
    {
        SceneManager.LoadScene("GameScene");
        gm.TakeCredits(_totalCost);
    }
}
