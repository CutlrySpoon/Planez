using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using static GameManager;

// Plane health management script

// By OS

public class PlaneHealth : MonoBehaviour, IDamageable
{
    [SerializeField] bool isPlayerPlane = false;
    [SerializeField] GameObject explosionPrefab;

    PlaneController _plane;

    public float Health { get; private set; }

    public event Action<float> OnDamaged;
    public event Action OnDied;

    bool _isDead;

    private void Awake()
    {
        _plane = GetComponent<PlaneController>();
    }

    // Set health
    private void Start()
    {
        SetHealth();
    }

    // Public function for setting health
    public void SetHealth()
    {
        if (_plane != null)
            Health = _plane.GetPlaneObject().maxHealth;
    }

    // Public function for damage
    public void TakeDamage(float damage)
    {
        if (_isDead) return;   // fast guns can land several hits in one frame

        Health -= damage;
        OnDamaged?.Invoke(damage);

        if (Health <= 0)
            Die();
    }

    // Return the price of plane fixing
    public float GetFixCost()
    {
        PlaneObject plane = _plane.GetPlaneObject();
        float healthAmount = plane.maxHealth - Health;
        float cost = (plane.planeCost / plane.maxHealth) * healthAmount;

        return cost;
    }

    // Death function
    void Die()
    {
        // Blow tf up (big death)
        Instantiate(explosionPrefab, _plane.transform.position, transform.rotation);

        // Just send the player back to the lobby
        // I am not adding a death screen
        if (isPlayerPlane)
            SceneManager.LoadScene("MainScene");

        else
        {
            gm.AddCredits(_plane.GetPlaneObject().planeCost / 10f);
            _isDead = true;
            OnDied?.Invoke();
            Destroy(gameObject);
        }
    }
}
