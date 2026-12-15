using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using static GameManager;
using Unity.VisualScripting;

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


    private void Start()
    {
        playMenu.SetActive(true);
        planeMenu.SetActive(false);
        weaponMenu.SetActive(false);
        errorObject.SetActive(false);

        playerCreditsText.text = $"Available Credits: ${gm.PlayerCredits}";
    }

    private void FixedUpdate()
    {
        _weaponCost = gm.LoadoutCost;
        _totalCost = _planeCost + _weaponCost;

        weaponCostText.text = $"${_weaponCost}";
        totalCostText.text = $"${_totalCost}";
        planeCostText.text = $"${_planeCost}";

        UpdateError();
    }

    void UpdateWeaponsUI(PlaneObject plane)
    {
        foreach (WeaponContent weapon in _currentWeapons)
            Destroy(weapon.gameObject);

        _currentWeapons.Clear();

        foreach (WeaponContent prefab in plane.availableWeapons)
            _currentWeapons.Add(Instantiate(prefab, weaponsContentParent));
    }

    void UpdateError()
    {
        bool notSet = !gm.PlayerSet;
        bool tooExpensive = gm.PlayerCredits < _totalCost;

        errorObject.SetActive(notSet || tooExpensive);

        if (notSet)
            errorText.text = "Insufficient Selection";

        else if (tooExpensive)
            errorText.text = "Insufficient Funds";
    }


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
        gm.SetPlayerLoadout(null, 0);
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
