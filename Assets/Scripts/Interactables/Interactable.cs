using System;
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    [SerializeField] protected string displayName;
    [SerializeField] protected bool shouldDisplayTargetInfo;

    [Space]
    [SerializeField] protected ObjectRequirement[] objectsRequiredToInteract;

    [Space]
    [SerializeField] protected bool requireHoldInteraction;

    [Space]
    [SerializeField] protected bool isInteractable;
    [SerializeField] protected bool canInteractOnce;
    [SerializeField] protected bool alreadyInteracted;

    [Space]
    [SerializeField] protected bool interactionInProgress = false;

    public bool RequireHoldInteraction { get { return requireHoldInteraction; } }
    public bool IsInteractable { get { return isInteractable; } }
    public bool CanInteractOnce { get { return canInteractOnce; } }
    public bool AlreadyInteracted { get { return alreadyInteracted; } }
    public string Name { get { return displayName; } }
    public bool ShouldDisplayTargetInfo { get { return shouldDisplayTargetInfo; } }
    public bool InteractionInProgress { get { return interactionInProgress; } }

    [Space]
    [SerializeField] protected Collider interactCollider;

    protected Player player;

    protected Animator animator;

    protected void Awake()
    {
        player = FindObjectOfType<Player>();
        animator = GetComponent<Animator>();
    }

    public abstract void Interact();

    public void Setup()
    {
        alreadyInteracted = false;
    }

    public bool CanInteract() => IsInteractable && (!CanInteractOnce || (CanInteractOnce && !AlreadyInteracted)) && PlayerHasRequiredObjects();

    private bool PlayerHasRequiredObjects()
    {
        bool hasRequiredObject = true;

        if (objectsRequiredToInteract.Length > 0)
        {
            Array.ForEach(objectsRequiredToInteract, (requirement) =>
            {
                if (!player.HasInInventory((int)requirement.itemId, requirement.amount))
                {
                    hasRequiredObject = false;
                    return;
                }
            });
        }

        return hasRequiredObject;
    }

    public void ToggleDisplayTargetInfo()
    {
        shouldDisplayTargetInfo = !shouldDisplayTargetInfo;
    }
}
