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
    public static UnityAction OnPickaxeChange;
    public static UnityAction OnObjectMined;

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

    private GameObject _objectToHit;
    private UnityEngine.Vector3 _objectHitPos;

    private float _playerHeight;
    private float _playerRadius;

    private Vector3 _playerScale;
    private Vector3 _playerCrouchScale = new Vector3(1f, .6f, 1f);

    private Rigidbody _rbody;
    private CapsuleCollider _playerCollider;
    private Player _player;

    private Vector2 _movementInput;
    private Vector2 _mouseInput;

    [Header("Reach")]
    //Position in which player reach ray hit a mineable object's collider
    [SerializeField] private Vector3 _reachMineableHitPos;

    [Header("Body")]
    [SerializeField] private GameObject _body;
    [SerializeField] private GameObject _leftHand;
    [SerializeField] private GameObject _rightHand;
    [SerializeField] private GameObject _head;

    [Header("Camera")]
    [SerializeField] private float _sensitivity = 20f;
    [SerializeField] private float _xRotation = 0f;
    [SerializeField] private GameObject _view;
    [SerializeField] private Camera _camera;

    public Vector3 HitPosition { get { return _objectHitPos; } }

    private void Awake()
    {
        _rbody = GetComponent<Rigidbody>();
        _playerCollider = _body.GetComponent<CapsuleCollider>();
        _player = GetComponent<Player>();
        Controls = new PlayerActions();

        Controls.Gameplay.Enable();

        Controls.Gameplay.Movement.performed += ctx => _movementInput = ctx.ReadValue<Vector2>();
        Controls.Gameplay.Movement.canceled += cts => _movementInput = Vector2.zero;

        Controls.Gameplay.Sprint.performed += ctx => StartSprinting();
        Controls.Gameplay.Sprint.canceled += ctx => StopSprinting();

        Controls.Gameplay.Jump.performed += ctx => Jump();

        Controls.Gameplay.Crouch.performed += ctx => ToggleCrouch();

        Controls.Gameplay.MouseMovement.performed += ctx => _mouseInput = ctx.ReadValue<Vector2>();

        Controls.Gameplay.Mine.performed += ctx => SwingPickaxe();

        Controls.Gameplay.Pickup.performed += ctx => TryPickingUpItem();

        Controls.Gameplay.Inventory.performed += ctx => OnInventoryToggle?.Invoke();
        Controls.Gameplay.Debug.performed += ctx => OnDebugToggle?.Invoke();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        _playerScale = _body.transform.localScale;
        _playerHeight = _playerCollider.height;
        _playerRadius = _playerCollider.radius;

        OnObjectMined += ObjectMined;
    }

    private void Update()
    {
        if (_player.IsCrouching)
            CanStandUp();
        CameraFollow();
        PlayerReach();
    }

    private void FixedUpdate()
    {
        if (_player.CanMove)
            Move();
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
        _player.SelectedObject = Physics.Raycast(originRay, _camera.transform.forward, out RaycastHit hit, raycastLength) ? hit.collider.gameObject : null;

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
        _player.SelectedObject.GetComponent<MineableObject>().IsMineable(_player.Pickaxe.Tier);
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

    private void TryPickingUpItem()
    {
        if (!_player.IsGrounded || !_player.SelectedObject) return;

        if (!_player.SelectedObject.TryGetComponent<Item>(out Item item)) return;

        if (item.IsPickable && _player.CanPickUpItem(item.Weight))
        {
            _player.AddItemToInventory(item);
            OnItemPickup?.Invoke();
            Destroy(item.gameObject);
        }
        else
            Debug.Log($"Can't pick up {item.gameObject.name}!");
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
        if (_player.SelectedObject && _player.IsSelectedObjectMineable())
        {
            _objectHitPos = _reachMineableHitPos;
            _objectToHit = _player.SelectedObject;
        }

        OnPickaxeHit?.Invoke();

        var mineable = _objectToHit.GetComponent<MineableObject>();
        mineable.Mine(_player.Pickaxe.Damage + _player.Strength, _player.transform.position, _objectHitPos);
        StartCoroutine(mineable.ImpactParticles());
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

    private void CameraFollow()
    {
        _view.transform.position = _head.transform.position;

        if (_mouseInput.magnitude < .1f) return;

        float cameraX = _mouseInput.x * Time.deltaTime * _sensitivity;
        float cameraY = _mouseInput.y * Time.deltaTime * _sensitivity;

        _xRotation -= cameraY;
        _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);

        _view.transform.localRotation = Quaternion.Euler(_xRotation, 0, 0);
        transform.Rotate(Vector3.up * cameraX);
    }

    private void Move()
    {
        if (_movementInput.magnitude < .1f) _player.IsMoving = false;
        if (_player.ChangingPositionInProgress || _movementInput.magnitude < .1f) return;

        _player.IsMoving = true;

        Vector3 move = Vector3.ClampMagnitude(new Vector3(_movementInput.x, 0, _movementInput.y), 1f);
        move *= _player.IsCrouching ? _player.CrouchMultiplier : 1f;
        move *= _player.IsSprinting ? _player.SprintMultiplier : 1f;

        Vector3 targetVelocity = transform.rotation * move * _player.MovementSpeed;

        Vector3 velocity = _rbody.linearVelocity;
        Vector3 currentHorizontal = new Vector3(velocity.x, 0, velocity.z);

        float control = _player.IsGrounded ? 1f : 0.3f;
        bool hasInput = _movementInput.sqrMagnitude > 0.01f;
        float rate = hasInput ? _player.MovementAcceleration : _player.MovementDeceleration;

        Vector3 newHorizontal = Vector3.MoveTowards(
            currentHorizontal, targetVelocity, rate * control * Time.fixedDeltaTime);

        velocity.x = newHorizontal.x;
        velocity.z = newHorizontal.z;
        _rbody.linearVelocity = velocity;
    }

    private void Jump()
    {
        if (!_player.CanJump || !_player.IsGrounded || _player.Stamina < _player.JumpStaminaLoss) return;

        Vector3 velocity = _rbody.linearVelocity;
        velocity.y = 0;
        _rbody.linearVelocity = velocity;

        Vector3 horizontal = new Vector3(_movementInput.x, 0, _movementInput.y);
        horizontal *= _player.IsCrouching ? _player.CrouchMultiplier : 1;
        horizontal *= _player.IsSprinting ? _player.SprintMultiplier : 1;

        Vector3 jumpForce = transform.rotation * horizontal * _player.JumpHorizontalForce;
        jumpForce.y = _player.JumpForce;

        _rbody.AddForce(jumpForce, ForceMode.Impulse);
        _player.ReduceStamina(_player.JumpStaminaLoss);
    }


    #region  Sprint
    private void StartSprinting()
    {
        if (_player.CanSprint)
            StartCoroutine(Sprint());
    }

    private void StopSprinting()
    {
        if (_player.IsSprinting)
            _player.IsSprinting = false;
    }

    private IEnumerator Sprint()
    {
        _player.IsSprinting = true;
        while (_player.IsSprinting && _player.CanSprint)
        {
            if (_player.IsGrounded)
                _player.ReduceStamina(_player.SprintStaminaLoss * Time.deltaTime);
            yield return new WaitForEndOfFrame();
        }
        _player.IsSprinting = false;
    }
    #endregion


    #region Crouch
    private void ToggleCrouch()
    {
        if (_player.IsCrouching)
            StopCrouching();
        else
            StartCrouching();
    }

    private void StartCrouching()
    {
        if (!_player.ChangingPositionInProgress)
            StartCoroutine(Crouch());
    }

    private IEnumerator Crouch()
    {
        _player.ChangingPositionInProgress = true;
        while (_body.transform.localScale.y - _playerCrouchScale.y >= .05f)
        {
            _body.transform.localScale = new Vector3(_body.transform.localScale.x, _body.transform.localScale.y - Time.deltaTime * _player.ChangePositionSpeed, _body.transform.localScale.z);

            yield return new WaitForEndOfFrame();
        }

        _body.transform.localScale = _playerCrouchScale;
        _player.IsCrouching = true;
        _player.ChangingPositionInProgress = false;
    }

    private void StopCrouching()
    {
        if (!_player.ChangingPositionInProgress && _player.CanStand)
            StartCoroutine(StandUp());
    }

    private IEnumerator StandUp()
    {
        _player.ChangingPositionInProgress = true;
        while (_playerScale.y - _body.transform.localScale.y >= .05f)
        {
            _body.transform.localScale = new Vector3(_body.transform.localScale.x, _body.transform.localScale.y + Time.deltaTime * _player.ChangePositionSpeed, _body.transform.localScale.z);

            yield return new WaitForEndOfFrame();
        }

        _body.transform.localScale = _playerScale;
        _player.IsCrouching = false;
        _player.ChangingPositionInProgress = false;
    }

    private void CanStandUp()
    {
        float raycastLength = _playerHeight / 2 + .1f;
        float originRayY = transform.position.y + _playerCollider.height / 2 * _playerCrouchScale.y;
        float destinationRayY = transform.position.y + raycastLength;

        Vector3 origin = new Vector3(transform.position.x, originRayY, transform.position.z);
        Vector3 destination = new Vector3(transform.position.x, destinationRayY, transform.position.z);

        _player.CanStand = !Physics.Raycast(origin, Vector3.up, out RaycastHit hit2, raycastLength);

        Color rayColor;
        if (!_player.CanStand)
            rayColor = Color.red;
        else
            rayColor = Color.green;
        Debug.DrawRay(origin, Vector3.up * Vector3.Distance(origin, destination), rayColor);
    }
    #endregion
}
