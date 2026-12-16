using UnityEngine;
using UnityEngine.SceneManagement;

// This just loads the main menu scene from bootstrap scene after registering singleton managers

// AHHHHHH

public class SceneLoader : MonoBehaviour
{
    private void Awake()
    {
        SceneManager.LoadScene("MainScene");
    }
}













// I do wonder if Gav (or whom it may concern) will actually read all the scripts and comments
// I am giving words of encouragement: You can do it!
