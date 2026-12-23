using System.Collections;
using UnityEngine;

public class DoorInteractable : Interactable
{
    private const float ROTATION_AMOUNT = 90;

    [SerializeField] private GameObject _doorBody;

    [SerializeField] private bool _isOpen;

    [SerializeField] private float _rotateSpeed;

    private Vector3 _rotation;
    private Vector3 _forward;

    public bool IsOpen { get { return _isOpen; } }

    private void Start()
    {
        _rotation = _doorBody.transform.rotation.eulerAngles;
        _forward = _doorBody.transform.forward;
    }

    public override void Interact()
    {
        isInteractable = false;
        interactionInProgress = true;

        if (_isOpen)
        {
            StartCoroutine(Close());
        }
        else
        {
            float dot = Vector3.Dot(_forward, (player.transform.position - _doorBody.transform.position).normalized);
            StartCoroutine(Open(dot));
        }

        alreadyInteracted = true;
    }

    private IEnumerator Open(float forwardAmount)
    {
        Quaternion startRotation = _doorBody.transform.rotation;
        Quaternion endRotation;

        if (forwardAmount >= 0)
        {
            endRotation = Quaternion.Euler(new Vector3(0, _rotation.y - ROTATION_AMOUNT, 0));
        }
        else
        {
            endRotation = Quaternion.Euler(new Vector3(0, _rotation.y + ROTATION_AMOUNT, 0));
        }

        _isOpen = true;

        float time = 0f;
        while (time < 1)
        {
            _doorBody.transform.rotation = Quaternion.Slerp(startRotation, endRotation, time);
            yield return null;
            time += Time.deltaTime * _rotateSpeed;
        }

        isInteractable = !canInteractOnce;
        interactionInProgress = false;
    }

    private IEnumerator Close()
    {
        Quaternion startRotation = _doorBody.transform.rotation;
        Quaternion endRotation = Quaternion.Euler(_rotation);

        _isOpen = false;

        float time = 0f;
        while (time < 1)
        {
            _doorBody.transform.rotation = Quaternion.Slerp(startRotation, endRotation, time);
            yield return null;
            time += Time.deltaTime * _rotateSpeed;
        }

        interactionInProgress = false;
    }
}
