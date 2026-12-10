using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    InputAction pauseGame;

    public static bool GameIsPaused = false;
    
    public GameObject pauseMenuUI;
    public GameObject inGameHud;

    void Start()
    {
        pauseGame = InputSystem.actions.FindAction("Pause Game");
    }
    // Update is called once per frame
    void Update()
    {
        if (pauseGame.WasPressedThisFrame())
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

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        inGameHud.SetActive(true);
        Time.timeScale = 1f;
        GameIsPaused = false;

    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);
        inGameHud.SetActive(false);
        Time.timeScale = 0f;
        GameIsPaused = true;
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        GameIsPaused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
        Debug.Log("Returning to menu!");
    }
}
