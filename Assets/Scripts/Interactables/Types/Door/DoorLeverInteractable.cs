using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorLeverInteractable : Interactable
{
    private const string LEVER_DOWN = "leverDown";
    private const string LEVER_UP = "leverUp";

    [SerializeField] private Interactable _interactable;

    public override void Interact()
    {
        if (_interactable == null || _interactable.InteractionInProgress) return;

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

    private void PullLever()
    {
        _interactable.Interact();
        isInteractable = !canInteractOnce;

        alreadyInteracted = true;
    }
}
