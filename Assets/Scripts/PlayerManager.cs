using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    //static ref
    public static PlayerManager Instance;

    [Header("Referances")]
    [SerializeField] private InputManager _inputManager;
    [SerializeField] private CharacterController playerController;

    [Header("Speed")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float crouchSpeed = 1.5f;
    [SerializeField] private float rotateSpeed = 0.5f;
    [SerializeField] private float playerCurrSpeed;

    [Header("Look")]
    [SerializeField] private float maxLookRotation = 90f;
    [SerializeField] private float minLookRotation = -90f;

    [Header("Forces")]
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpForece = 4;
    private float velocity;

    [Header("Movement")]
    public Vector2 currentMovement;
    public Vector2 currentDirection;

    [Header("Bools")]
    [SerializeField] private bool isRunning;
    [SerializeField] private bool isJumping;
    [SerializeField] private bool isJumpRequested;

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
    }

    //Subscrib
    public void OnEnable()
    {
        _inputManager.OnMoved += HandleMove;
        _inputManager.OnLooked += HandleLook;
    }
    //Unsubscrib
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

        if(playerController.isGrounded == true)
        {
            isJumping = false;
        }
        else
        {
            velocity = velocity + (gravity * Time.deltaTime);
        }

        playerMovement.y = velocity * Time.deltaTime;

        //set movement to the vector3
        playerController.Move(playerMovement);

        //look direction 
        transform.Rotate(0, currentDirection.x * rotateSpeed, 0);
    }

    public void HandleMove(Vector2 movement)
    {
        //set the current movement to movement
        currentMovement = movement;
    }

    public void HandleLook(Vector2 lookDirection)
    {
        //set the current direction to look direction
        currentDirection = lookDirection;
    }
}
