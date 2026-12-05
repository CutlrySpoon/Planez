using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] PlaneObject plane;

    [SerializeField] int testhealth;

    int _health;

    private void Start()
    {
        if (plane != null)
            _health = plane.maxHealth;

        else
            _health = testhealth;
    }

    public void TakeDamage(int damage)
    {
        _health -= damage;
        if (_health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Plane destroyed!");
        _health = testhealth;
    }
}
