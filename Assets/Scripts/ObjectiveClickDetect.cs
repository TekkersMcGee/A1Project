using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ObjectiveClickDetect : MonoBehaviour
{
    public Camera cam;
    public Transform player;
    public Material forgetPOIMaterial;
    public TextMeshProUGUI score_tracker;

    int score = 0;

    // Update is called once per frame
    void Start()
    {
        score_tracker.text = score.ToString();
    }

    void Update()
    {
        clickDetection();
    }


    void clickDetection()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && PauseMenu.GameIsPaused == false)
        {
            Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.gameObject.CompareTag("ObjectivePOI"))
            {


                Vector3 pointOnA = hit.collider.ClosestPoint(player.position);
                Vector3 pointOnB = player.GetComponent<Collider>().ClosestPoint(pointOnA);

                float distance = Vector3.Distance(pointOnA, pointOnB);

                if (distance < 3f)
                {
                    score++;
                    score_tracker.text = score.ToString();
                    hit.collider.tag = "Untagged";
                    hit.collider.GetComponent<Renderer>().material = forgetPOIMaterial;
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
