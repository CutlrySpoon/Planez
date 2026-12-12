using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Game Manager for storing global game data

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


    public GameObject Player { get; private set; }
    public int BaseCount { get; private set; }

    public Color playerColour;
    public Color friendlyColour;
    public Color enemyColour;



    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BaseCount = 0;
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }


    public void RegisterPlayer(PlaneController player) => Player = player.gameObject;

    public void UnregisterPlayer(PlaneController player)
    {
        if (Player == player) Player = null;
    }

    public void IncrementBaseCount() => BaseCount++;
}