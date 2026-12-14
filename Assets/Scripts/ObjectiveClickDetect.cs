using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ObjectiveClickDetect : MonoBehaviour
{

    // Initialise variables
    public Camera cam;
    public Transform player;
    public TextMeshProUGUI score_tracker;
    public AudioSource doorbell;

    public static float score = 0;

    // Set score UI tracker to display 0 on Start
    void Start()
    {
        score = 0;
        score_tracker.text = score.ToString();
    }

    // Call function to handle raycasting
    void Update()
    {
        clickDetection();
    }


    void clickDetection()
    {
        // check if the left mouse button was pressed AND the game isn't paused AND the ending sequence isn't active
        if (Mouse.current.leftButton.wasPressedThisFrame && PauseMenu.GameIsPaused == false && EndGoalReachedManager.gameEnded == false)
        {
            // draw a ray (a line) from the camera through the mouse pointer and see what it hits
            Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());

            // If the line hits and the hit object has the Objective tag, continue into logic
            if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.gameObject.CompareTag("ObjectivePOI"))
            {

                // get closest point between player and the hit object's collider
                Vector3 pointOnA = hit.collider.ClosestPoint(player.position);
                Vector3 pointOnB = player.GetComponent<Collider>().ClosestPoint(pointOnA);

                float distance = Vector3.Distance(pointOnA, pointOnB);

                // check if distance from object when clicked is within threshold
                if (distance < 3f)
                {
                    // bump up score + write value to score tracker, remove the clickable tag and remove the highlight from the building texture
                    score++;
                    score_tracker.text = score.ToString();

                    doorbell.Play();

                    hit.collider.tag = "Untagged";
                    hit.collider.GetComponent<Renderer>().material.DisableKeyword("_EMISSION");
                    Debug.Log("Score: "+score);
                }


            }
            else
            {
                Debug.Log("Uninteractable/Nothing Hit.");
            }
        }
    }
}
