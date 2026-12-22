using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorLever : Interactable
{
    private const string PULL_LEVER = "pullLever";

    [SerializeField] private OpenDoorInteractable _door;

    public override void Interact()
    {
        if (_door == null || _door.InteractionInProgress) return;

        PullLever();
        _door.Interact();
        isInteractable = !canInteractOnce;

        alreadyInteracted = true;
    }

    private void PullLever()
    {
        animator.SetBool(PULL_LEVER, !_door.IsOpen);
    }
}
