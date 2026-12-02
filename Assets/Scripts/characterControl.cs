using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class charactercontroller : MonoBehaviour
{

   

   
    public float speedMultiplier = 3.0f;
    public float gamespeedMultiplier = 1.0f;



    public float maxJumpHeight = 20.0f;
    public float jumpVelocity = 0f;

    public float jumptimer = 0f;
    public float jumptimerMax = 0.5f;

    public bool isJumping = false;

    public bool isGrounded = false;


    public float x;
    public float y;
    public Vector3 movementInput3;

    Vector3 currentMovement;
    Vector3 cameraRightRotation;
    Vector3 cameraForwardRotation;

    public GameObject playerCamera;

    public Rigidbody playerRigidbody;

    public MonoBehaviour cameraScript;

    //public CharacterController characterController;

    inputSystem playerInput;
    // Add this field to the class (tweak value to taste)
    [SerializeField] private float maxSpeedChangePerSecond = 12f;

    void Start()
    {
        Time.timeScale = gamespeedMultiplier;
        cameraScript = GameObject.Find("cameraHolder").GetComponent<MonoBehaviour>();
        playerRigidbody = GetComponent<Rigidbody>();
        //characterController = GetComponent<CharacterController>();
        playerInput = new inputSystem();
        playerInput.Player.Enable();
        playerInput.Player.Move.started += onMovementInput;
        playerInput.Player.Move.performed += onMovementInput;
        playerInput.Player.Move.canceled += onMovementInput;
        playerInput.Player.Jump.started += onJumpInput;
        playerInput.Player.Jump.canceled += onJumpInput;
        playerCamera = GameObject.Find("cameraHolder");
    }

    // Update is called once per frame
    

    void Update()
    {
        updateDirection();
        // Replace the original direct assignment with this (e.g. inside FixedUpdate)
        var targetVelocity = new Vector3(currentMovement.x, playerRigidbody.linearVelocity.y, currentMovement.z);
        playerRigidbody.linearVelocity = Vector3.MoveTowards(playerRigidbody.linearVelocity, targetVelocity, maxSpeedChangePerSecond * Time.fixedDeltaTime);
        if (isJumping && jumptimer < jumptimerMax)
        {
            playerRigidbody.linearVelocity = new Vector3(playerRigidbody.linearVelocity.x, jumpVelocity, playerRigidbody.linearVelocity.z);
             // Reset jumping state after applying jump velocity
             //playerRigidbody.AddForce(Vector3.up * jumpVelocity, ForceMode.VelocityChange);
        }
        

        if (isJumping)
        {
            jumptimer += Time.fixedDeltaTime;
            if (jumptimer >= jumptimerMax)
            {
                isJumping = false;
            }
        }

        
    }

    void onMovementInput(InputAction.CallbackContext context)
    {
        Vector2 movementInput = context.ReadValue<Vector2>();
         
        cameraForwardRotation = playerCamera.transform.forward;
        cameraForwardRotation.Normalize();
        cameraRightRotation = playerCamera.transform.right;
        cameraRightRotation.Normalize();

        // Handle movement input here
        Vector3 movement = (cameraForwardRotation * movementInput.y + cameraRightRotation * movementInput.x);
        currentMovement = new Vector3(movement.x*speedMultiplier, 0f, movement.z*speedMultiplier);
        x =movementInput.x;
        y = movementInput.y;
        movementInput3 = movement;

        Console.WriteLine("Movement Input: " + movementInput);
        Console.WriteLine("Current Movement: " + currentMovement);
        
    }

    void onJumpInput(InputAction.CallbackContext context)
    {
        if (context.started && isGrounded)
        {
            // Handle jump input here
            //jumpVelocity = Mathf.Sqrt(2 * maxJumpHeight * Mathf.Abs(Physics.gravity.y));
            jumpVelocity = maxJumpHeight;
            Console.WriteLine("Jump Input Started");
            isJumping = true;
        }
        if (context.canceled)
        {
            if (playerRigidbody.linearVelocity.y > 0 )
            {
                //if (jumptimer > jumptimerMax) { playerRigidbody.linearVelocity = new Vector3(playerRigidbody.linearVelocity.x, 0f, playerRigidbody.linearVelocity.z); }
                playerRigidbody.linearVelocity = new Vector3(playerRigidbody.linearVelocity.x, 0f, playerRigidbody.linearVelocity.z);
                Console.WriteLine("Jump Input Canceled");
                isJumping = false;
            }
        }
    }
    public void updateDirection()
    {
        cameraForwardRotation = playerCamera.transform.forward;
        cameraForwardRotation.Normalize();
        cameraRightRotation = playerCamera.transform.right;
        cameraRightRotation.Normalize();
        Vector3 movement = (cameraForwardRotation * y + cameraRightRotation * x);
        
        currentMovement = new Vector3(movement.x * speedMultiplier, 0f, movement.z * speedMultiplier);
    }

    public void isgrounded()
    {
        isGrounded = true;
        isJumping = false;
        jumptimer = 0f;
    }

    public void notgrounded()
    {
        isGrounded = false;
    }

    public void MovementRedirection()
    {

        float difference = (float)cameraScript.GetType().GetMethod("getYaw").Invoke(cameraScript, null) - transform.eulerAngles.y;

        if (difference == 180)
        {
            playerRigidbody.linearVelocity = new Vector3(-playerRigidbody.linearVelocity.x, playerRigidbody.linearVelocity.y, -playerRigidbody.linearVelocity.z);
        }
        if (difference == 90)
        {
            playerRigidbody.linearVelocity = new Vector3(playerRigidbody.linearVelocity.z, playerRigidbody.linearVelocity.y, -playerRigidbody.linearVelocity.x);
        }
        if (difference == -90)
        {
            playerRigidbody.linearVelocity = new Vector3(-playerRigidbody.linearVelocity.z, playerRigidbody.linearVelocity.y, playerRigidbody.linearVelocity.x);
        }
    }
}
