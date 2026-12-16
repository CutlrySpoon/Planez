using UnityEngine;

// This completely discombobulates a gameobject over time
// Used on explosion vfx to clean up
// I really couldnt be asked to create a vfx pooling system for something so small zzzz

// By me ofc 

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
