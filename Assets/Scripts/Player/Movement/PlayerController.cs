using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class PlayerController : MonoBehaviour
{
    #region Actions
    public static UnityAction OnPickaxeSwing;
    public static UnityAction OnSwingTimeChanged;
    public static UnityAction OnPickaxeHit;
    public static UnityAction OnPickaxeSwingEnd;
    public static UnityAction OnObjectMined;

    public static UnityAction OnPickaxeChange;

    public static UnityAction OnMineableObjectSelected;
    public static UnityAction OnPickableObjectSelected;
    public static UnityAction OnItemPickup;
    public static UnityAction OnObjectInteract;

    public static UnityAction OnPlayerHealthLost;
    public static UnityAction OnPlayerStaminaLost;
    public static UnityAction OnPlayerHealthRestored;
    public static UnityAction OnPlayerStaminaRestored;

    public static UnityAction OnInventoryToggle;
    public static UnityAction OnDebugToggle;
    #endregion

    public PlayerActions Controls { get; private set; }

    [Header("Object to be hit")]
    [SerializeField] private GameObject _objectToHit;
    private Vector3 _objectHitPos;

    private Player _player;
    private PlayerMovement _playerMovement;

    [Header("Reach")]
    [SerializeField] private Camera _camera;
    [SerializeField] private Vector3 _reachMineableHitPos;

    [Header("Body")]
    [SerializeField] private GameObject _body;
    [SerializeField] private GameObject _leftHand;
    [SerializeField] private GameObject _rightHand;

    public GameObject ObjectToHit { get { return _objectToHit; } }
    public Vector3 HitPosition { get { return _objectHitPos; } }

    private void Awake()
    {
        _player = GetComponent<Player>();
        _playerMovement = GetComponent<PlayerMovement>();
        Controls = new PlayerActions();

        Controls.Gameplay.Enable();

        Controls.Gameplay.Mine.performed += ctx => SwingPickaxe();

        Controls.Gameplay.Interact.performed += ctx => PlayerInteraction(InteractionType.TAP);
        Controls.Gameplay.HoldInteract.performed += ctx => PlayerInteraction(InteractionType.HOLD);

        Controls.Gameplay.Inventory.performed += ctx => OnInventoryToggle?.Invoke();

        Controls.Gameplay.Sprint.performed += ctx => _playerMovement.StartSprinting();
        Controls.Gameplay.Sprint.canceled += ctx => _playerMovement.StopSprinting();

        Controls.Gameplay.Jump.performed += ctx => _playerMovement.Jump();

        Controls.Gameplay.Crouch.performed += ctx => _playerMovement.ToggleCrouch();

        Controls.Gameplay.Movement.performed += ctx => _playerMovement.MovementInput = ctx.ReadValue<Vector2>();
        Controls.Gameplay.Movement.canceled += cts => _playerMovement.MovementInput = Vector2.zero;

        Controls.Gameplay.MouseMovement.performed += ctx => _playerMovement.MouseInput = ctx.ReadValue<Vector2>();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        OnObjectMined += ObjectMined;
    }

    private void Update()
    {
        PlayerReach();
    }

    private void OnCollisionStay(Collision other)
    {
        int layer = other.gameObject.layer;

        if (_player.WalkableLayerMask == (_player.WalkableLayerMask | (1 << layer)))
        {
            _player.IsGrounded = true;
            _player.CanJump = true;
        }
    }

    private void OnCollisionExit(Collision other)
    {
        int layer = other.gameObject.layer;

        if (_player.WalkableLayerMask == (_player.WalkableLayerMask | (1 << layer)))
        {
            _player.IsGrounded = false;
            _player.CanJump = false;
        }
    }

    private void PlayerReach()
    {
        float raycastLength = _player.Reach;
        Vector3 originRay = _camera.transform.position;

        Color rayColor = Color.red;
        _player.SelectedObject = null;
        _player.SelectedObject = Physics.Raycast(originRay, _camera.transform.forward, out RaycastHit hit, raycastLength) ? hit.collider.transform.parent.gameObject : null;

        if (_player.SelectedObject && _player.IsSelectedObjectMineable())
        {
            MineableSelected(hit);
            rayColor = Color.green;
        }
        else if (_player.SelectedObject && _player.IsSelectedObjectPickable())
        {
            PickableSelected();
            rayColor = Color.green;
        }

        Debug.DrawRay(originRay, _camera.transform.forward * raycastLength, rayColor);
    }

    private void MineableSelected(RaycastHit hit)
    {
        _reachMineableHitPos = hit.point;
        _player.SelectedObject.GetComponent<MineableObject>().SetIsMineable(_player.Pickaxe.Tier);
        OnMineableObjectSelected?.Invoke();
    }

    private void PickableSelected()
    {
        StartCoroutine(ItemOutline(_player.SelectedObject));
        OnPickableObjectSelected?.Invoke();
    }

    private IEnumerator ItemOutline(GameObject item)
    {
        Outline outline = item.GetComponent<Outline>();
        outline.enabled = true;
        yield return new WaitUntil(() => _player.SelectedObject != item);

        if (item)
            outline.enabled = false;
    }

    private void PlayerInteraction(InteractionType interactionType)
    {
        if (!_player.IsGrounded || !_player.SelectedObject) return;

        if (_player.SelectedObject.TryGetComponent<Interactable>(out Interactable interactable))
        {
            TryInteractingWithObject(interactable, interactionType);
            return;
        }

        if (_player.SelectedObject.TryGetComponent<Item>(out Item item))
        {
            TryPickingUpItem(item, interactionType);
            return;
        }

        Logger.Log(LogType.WRONG_INTERACTION_TARGET_WARNING, _player.SelectedObject.name);
    }

    private void TryPickingUpItem(Item item, InteractionType interactionType)
    {
        if (!item.IsPickable)
        {
            Logger.Log(LogType.ITEM_PICKUP_INABILITY, item.name);
            return;
        }

        if (item.RequireHoldInteraction && interactionType != InteractionType.HOLD)
        {
            Logger.Log(LogType.ITEM_PICKUP_HOLD_INTERACTION_WARNING, item.name);
            return;
        }

        _player.AddItemToInventory(item);
        OnItemPickup?.Invoke();

        Destroy(item.gameObject);
    }

    private void TryInteractingWithObject(Interactable interactable, InteractionType interactionType)
    {
        if (!interactable.CanInteract())
        {
            Logger.Log(LogType.ITEM_INTERACTION_INABILITY, interactable.name);
            return;
        }

        if (interactable.RequireHoldInteraction && interactionType != InteractionType.HOLD)
        {
            Logger.Log(LogType.ITEM_INTERACTION_HOLD_INTERACTION_WARNING, interactable.name);
            return;
        }

        _player.InteractWithObject(interactable);
        OnObjectInteract?.Invoke();
    }

    private void SwingPickaxe()
    {
        if (!_player.CanSwing || _player.Stamina < _player.SwingStaminaLoss) return;

        _player.CanSwing = false;
        _player.IsSwinging = true;
        _player.ReduceStamina(_player.SwingStaminaLoss);

        OnPickaxeSwing?.Invoke();

        if (!_player.SelectedObject || !_player.IsSelectedObjectMineable())
        {
            _player.Pickaxe.SwingPickaxe(false);
            return;
        }

        _objectToHit = _player.SelectedObject;
        _objectHitPos = _reachMineableHitPos;
        _player.Pickaxe.SwingPickaxe(true);
    }

    public void PickaxeHit()
    {
        if (_player.SelectedObject && _player.SelectedObject.CompareTag(Tags.MINEABLE_TAG))
        {
            _objectHitPos = _reachMineableHitPos;
            _objectToHit = _player.SelectedObject;
        }

        var mineable = _objectToHit.GetComponent<MineableObject>();

        Logger.Log(LogType.PICKAXE_HIT, mineable.name);
        OnPickaxeHit?.Invoke();

        bool isCritical = Random.Range(0f, 1f) < _player.CriticalChance;
        float damage = _player.Pickaxe.Damage + _player.Strength;
        float damageToBeDealt = isCritical ? damage * _player.CriticalMultiplier : damage;

        Logger.Log(LogType.ATTEMPT_TO_DEAL_DAMAGE, mineable.name, damageToBeDealt.ToString(), isCritical ? " critical" : "");
        mineable.Mine(damageToBeDealt, _player.transform.position, _objectHitPos);

        // TODO: Fix this shit. It doesn't crash the game but logs a shit ton of "errors"
        //StartCoroutine(mineable.InstantiateImpactParticles(result));

        StartCoroutine(mineable.InstantiateDebrisParticles());
        // TODO: flying numbers
    }

    public void PickaxeSwingEnd()
    {
        _player.IsSwinging = false;
        OnPickaxeSwingEnd?.Invoke();
    }

    public void ObjectMined()
    {
        _player.AddMinedObjectToTracker();
    }
}
