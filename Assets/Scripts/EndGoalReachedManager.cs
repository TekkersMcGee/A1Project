using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;

public class EndGoalReachedManager : MonoBehaviour
{
    // Player Camera
    [Header("Camera Management")]
    public Camera playerCam;

    //Ending Camera Background
    public Camera endingCam;
    public Transform target;
    private float speed = 15f;

    // UI Elements
    [Header("UI Elements")]
    public GameObject endUI;
    public GameObject HUD;

    public TextMeshProUGUI scoreDisplay;
    public TextMeshProUGUI timeDisplay;

    // Global Game End Value
    public static bool gameEnded = false;

    void Start()
    {
        gameEnded = false;
        HUD.SetActive(true);
    }
    // Update is called once per frame
    void Update()
    {
        CameraRotate();
    }



    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("EndGoal"))
        {
            gameEnded = true;
            GetComponent<PlayerController>().enabled = false;

            playerCam.gameObject.SetActive(false);
            endingCam.gameObject.SetActive(true);

            HUD.SetActive(false);
            endUI.SetActive(true);


            Debug.Log("YIPPEE!!! You Finished!");
            StatisticsDisplay();
        }
    }


    void CameraRotate()
    {
        endingCam.transform.RotateAround(target.position, Vector3.up, speed * Time.deltaTime);
    }


    void StatisticsDisplay()
    {
        
        float score = ObjectiveClickDetect.score;
        float OBcap = RandomObjectives.possibleObjectiveCap;
        float timerValue = Timer.timerValue;


        if (score <= OBcap * 0.25)
        {
            scoreDisplay.color = Color.red;
            scoreDisplay.text = score.ToString();
        }
        else if (score <= OBcap * 0.75)
        {
            scoreDisplay.color = Color.yellow;
            scoreDisplay.text = score.ToString();
        }
        else 
        {
            scoreDisplay.color = Color.green;
            scoreDisplay.text = score.ToString();
        }



        if (timerValue <= 60)
        {
            timeDisplay.color = Color.green;
            timeDisplay.text = timerValue.ToString();
        }
        else if (timerValue > 60 && timerValue <= 120)
        {
            timeDisplay.color = Color.yellow;
            timeDisplay.text = timerValue.ToString();
        }
        else
        {
            timeDisplay.color = Color.red;
            timeDisplay.text = timerValue.ToString();
        }
    }

    
    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
