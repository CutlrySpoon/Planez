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

    // Sets the base
    private void Start()
    {
        float sizeX = Random.Range(minSize, maxSize);
        float sizeY = sizeX * 2;

        mesh.localScale = new Vector3(sizeX, 1, sizeY);
        mesh.rotation = Quaternion.Euler(0, Random.Range(0, 359), 0);

        planes = planes.OrderByDescending(p => p.GetWeighting()).ToArray();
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

    // Spawn one or more planes based on weighting
    void SpawnDefence()
    {
        SpawnPlane();

        float weight = (_baseID + 1) * weightScaling;

        // Spawn planes based on weighting, starting with the heaviest plane first
        while (weight > planes[_planeIndex].GetWeighting())
        {
            SpawnPlane();
            weight -= planes[_planeIndex].GetWeighting();
        }
    }

    // Spawn plane and set its values as well as subscribe to its event
    void SpawnPlane()
    {
        PlaneAI plane = Instantiate(planes[_planeIndex], transform.position, Quaternion.identity, transform);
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
        SetFaction(Faction.Player);
        _tile.SetFaction(Faction.Player);
    }
}
