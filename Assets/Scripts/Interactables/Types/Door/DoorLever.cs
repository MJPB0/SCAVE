using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorLever : Interactable
{
    private const string LEVER_DOWN = "leverDown";
    private const string LEVER_UP = "leverUp";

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
        if (animator.GetBool(LEVER_DOWN))
        {
            animator.SetBool(LEVER_UP, true);
            animator.SetBool(LEVER_DOWN, false);
        }
        else
        {
            animator.SetBool(LEVER_UP, false);
            animator.SetBool(LEVER_DOWN, true);
        }
    }
}
