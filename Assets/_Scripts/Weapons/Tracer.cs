using UnityEngine;

public class Tracer : MonoBehaviour
{
    [SerializeField] TrailRenderer trail;
    [SerializeField] float speed = 300f;

    Vector3 _target;
    bool _arrived;

    public void SetTarget(Vector3 target) => _target = target;

    void Update()
    {
        if (_arrived) return;

        transform.position = Vector3.MoveTowards(transform.position, _target, speed * Time.deltaTime);

        if ((transform.position - _target).sqrMagnitude < 0.0001f)
            Destroy();
    }

    void Destroy()
    {
        _arrived = true;
        trail.emitting = false;
        Destroy(gameObject, trail.time);
    }
}