using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

// Game Manager for storing and managing global game data

// By OS

// Ensure script executes before others to remove race conditions
[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    private static GameManager instance;

    // Check if instance exists already.
    public static GameManager gm
    {
        get
        {
            if (instance == null)
            {
                GameObject obj = new GameObject("GameManager");
                instance = obj.AddComponent<GameManager>();
            }

            return instance;
        }
    }

    [SerializeField] float startingCredits;
    [SerializeField] float startingElo;


    public GameObject Player { get; private set; }
    public int BaseCount { get; private set; }
    public float PlayerCredits { get; private set; }
    public float PlayerElo { get; private set; }
    public float LoadoutCost { get; private set; }
    public bool PlayerSet { get; private set; }


    public Color playerColour;
    public Color friendlyColour;
    public Color enemyColour;
    [Space(5)]


    PlaneObject _planeObject;
    List <LoadoutEntry> _loadout = new List<LoadoutEntry>();

    float _time;



    private void Awake()
    {
        instance = this;
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    // Set run data on Start and subscibe to event
    private void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;

        BaseCount = 0;
        PlayerCredits = startingCredits;
        PlayerElo = startingElo;
    }

    // Rest player and map data on scene load (player death)
    // Assign player data on scene load (starting run)
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BaseCount = 0;
        LoadoutCost = 0;
        PlayerElo = startingElo;
        PlayerSet = false;

        // Prevent soft lock
        if (PlayerCredits < startingCredits)
            PlayerCredits = startingCredits;

        // Set plane and weapons from main menu selection
        if (Player != null && _planeObject != null)
        {
            PlaneController plane = Player.GetComponent<PlaneController>();
            plane.SetPlane(_planeObject);
            plane.SetLoadout(_loadout.ToArray());
        }
    }

    private void Update()
    {
        CreditsPerMin();
    }

    private void CreditsPerMin()
    {
        _time += Time.deltaTime;

        if (_time >= 60)
        {
            PlayerCredits += PlayerElo;
            _time = 0;
        }
    }


    // Runs on player to register in GM for all scripts to be able to read player
    public void RegisterPlayer(PlaneController player) => Player = player.gameObject;

    public void UnregisterPlayer(PlaneController player)
    {
        if (Player == player) Player = null;
    }

    // Functions for changing game data
    public void AddCredits(float count)
    {
        PlayerCredits += count;
    }

    public void TakeCredits(float count)
    {
        PlayerCredits -= count;
    }

    public void AddElo(float count)
    {
        PlayerElo += count;
    }

    public void IncrementBaseCount() => BaseCount++;


    // Set player data to pass to player on scene load
    public void SetPlayerPlane(PlaneObject plane)
    {
        _planeObject = plane;
        PlayerSet = false;
        LoadoutCost = 0;
        ClearPlayerLoadout();
    }

    public void SetPlayerLoadout(LoadoutEntry loadout)
    {
        int index = _loadout.FindIndex(e => e.placement == loadout.placement);

        if (index >= 0)
            _loadout[index] = loadout;
        else
            _loadout.Add(loadout);

        PlayerSet = true;
        UpdateCost();
    }

    // Update total weapons cost from installed weapons
    private void UpdateCost()
    {
        LoadoutCost = 0;
        foreach (LoadoutEntry e in _loadout)
            if (e.weapon != null)
                LoadoutCost += e.weapon.weaponCost;
    }

    // Clear loadout on plane change
    private void ClearPlayerLoadout()
    {
        _loadout.Clear();
    }
}