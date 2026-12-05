using UnityEngine;

// Plane health management script

// By OS

public class PlaneHealth : MonoBehaviour, IDamageable
{
    [SerializeField] PlaneObject plane;

    [SerializeField] float testhealth;

    float _health;

    // Set health
    private void Start()
    {
        if (plane != null)
            _health = plane.maxHealth;

        else
            _health = testhealth;
    }

    // public function for damage
    public void TakeDamage(float damage)
    {
        _health -= damage;
        if (_health <= 0)
        {
            Die();
        }
    }

    // Death function
    void Die()
    {
        Debug.Log("Plane destroyed!");
        _health = testhealth;
    }
}
