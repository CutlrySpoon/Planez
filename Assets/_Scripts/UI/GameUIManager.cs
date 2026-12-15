using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static GameManager;
using static MapManager;

// Manager for UI in the game scene

// By OS

public class GameUIManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] float speedScale;
    [Space(5)]

    [SerializeField] float aimMinDistance;
    [SerializeField] float aimMaxDistance;
    [Space(10)]

    [Header("References")]
    [SerializeField] TextMeshProUGUI speedKnotsText;
    [SerializeField] TextMeshProUGUI speedMachText;
    [SerializeField] TextMeshProUGUI throttleText;
    [SerializeField] TextMeshProUGUI healthText;
    [SerializeField] TextMeshProUGUI xPosText;
    [SerializeField] TextMeshProUGUI yPosText;
    [SerializeField] TextMeshProUGUI locationText;
    [SerializeField] TextMeshProUGUI creditsText;
    [SerializeField] TextMeshProUGUI eloText;
    [Space(5)]

    [SerializeField] RectTransform weaponContent;
    [SerializeField] RectTransform selectionObject;
    [SerializeField] RectTransform reticle;
    [Space(5)]

    [SerializeField] WeaponListItem itemPrefab;
    [SerializeField] CameraController cam;


    PlaneController _plane;
    PlaneObject _planeObject;
    PlaneHealth _health;
    WeaponController _weapons;
    TileController _currentTile;

    Camera _cam;

    readonly List<WeaponListItem> _items = new List<WeaponListItem>();

    // Register events
    private void OnEnable()
    {
        mm.OnTileChanged += HandleTileChange;
    }

    // Deregister events
    private void OnDestroy()
    {
        if (_currentTile != null && mm != null)
            mm.OnTileChanged -= HandleTileChange;

        if (_weapons != null)
        {
            _weapons.OnLoadoutChanged -= RebuildLoadout;
            _weapons.OnSelectionChanged -= HighlightSelected;
        }
    }

    private void Awake()
    {
        selectionObject.gameObject.SetActive(false);
    }

    private void Start()
    {
        if (mm.CurrentTile != null) HandleTileChange(mm.CurrentTile);

        // Set references
        if (_plane == null)
        {
            GameObject player = gm.Player;
            if (player == null) return;
            _plane = player.GetComponent<PlaneController>();
            _health = player.GetComponent<PlaneHealth>();
            _planeObject = _plane.GetPlaneObject();
        }

        if (_weapons == null || _plane == null)
        {
            _weapons = _plane.GetComponent<WeaponController>();
            if (_weapons == null) return;
            _weapons.OnLoadoutChanged += RebuildLoadout;
            _weapons.OnSelectionChanged += HighlightSelected;
            RebuildLoadout();
        }
    }


    // Update UI
    private void Update()
    {
        // Update variables
        float speed = _plane.Speed * speedScale;
        float health = _health.Health / _planeObject.maxHealth * 100;

        // Update UI Text
        speedKnotsText.text = $"KT: {Mathf.RoundToInt(SpeedUnits.ToKnots(speed))}";
        speedMachText.text = $"MA: {SpeedUnits.ToMach(speed):F2}";
        throttleText.text = $"{_plane.Throttle * 100:F0} %";
        healthText.text = $"{health:F0} %";
        xPosText.text = $"xPos: {_plane.transform.position.x:F0}°";
        yPosText.text = $"yPos: {_plane.transform.position.z:F0}°";
        creditsText.text = $"$ {gm.PlayerCredits:F0}";
        eloText.text = $"$/M = + ${gm.PlayerElo:F0}";

        UpdateFactionUI(_currentTile);
    }

    // Update reticle
    private void LateUpdate()
    {
        if (_cam == null)
            _cam = cam.GetCamera();

        // Get and set reticle point
        float camHeight = cam.transform.position.y - _plane.transform.position.y;
        float time = Mathf.InverseLerp(cam.GetMinZoom(), cam.GetMaxZoom(), camHeight);
        float aimDistance = Mathf.Lerp(aimMinDistance, aimMaxDistance, time);

        Vector3 forward = _plane.transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 worldPoint = _plane.transform.position + forward * aimDistance;
        Vector3 screenPoint = _cam.WorldToScreenPoint(worldPoint);

        reticle.position = screenPoint;
    }

    // Update currentTile
    void HandleTileChange(TileController tile)
    {
        _currentTile = tile;
    }

    // Update UI to display current players tile position
    void UpdateFactionUI(TileController tile)
    {
        if (tile.Faction == ObjectFaction.Faction.Player)
        {
            locationText.text =
                $"TERRITORY: {tile.Faction}" +
                $"\nFIX PLANE: (${_health.GetFixCost()}) Press: Z" +
                $"\nRESUPPLY AMMO: (${_weapons.GetResuplyCost()}) Press: X";
        }

        else
            locationText.text = $"TERRITORY: {tile.Faction}";
    }

    // Display weapon UI
    void RebuildLoadout()
    {
        foreach (WeaponListItem item in _items)
        {
            Destroy(item.gameObject);
        }
            
        _items.Clear();

        foreach (WeaponInstance weapon in _weapons.Weapons)
        {
            WeaponListItem item = Instantiate(itemPrefab, weaponContent);
            item.Setup(weapon);
            _items.Add(item);
        }

        HighlightSelected(_weapons.SelectedIndex);
    }

    // Move selection square to be over selected weapon
    void HighlightSelected(int selected)
    {
        if (_items.Count == 0)
        {
            selectionObject.gameObject.SetActive(false);
            return;
        }

        selectionObject.gameObject.SetActive(true);
        Vector2 pos = selectionObject.anchoredPosition;
        pos.y = selected * 75f;
        selectionObject.anchoredPosition = -pos;
    }
}

// Convert units
public static class SpeedUnits
{
    const float MetresPerSecondToKnots = 1.943844f;
    const float SpeedOfSound = 340.3f;

    public static float ToKnots(float metresPerSecond) => metresPerSecond * MetresPerSecondToKnots;
    public static float ToMach(float metresPerSecond) => metresPerSecond / SpeedOfSound;
}
