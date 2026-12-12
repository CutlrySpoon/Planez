using UnityEngine;

// DDOL script for transfering data between scenes

// By OS


// Ensure script executes before others to remove race conditions
[DefaultExecutionOrder(-200)]
public class DDOL : MonoBehaviour
{
    static DDOL _instance;

    // Dont destroy on load and remove duplicates
    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }
}