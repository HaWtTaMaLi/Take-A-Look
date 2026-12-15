using UnityEngine;
using System.Collections;

public class DoorInteraction : MonoBehaviour, IInteractabe
{
    //
    public float rotationAmount = 90f; //add -90 to the door you want going in the other direction
    public float rotationSpeed = 1f;
    public float forwardDirection = 0f;

    //bools
    public bool IsInteractable() => isInteractable;
    public bool isInteractable = false;

    public bool isOpen = false;
    public bool isRotating = true;

    private Vector3 startRotation;
    private Vector3 forward;

    public Coroutine AnimationCoroutine;

    //
    public void Awake()
    {
        startRotation = transform.rotation.eulerAngles;
        forward = transform.forward;
    }

    public IEnumerator DoRotationOpen(float forwardAmount)
    {
        Quaternion startRotation = transform.rotation;
        Quaternion endRotation;

        
        if (forwardAmount >= forwardDirection)
        {
            endRotation = Quaternion.Euler(new Vector3(0, startRotation.y - rotationAmount, 0));
        }
        else
        {
            endRotation = Quaternion.Euler(new Vector3(0, startRotation.y + rotationAmount, 0));
        }

        isOpen = true;

        float time = 0;
        while (time < 1)
        {
            transform.rotation = Quaternion.Slerp(startRotation, endRotation, time);
            yield return null;
            time += Time.deltaTime * rotationSpeed;
        }
    }

    public IEnumerator DoRotationClose()
    {
        Quaternion StartRotation = transform.rotation;
        Quaternion endRotation = Quaternion.Euler(startRotation);

        isOpen = false;

        float time = 0;
        while (time < 1)
        {
            transform.rotation = Quaternion.Slerp(StartRotation, endRotation, time);
            yield return null;
            time += Time.deltaTime * rotationSpeed;
        }
    }

    public void Open(Vector3 UserPosition)
    {
        if (!isOpen)
        {
            if (AnimationCoroutine != null)
            {
                StopCoroutine(AnimationCoroutine);
            }

            if (isRotating)
            {
                float dot = Vector3.Dot(forward, (UserPosition - transform.position).normalized);
                AnimationCoroutine = StartCoroutine(DoRotationOpen(dot));
                
                //Debug
                Debug.Log($"Dot: {dot.ToString("N3")}");
            }
        }
    }

    public void Close()
    {
        if (isOpen)
        {
            if (AnimationCoroutine != null)
            {
                StopCoroutine(AnimationCoroutine);
            }

            if (isRotating)
            {
                AnimationCoroutine = StartCoroutine(DoRotationClose());
            }
        }
    }

    public void ToggleDoor()
    {
        if (isOpen)
        {
            Close();
        }
        else
        {
            Open(transform.position);
        }
    }

    public void Interact()
    {
        if (IsInteractable())
        {
            ToggleDoor();
        }
        else
        {
            Debug.Log("Can't Interact");
        }
    }

    public void InRange()
    {
        isInteractable = true;
    }

    public void OutOfRange()
    {
        isInteractable = false;
    }
}
