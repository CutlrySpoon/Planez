using System;
using UnityEngine;

// Plane health management script

// By OS

public class PlaneHealth : MonoBehaviour, IDamageable
{
    [SerializeField] PlaneObject plane;

    [SerializeField] float testHealth;

    public float Health { get; private set; }

    public event Action<float> OnDamaged;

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
        Health -= damage;
        OnDamaged?.Invoke(damage);

        if (Health <= 0)
        {
            Die();
        }
    }

    // Death function
    void Die()
    {
        Debug.Log($" { this.gameObject.name } destroyed!");
        Health = testHealth;
    }
}
