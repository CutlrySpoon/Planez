using UnityEngine;
using UnityEngine.SceneManagement;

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


    public GameObject Player { get; private set; }
    public int BaseCount { get; private set; }
    public float PlayerCredits { get; private set; }
    public float PlayerElo { get; private set; }


    public Color playerColour;
    public Color friendlyColour;
    public Color enemyColour;
    [Space(5)]

    [SerializeField] float startingCredits;
    [SerializeField] float startingElo;


    float _time;



    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;

        PlayerCredits = startingCredits;
        PlayerElo = startingElo;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BaseCount = 0;
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    private void Update()
    {
        CreditsPerMin();
    }


    public void RegisterPlayer(PlaneController player) => Player = player.gameObject;

    public void UnregisterPlayer(PlaneController player)
    {
        if (Player == player) Player = null;
    }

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

    private void CreditsPerMin()
    {
        _time += Time.deltaTime;

        if (_time >= 60)
        {
            PlayerCredits += PlayerElo;
            _time = 0;
        }
    }
}