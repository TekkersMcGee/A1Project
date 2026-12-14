using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    // Initialise variables
    private Rigidbody rb;

    public float moveSpeed;
    public float sprintSpeed;
    private float currSpeed;

    private int stamina = 100;
    public Slider stamBar;

    public float rotationSpeed = 5f;


    InputAction moveAction;

    InputAction sprintAction;
    private bool isSprinting = false;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        // Get the player's RigidBody component and retrieve input mappings
        rb = GetComponent<Rigidbody>();
        currSpeed = moveSpeed;

        moveAction = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");

        InvokeRepeating("StaminaCalc", 0f, .0375f);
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
            rb.MovePosition(transform.position + movement * currSpeed * Time.deltaTime);
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            rb.MoveRotation(Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime));
        }

    }

    private void Update()
    {
        Sprinting();
    }



    void Sprinting()
    {
        if (sprintAction.WasPressedThisFrame() && isSprinting == false && stamina > 0)
        {
            isSprinting = true;
            currSpeed = sprintSpeed;
        }
        else if (sprintAction.WasPressedThisFrame() && isSprinting == true || stamina <= 0)
        {
            isSprinting = false;
            currSpeed = moveSpeed;
        }
    }

    void StaminaCalc()
    {
        Vector2 temp = moveAction.ReadValue<Vector2>();
        float moving = temp.sqrMagnitude;

        if (isSprinting && moving > 0.01f)
        {
            stamina -= 1;
            stamBar.value = stamina;
        }

        if ((isSprinting == false && stamina < 100) || (moving < 0.01f && stamina < 100))
        {
            stamina += 1;
            stamBar.value = stamina;
        }
    }
}
