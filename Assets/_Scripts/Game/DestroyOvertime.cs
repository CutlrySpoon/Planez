using UnityEngine;

public class DestroyOvertime : MonoBehaviour
{
    [SerializeField] int maxTime;

    float _time;

    void Update()
    {
        _time += Time.deltaTime;

        if (_time >= maxTime)
            Destroy(this.gameObject);
    }
}
