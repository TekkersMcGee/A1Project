using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectiveClickDetect : MonoBehaviour
{
    public Camera cam;
    public Transform player;
    public Material forgetPOIMaterial;

    int score = 0;

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.gameObject.CompareTag("ObjectivePOI"))
                {
                    score += 1;
                    hit.collider.tag = "Untagged";
                    hit.collider.GetComponent<Renderer>().material = forgetPOIMaterial;
                    Debug.Log("Score: "+score);
                }
            }
            else
            {
                Debug.Log("Nothing.");
            }
        }
    }
}
