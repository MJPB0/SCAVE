using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    private const string ITEM_TARGET_INTERACTION_KEY = "F";
    private const string ITEM_TARGET_INTERACTION_TIP = "Pick up";
    private const string MINEABLE_TARGET_INTERACTION_KEY = "LMB";
    private const string MINEABLE_TARGET_INTERACTION_TIP = "Mine";

    [SerializeField] private Player _player;

    [Header("Sliders")]
    [SerializeField] private Slider _healthSlider;
    [SerializeField] private Slider _staminaSlider;

    [Header("Target")]
    [SerializeField] private Slider _targetHealthSlider;
    [SerializeField] private Text _targetNameText;

    [Space]
    [SerializeField] private Text _targetInteractionTipText;
    [SerializeField] private Text _targetInteractionTipKeyText;
    [SerializeField] private GameObject _targetInteractionTipParent;

    [Header("Progress bars")]
    [SerializeField] private Image _swingTimeProgressBar;

    [Header("Pickaxe")]
    [SerializeField] private Text _pickaxeTier;
    [SerializeField] private Text _pickaxeDamage;
    [SerializeField] private Image _pickaxeIcon;

    [Header("Inventory")]
    [SerializeField] private bool _isInventoryVisible = false;
    [SerializeField] private GameObject _inventoryPanel;
    [SerializeField] private GameObject _pickaxePanel;

    [Space]
    [SerializeField] private Text _ironWeight;
    [SerializeField] private Text _goldWeight;
    [SerializeField] private Text _coalWeight;
    [SerializeField] private Text _emeraldWeight;

    [Space]
    [SerializeField] private Text _scoreValue;

    [Space]
    [SerializeField] private Text _healthValue;
    [SerializeField] private Text _healthRegenerationValue;
    [SerializeField] private Text _staminaValue;
    [SerializeField] private Text _staminaRegenerationValue;
    [SerializeField] private Text _strengthValue;
    [SerializeField] private Text _perksValue;
    [SerializeField] private Text _reachValue;
    [SerializeField] private Text _movementSpeedValue;
    [SerializeField] private Text _jumpForceValue;

    [Header("UnityEngine.Debug")]
    [SerializeField] private bool _showDebug;
    [SerializeField] private Text _selectedObject;
    [SerializeField] private Text _canSwing;
    [SerializeField] private Text _isSwinging;
    [SerializeField] private Text _canStand;
    [SerializeField] private Text _isCrouching;
    [SerializeField] private Text _canSprint;
    [SerializeField] private Text _isSprinting;
    [SerializeField] private Text _canJump;
    [SerializeField] private Text _isGrounded;
    [SerializeField] private Text _canMove;
    [SerializeField] private Text _isMoving;
    [SerializeField] private Text _isChangingPosition;
    [SerializeField] private Text _isRegeneratingHealth;
    [SerializeField] private Text _isRegeneratingStamina;

    private void Start()
    {
        PlayerController.OnPlayerHealthLost += UpdateHealthSlider;
        PlayerController.OnPlayerHealthRestored += UpdateHealthSlider;

        PlayerController.OnPlayerStaminaLost += UpdateStaminaSlider;
        PlayerController.OnPlayerStaminaRestored += UpdateStaminaSlider;

        PlayerController.OnSwingTimeChanged += UpdateSwingTimeProgressBar;

        PlayerController.OnPickaxeChange += UpdatePickaxeInfo;

        PlayerController.OnInventoryToggle += ToggleInventory;

        SlidersSetup();
        UpdateSwingTimeProgressBar();
        UpdateHealthSlider();
        UpdateStaminaSlider();
        UpdateTargetHealthSlider();
    }

    private void Update()
    {
        if (_showDebug)
            PlayerDebug();
        if (_isInventoryVisible)
            UpdatePlayerInfo();
        UpdatePlayerTarget();
    }

    private void ToggleInventory()
    {
        if (_isInventoryVisible)
        {
            _inventoryPanel.SetActive(false);
            _pickaxePanel.SetActive(false);
            _isInventoryVisible = false;
        }
        else
        {
            _inventoryPanel.SetActive(true);
            _pickaxePanel.SetActive(true);
            _isInventoryVisible = true;
        }
    }

    private void PlayerDebug()
    {
        _selectedObject.text = $"selected object: {_player.SelectedObject}";
        _canSwing.text = $"can swing: {_player.CanSwing}";
        _canStand.text = $"can stand: {_player.CanStand}";
        _isCrouching.text = $"is crouching: {_player.IsCrouching}";
        _canSprint.text = $"can sprint: {_player.CanSprint}";
        _isSprinting.text = $"is sprinting: {_player.IsSprinting}";
        _canJump.text = $"can jump: {_player.CanJump}";
        _isGrounded.text = $"is grounded: {_player.IsGrounded}";
        _canMove.text = $"can move: {_player.CanMove}";
        _isMoving.text = $"is moving: {_player.IsMoving}";
        _isChangingPosition.text = $"is changing position: {_player.ChangingPositionInProgress}";
        _isRegeneratingHealth.text = $"is regenerating health: {_player.IsRegeneratingHealth}";
        _isRegeneratingStamina.text = $"is regenerating stamina: {_player.IsRegeneratingStamina}";
    }

    private void UpdatePlayerTarget()
    {
        if (_player.SelectedObject && _player.SelectedObject.TryGetComponent(out Interactable target))
        {
            _targetNameText.text = target.Name;
            _targetNameText.gameObject.SetActive(true);

            UpdateTargetHealthSlider();
            UpdateTargetInteractionTip();
        }
        else
        {
            _targetNameText.gameObject.SetActive(false);
            _targetHealthSlider.gameObject.SetActive(false);
            _targetInteractionTipParent.gameObject.SetActive(false);
        }
    }

    private void UpdatePlayerInfo()
    {
        Dictionary<int, float> inv = _player.Inventory;

        //todo restructure this when game manager is introduced
        _coalWeight.text = $"{(inv.ContainsKey(0) ? inv[0] : 0).ToString("F2")}kg";
        _ironWeight.text = $"{(inv.ContainsKey(1) ? inv[1] : 0).ToString("F2")}kg";
        _goldWeight.text = $"{(inv.ContainsKey(2) ? inv[2] : 0).ToString("F2")}kg";
        _emeraldWeight.text = $"{(inv.ContainsKey(3) ? inv[3] : 0).ToString("F2")}kg";

        _scoreValue.text = _player.CurrentScore.ToString("F2");

        _healthValue.text = $"{_player.BaseHealth} + {_player.MaxHealth - _player.BaseHealth} - {_player.MaxHealth}";
        _healthRegenerationValue.text = $"{_player.BaseHealthRegenerationRate} + {_player.HealthRegenerationRate - _player.BaseHealthRegenerationRate} - {_player.HealthRegenerationRate}";
        _staminaValue.text = $"{_player.BaseStamina} + {_player.MaxStamina - _player.BaseStamina} - {_player.MaxStamina}";
        _staminaRegenerationValue.text = $"{_player.BaseStaminaRegenerationRate} + {_player.StaminaRegenerationRate - _player.BaseStaminaRegenerationRate} - {_player.StaminaRegenerationRate}";
        _strengthValue.text = $"{_player.BaseStrength} + {_player.Strength - _player.BaseStrength} - {_player.Strength}";
        _perksValue.text = $"{_player.BasePerksAmount} + {_player.PerksMaxAmount - _player.BasePerksAmount} - {_player.PerksMaxAmount}";
        _reachValue.text = $"{_player.BaseReach} + {_player.Reach - _player.BaseReach} - {_player.Reach}";
        _movementSpeedValue.text = $"{_player.BaseMovementSpeed} + {_player.MovementSpeed - _player.BaseMovementSpeed} - {_player.MovementSpeed}";
        _jumpForceValue.text = $"{_player.BaseJumpForce} + {_player.JumpForce - _player.BaseJumpForce} - {_player.JumpForce}";
    }

    private void SlidersSetup()
    {
        _healthSlider.minValue = 0f;
        _healthSlider.wholeNumbers = false;
        _healthSlider.interactable = false;

        _staminaSlider.minValue = 0f;
        _staminaSlider.wholeNumbers = false;
        _staminaSlider.interactable = false;

        _targetHealthSlider.minValue = 0f;
        _targetHealthSlider.wholeNumbers = false;
        _targetHealthSlider.interactable = false;
    }

    private void UpdateHealthSlider()
    {
        _healthSlider.maxValue = _player.MaxHealth;
        _healthSlider.value = _player.Health;
    }

    private void UpdateStaminaSlider()
    {
        _staminaSlider.maxValue = _player.MaxStamina;
        _staminaSlider.value = _player.Stamina;
    }

    private void UpdateTargetHealthSlider()
    {
        if (_player.SelectedObject && _player.SelectedObject.TryGetComponent(out MineableObject mineableTarget))
        {
            _targetHealthSlider.maxValue = mineableTarget.MaxHealth;
            _targetHealthSlider.value = mineableTarget.Health;
            _targetHealthSlider.gameObject.SetActive(true);
        }
        else
            _targetHealthSlider.gameObject.SetActive(false);
    }

    private void UpdateTargetInteractionTip()
    {
        if (_player.SelectedObject.TryGetComponent(out MineableObject mineableTarget))
        {
            _targetInteractionTipParent.gameObject.SetActive(true);
            _targetInteractionTipKeyText.text = MINEABLE_TARGET_INTERACTION_KEY;
            _targetInteractionTipText.text = MINEABLE_TARGET_INTERACTION_TIP;
        }
        else if (_player.SelectedObject.TryGetComponent(out Item itemTarget))
        {
            _targetInteractionTipParent.gameObject.SetActive(true);
            _targetInteractionTipKeyText.text = ITEM_TARGET_INTERACTION_KEY;
            _targetInteractionTipText.text = ITEM_TARGET_INTERACTION_TIP;
        }
        else
            _targetInteractionTipParent.gameObject.SetActive(false);
    }

    private void UpdateSwingTimeProgressBar()
    {
        _swingTimeProgressBar.fillAmount = _player.TimeToNextSwing;
        _swingTimeProgressBar.enabled = _player.TimeToNextSwing < 1f;
    }

    private void UpdatePickaxeInfo()
    {
        _pickaxeDamage.text = $"Damage: {_player.Pickaxe.Damage}";
        _pickaxeTier.text = $"Tier: {_player.Pickaxe.Tier}";
        _pickaxeIcon.sprite = _player.Pickaxe.Icon;
    }
}
