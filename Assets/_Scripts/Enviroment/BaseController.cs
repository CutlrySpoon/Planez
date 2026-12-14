using UnityEngine;
using System.Collections.Generic;
using static ObjectFaction;
using static GameManager;
using System.Linq;

// Base controller for setting and managing a base

// By OS

public class BaseController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] float minSize;
    [SerializeField] float maxSize;
    [SerializeField] float weightScaling;
    [Space(10)]

    [Header("References")]
    [SerializeField] Transform mesh;
    [SerializeField] MapUI baseMapUI;
    [SerializeField] PlaneAI[] planes;

    List <PlaneAI> _spawnedPlanes = new List<PlaneAI>();

    Faction _faction;
    TileController _tile;

    int _baseID;
    int _planeIndex;
    int _aliveCount;
    bool _alerted;

    private void Awake()
    {
        planes = planes.OrderByDescending(p => p.GetWeighting()).ToArray();
    }

    // Sets the base
    private void Start()
    {
        float sizeX = Random.Range(minSize, maxSize);
        float sizeY = sizeX * 2;

        mesh.localScale = new Vector3(sizeX, 1, sizeY);
        mesh.rotation = Quaternion.Euler(0, Random.Range(0, 359), 0);
    }

    // Unregister from events
    void OnDestroy()
    {
        foreach (PlaneAI plane in _spawnedPlanes)
        {
            if (plane != null && plane.TryGetComponent(out PlaneHealth health))
            {
                health.OnDamaged -= OnDefenderDamaged;
                health.OnDied -= OnDefenderDied;
            }
        }
    }

    // Spawn defences and register reference
    public void SetBase(TileController tile)
    {
        _tile = tile;

        _baseID = gm.BaseCount;
        gm.IncrementBaseCount();

        if (_faction != Faction.Player)
        {
            SpawnDefence();
        }
    }

    // Sets the base colours to match its faction.
    public void SetFaction(Faction faction)
    {
        _faction = faction;

        if (_faction == Faction.Player)
        {
            baseMapUI.SetColour(gm.playerColour);
            baseMapUI.SetMaterial(gm.playerColour);
        }
        else if (_faction == Faction.Friendly)
        {
            baseMapUI.SetColour(gm.friendlyColour);
            baseMapUI.SetMaterial(gm.friendlyColour);
        }
        else if (_faction == Faction.Enemy)
        {
            baseMapUI.SetColour(gm.enemyColour);
            baseMapUI.SetMaterial(gm.enemyColour);
        }

    }

    // Spawn planes based on base budget, heaviest first
    void SpawnDefence()
    {
        float budget = (_baseID + 1) * weightScaling;
        int spawned = 0;

        foreach (PlaneAI plane in planes)
        {
            float cost = plane.GetWeighting();
            if (cost <= 0f) continue;

            while (budget >= cost)
            {
                SpawnPlane(plane);
                budget -= cost;
                spawned++;
            }
        }

        // Guarantee at least one defender
        if (spawned == 0)
            SpawnPlane(planes[planes.Length - 1]);
    }

    // Spawn the given plane and set its values as well as subscribe to its events
    void SpawnPlane(PlaneAI prefab)
    {
        PlaneAI plane = Instantiate(prefab, transform.position, Quaternion.identity, transform);
        plane.SetFaction(_faction);
        _spawnedPlanes.Add(plane);

        if (plane.TryGetComponent(out PlaneHealth health))
        {
            health.OnDamaged += OnDefenderDamaged;
            health.OnDied += OnDefenderDied;
            _aliveCount++;
        }
    }

    // Make all defence planes hostile towards the player when one is attacked
    void AlertDefence()
    {   
        // Call backup
        SpawnDefence();

        // Make all planes hunt player
        foreach (PlaneAI plane in _spawnedPlanes)
        {
            if (plane != null)
                plane.Provoke();
        }

        // Change the base to hostile if it was friendly
        if (_faction == Faction.Friendly)
        {            
            SetFaction(Faction.Enemy);
            _tile.SetFaction(Faction.Enemy);
        }
            
    }

    // Alert the base if one of the planes gets damaged
    void OnDefenderDamaged(float damage)
    {
        if (_alerted) return;
        _alerted = true;

        AlertDefence();
    }

    // Track if a plane dies
    void OnDefenderDied()
    {
        _aliveCount--;

        // If all planes die, base gets captured by the player
        if (_aliveCount <= 0)
            OnDefenceDestroyed();
    }

    void OnDefenceDestroyed()
    {
        gm.AddElo(5000 * _baseID);
        SetFaction(Faction.Player);
        _tile.SetFaction(Faction.Player);
    }
}
