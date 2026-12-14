using UnityEngine;

// Script for animating the propellor

// By OS

public class PlanePropellor : MonoBehaviour
{
    [SerializeField] GameObject propellor;
    [SerializeField] int speed;

    private void Update()
    {
        transform.Rotate(Vector3.forward, speed * Time.deltaTime, Space.Self);
    }
}
