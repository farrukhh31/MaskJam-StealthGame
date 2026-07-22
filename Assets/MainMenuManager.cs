using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void LoadHouseInterior()
    {
        SceneManager.LoadScene("House Interior");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
