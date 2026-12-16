using UnityEngine;

// Script for animating the propellor (It spins!)
// Make sure to attach this to the object that should spin. Not the root!
// But attach it to the root for fun if youre feeling silly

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
