using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Initialise variables
    private Rigidbody rb;

    public float moveSpeed = 15f;
    public float rotationSpeed = 15f;

    InputAction moveAction;
    InputAction sprintAction;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        // Get the player's RigidBody component and retrieve input mappings

        rb = GetComponent<Rigidbody>();
        moveAction = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        // Get the Vector2 value of the input through the movemment key and convert it to a Vector3 value
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        Vector3 movement = new Vector3(moveValue.x, 0, moveValue.y);


        // Handle rotation based on direction of movement
        if(moveValue.magnitude > .1f)
        {
            rb.MovePosition(transform.position + movement * moveSpeed * Time.deltaTime);
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            rb.MoveRotation(Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime));
        }
    }
}
