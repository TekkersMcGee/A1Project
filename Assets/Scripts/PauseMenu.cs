using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    // Initialise variables
    // Input to open the pause menu (Esc)
    InputAction pauseGame;

    public static bool GameIsPaused = false;
    
    public GameObject pauseMenuUI;
    public GameObject inGameHud;

    void Start()
    {
        // Find action binding from Input System
        pauseGame = InputSystem.actions.FindAction("Pause Game");
    }
    // Update is called once per frame
    void Update()
    {
        // On (Esc) key pressed:
        if (pauseGame.WasPressedThisFrame() && EndGoalReachedManager.gameEnded == false)
        {
            if (GameIsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
        
    }

    // Closes pause menu
    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        inGameHud.SetActive(true);
        Time.timeScale = 1f;
        GameIsPaused = false;

    }

    // Opens pause menu
    void Pause()
    {
        pauseMenuUI.SetActive(true);
        inGameHud.SetActive(false);
        Time.timeScale = 0f;
        GameIsPaused = true;
    }

    // Linkage to main menu scene, switches scene to the main menu
    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        GameIsPaused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
        Debug.Log("Returning to menu!");
    }
}
