using System;
using UnityEngine;
using UnityEngine.InputSystem;

//Create asset in menu
[CreateAssetMenu(fileName = "InputManager", menuName = "Input/InputManager")]

public class InputManager : ScriptableObject, InputSystem.IPlayerActions
{
    //referances 
    public static InputManager Instance;
    public InputSystem _inputSystem;

    //events
    public event Action OnInteracted;

    public event Action<Vector2> OnMoved;
    public event Action<Vector2> OnLooked;

    //subscibe to events in other methods like: _inputManager.OnMoved += MoveMethod;
    //note: you dont need to add MoveMethod(); like this, but you do have to unSubscribe
    //OnEnable += subscribe, OnDisable -= unsubscribe

    //Constant checks, values that are constantly changed
    public Vector2 Movement => _inputSystem.Player.Move.ReadValue<Vector2>();
    public Vector2 Direction => _inputSystem.Player.Look.ReadValue<Vector2>();

    public void OnEnable() => EnsureGameInputWasCreated();
    public void OnDisable() => DisablePlayerInput();

    //Actions
    public void OnInteract(InputAction.CallbackContext context)
    {
        //if the phase of the context is performed
        if (context.phase == InputActionPhase.Performed)
        {
            //interact
            OnInteracted?.Invoke();

            //Debug
            Debug.Log("InputManager - Invokiang Interaction");
        }
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        OnLooked?.Invoke(context.ReadValue<Vector2>());

        //Debug
        Debug.Log("InputManager - Invok Looking");
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        OnMoved?.Invoke(context.ReadValue<Vector2>());

        //Debug
        Debug.Log("InputManager - Invoking Movement");
    }

    //Make sure the InputSystem is created
    public void EnsureGameInputWasCreated()
    {
        //if the input system is already created 
        if (_inputSystem != null) return; //return, do nothing

        //else
        //create a new input system
        _inputSystem = new InputSystem();

        //get the player input system 
        _inputSystem.Player.SetCallbacks(instance: this);

        //enable the player input system
        _inputSystem.Player.Enable();

        //load rebinds if they exist
    }

    //player inputs

    //enable and disable inputs
    public void EnablePlayerInput()
    {
        //Make sure the InputSystem is created
        EnsureGameInputWasCreated();

        //we dont need _inputSystem.Player.Enable(); its already in the method
    }
    //disable the player inputs
    public void DisablePlayerInput() => _inputSystem.Player.Disable();

    //ui inputs

    //this method ensures player input is not enabled but UI is
    public void EnableUIInputOnly()
    {
        //Make sure the InputSystem is created
        EnsureGameInputWasCreated();

        //disable player input
        _inputSystem.Player.Disable();
        
        //enable UI input
        _inputSystem.UI.Enable();
    }
    //this method ensures both player and UI is enabled
    public void EnableUIInput()
    {
        //Make sure the InputSystem is created
        EnsureGameInputWasCreated();

        //enable UI input
        _inputSystem.UI.Enable();
    }
    //disable the ui inputs
    public void DisableUIInput() => _inputSystem.UI.Disable();
}