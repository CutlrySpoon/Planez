using UnityEngine;

// Gun scriptable object for shooting weapons
// The actual shoot function with weapon data

// By OS

[CreateAssetMenu(fileName = "Gun", menuName = "ScriptableObjects/Weapons/Gun")]
public class GunObject : WeaponObject
{
    [Header("Visuals")]
    [SerializeField] Tracer tracer;
    [SerializeField] float range;
    [SerializeField] LayerMask hitMask;

    // Raycast shooting with visual tracer and damage application
    public override void Fire(Vector3 position, Quaternion rotation)
    {
        Vector3 dir = rotation * Vector3.forward;
        Vector3 end = position + dir * range;

        if (Physics.Raycast(position, dir, out RaycastHit hit, range, hitMask))
        {
            end = hit.point;

            if (hit.collider.TryGetComponent(out IDamageable target))
                target.TakeDamage(damage);
        }

        Tracer t = Instantiate(tracer, position, rotation);
        t.SetTarget(end);
    }
}