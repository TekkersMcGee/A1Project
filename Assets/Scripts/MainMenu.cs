using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // connected to "Begin!" button on main menu, increments the scene in the scene order and moves to the Game scene
    public void PlayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    // connected to "Quit" button on main menu, only works in a standalone application version of the game
    public void QuitGame()
    {
        Debug.Log("Quit!");
        Application.Quit();
    }
}
