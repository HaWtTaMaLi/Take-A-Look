using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    //static ref
    public static PlayerManager Instance;

    [Header("Referances")]
    [SerializeField] private InputManager _inputManager;
    [SerializeField] private CharacterController playerController;
    [SerializeField] private Transform cameraPosition;

    [Header("Speed")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float crouchSpeed = 1.5f;
    [SerializeField] private float rotateSpeed = 0.5f;
    [SerializeField] private float playerCurrSpeed;

    [Header("Look")]
    [SerializeField] private float lookRotation = 30f;
    [SerializeField] private float lookSensitivity = 0.2f;
    [SerializeField] private float lookAngle;

    [Header("Forces")]
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpForece = 4;
    private float velocity;

    [Header("Movement")]
    public Vector2 currentMovement;
    public Vector2 currentDirection;

    [Header("Bools")]
    [SerializeField] private bool isRunning;
    //[SerializeField] private bool isJumping;
    //[SerializeField] private bool isJumpRequested;

    //remove serialized field if you want to access it in another script and make it public and static

    private void Awake()
    {
        // if the instance is null and its this insance
        if (Instance == null && Instance == this)
        {
            //destroy the game object
            Destroy(gameObject);
            return;
        }

        //instance is now this
        Instance = this;

        //set the players current speed
        playerCurrSpeed = walkSpeed;

        //get player controller
        playerController = GetComponent<CharacterController>();

        //lock to center and make invisible
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    //Subscribe
    public void OnEnable()
    {
        _inputManager.OnMoved += HandleMove;
        _inputManager.OnLooked += HandleLook;
    }
    //Unsubscribe
    public void OnDisable()
    {
        _inputManager.OnMoved -= HandleMove;
        _inputManager.OnLooked -= HandleLook;
    }

    public void Update()
    {
        //make movement a vector3
        Vector3 playerMovement = 
            (transform.right * currentMovement.x + transform.forward * currentMovement.y) 
            * playerCurrSpeed * Time.deltaTime;

        Vector2 mouseDelta = new Vector2(Mouse.current.delta.x.ReadValue(), Mouse.current.delta.y.ReadValue());

        //if the player is grounded
        if (playerController.isGrounded == true)
        {
            //do gounded stuff
        }
        //if player is not grounded
        else
        {
            //Gravity
            velocity = velocity + (gravity * Time.deltaTime);
        }

        //allpy gravity to the y axis
        playerMovement.y = velocity * Time.deltaTime;

        //look rotation y
        HandleLook(mouseDelta);

        //look rotation x
        transform.Rotate(0, mouseDelta.x * rotateSpeed, 0);

        //set movement to the vector3
        playerController.Move(playerMovement);
    }

    public void HandleMove(Vector2 movement)
    {
        //set the current movement to movement
        currentMovement = movement;
    }

    public void HandleLook(Vector2 lookDirection)
    {
        
        lookAngle = -lookDirection.y * lookSensitivity;
        //clamp not working
        lookAngle = Mathf.Clamp(lookAngle, -lookRotation, lookRotation);

        //look rotation y
        cameraPosition.Rotate(lookAngle, 0, 0);
    }
}
