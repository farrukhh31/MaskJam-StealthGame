using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartGame : MonoBehaviour
{
    public string gameSceneName = "Game"; 

    void Update()
    {
        // Listen for the Enter key (Return)
        if (Input.GetKeyDown(KeyCode.Return))
        {
            SceneManager.LoadScene(gameSceneName);
        }
    }
}