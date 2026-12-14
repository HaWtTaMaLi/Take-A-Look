using UnityEngine;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class PlayerInteractor : MonoBehaviour
{
    //referances
    public static PlayerInteractor Instance;
    public InputManager _inputManager;
    public Transform playerCamera;
    public LayerMask interactableLayer;

    //
    public float interactionDistance = 5f;
    public static IInteractabe currentInteractable;

    //Subscribe
    public void OnEnable() => _inputManager.OnInteracted += Interact;
    //UnSubscribe
    public void OnDisable() => _inputManager.OnInteracted -= Interact;

    public void Awake()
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
    }

    public void Interact()
    {
        currentInteractable?.Interact();
    }

    public void FixedUpdate()
    {
        Ray ray = new Ray(playerCamera.position, playerCamera.forward);

        //check for object in range and on interactable layer
        if(Physics.Raycast(ray, out RaycastHit hit, interactionDistance, interactableLayer))
        {
            //check if the hit object has an IInteracable componant
            if(hit.collider.TryGetComponent<IInteractabe>(out var interactable))
            {
                //the current interactables method "InRange" will be triggered
                interactable.InRange();

                //set the interactable to the current interactable
                currentInteractable = interactable;

                //Debug
                Debug.Log("Interactable: " + interactable);
            }
        }
        //if we are not in range
        else
        {
            //the current interactables method "OutOfRange" will be triggered
            currentInteractable.OutOfRange();
        }
    }
}