using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEngine.UI.Image;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody _rbody;
    [SerializeField] private GameObject _body;
    private CapsuleCollider _playerCollider;

    private Player _player;

    private Vector2 _movementInput;
    private Vector2 _mouseInput;

    private float _playerHeight;
    private float _playerRadius;

    private Vector3 _playerScale;
    private Vector3 _playerCrouchScale = new Vector3(1f, .6f, 1f);

    private RaycastHit _slopeHit;
    private Vector3 _moveDirection;

    [Header("Camera")]
    [SerializeField] private float _sensitivity = 20f;
    [SerializeField] private float _xRotation = 0f;
    [SerializeField] private GameObject _view;
    [SerializeField] private Camera _camera;

    [Header("Body")]
    [SerializeField] private GameObject _head;

    public Vector2 MovementInput { get { return _movementInput; } set { _movementInput = value; } }
    public Vector2 MouseInput { get { return _mouseInput; } set { _mouseInput = value; } }

    private void Awake()
    {
        _player = GetComponent<Player>();
        _rbody = GetComponent<Rigidbody>();
        _playerCollider = _body.GetComponent<CapsuleCollider>();
    }

    private void Start()
    {
        UpdatePlayerHeight();
    }


    private void Update()
    {
        if (_player.IsCrouching)
            CanStandUp();
    }

    private void FixedUpdate()
    {
        CameraFollow();

        if (_player.CanMove)
            Move();
    }

    private void UpdatePlayerHeight()
    {
        _playerScale = _body.transform.localScale;
        _playerHeight = _playerCollider.height;
        _playerRadius = _playerCollider.radius;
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

    public void Move()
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

    public void Jump()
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
    public void StartSprinting()
    {
        if (_player.CanSprint)
            StartCoroutine(Sprint());
    }

    public void StopSprinting()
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
    public void ToggleCrouch()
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