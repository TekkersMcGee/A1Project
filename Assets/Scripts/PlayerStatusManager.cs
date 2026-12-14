using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerStatusManager : MonoBehaviour
{
    public GameObject screenCover;
    public GameObject HUD;

    public AudioSource DeathSFX;
    public AudioSource WorldAudio;

    void Start()
    {
        screenCover.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Vehicle") && EndGoalReachedManager.gameEnded == false)
        {
            DeathScreenManagement();
        }
    }

    void DeathScreenManagement()
    {
        EndGoalReachedManager.gameEnded = true;
        HUD.SetActive(false);
        WorldAudio.Pause();
        DeathSFX.Play();
        
        screenCover.SetActive(true);
        GetComponent<PlayerController>().enabled = false;

        StartCoroutine(Restart());
    }

    IEnumerator Restart()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
