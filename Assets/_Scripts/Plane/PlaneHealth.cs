using System;
using UnityEngine;

// Plane health management script

// By OS

public class PlaneHealth : MonoBehaviour, IDamageable
{
    [SerializeField] PlaneObject plane;
    [SerializeField] bool isPlayerPlane = false;

    [SerializeField] float testHealth;

    public float Health { get; private set; }

    public event Action<float> OnDamaged;
    public event Action OnDied;

    bool _isDead;

    // Set health
    private void Start()
    {
        if (plane != null)
            Health = plane.maxHealth;

        else
            Health = testHealth;
    }

    // public function for damage
    public void TakeDamage(float damage)
    {
        if (_isDead) return;   // fast guns can land several hits in one frame

        Health -= damage;
        OnDamaged?.Invoke(damage);

        if (Health <= 0)
            Die();
    }

    // Death function

    void Die()
    {
        if (isPlayerPlane)
            Health = testHealth;
        else
        {
            _isDead = true;
            OnDied?.Invoke();
            Destroy(gameObject);
        }
    }
}
