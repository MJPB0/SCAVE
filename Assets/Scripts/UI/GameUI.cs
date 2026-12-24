using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    private const string ITEM_TARGET_INTERACTION_KEY = "E";
    private const string ITEM_TARGET_INTERACTION_TIP = "Pick up";
    private const string INTERACTABLE_TARGET_INTERACTION_KEY = "E";
    private const string INTERACTABLE_TARGET_INTERACTION_TIP = "Interact";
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
    [SerializeField] private GameObject _targetInteractionParent;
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
    [SerializeField] private Text _inventoryWeightCapacityText;
    [SerializeField] private Slider _inventoryWeightCapacitySlider;

    [Space]
    [SerializeField] private GameObject _inventoryList;
    [SerializeField] private GameObject _inventoryListHeader;
    [SerializeField] private GameObject _inventoryElementPrefab;
    [SerializeField] private GameObject _inventoryEmpty;
    [SerializeField] private GameObject _inventorySum;
    [SerializeField] private Text _inventoryValueSumText;

    [Header("UnityEngine.Debug")]
    [SerializeField] private bool _isDebugVisible;
    [SerializeField] private GameObject _debugPanel;
    [SerializeField] private Text _selectedObject;
    [SerializeField] private Text _canSwing;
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
        PlayerController.OnDebugToggle += ToggleDebug;

        SlidersSetup();
        UpdateSwingTimeProgressBar();
        UpdateHealthSlider();
        UpdateStaminaSlider();
        UpdateTargetHealthSlider();
    }

    private void Update()
    {
        if (_isInventoryVisible)
            UpdateInventory();
        if (_isDebugVisible)
            UpdatePlayerDebug();
        UpdatePlayerTarget();
    }

    private void ToggleInventory()
    {
        if (_isInventoryVisible)
        {
            _inventoryPanel.gameObject.SetActive(false);
            _pickaxePanel.gameObject.SetActive(false);
            _isInventoryVisible = false;
        }
        else
        {
            _inventoryPanel.gameObject.SetActive(true);
            _pickaxePanel.gameObject.SetActive(true);
            _isInventoryVisible = true;
        }
    }

    private void ToggleDebug()
    {
        if (_isDebugVisible)
        {
            _debugPanel.gameObject.SetActive(false);
            _isDebugVisible = false;
        }
        else
        {
            _debugPanel.gameObject.SetActive(true);
            _isDebugVisible = true;
        }
    }

    private void UpdateInventory()
    {
        if (_player.Inventory.Count > 0)
            UpdateInventoryResources();
        else if (!_inventoryEmpty.activeInHierarchy)
        {
            UpdateInventoryValueSum();
            _inventoryEmpty.SetActive(true);
        }

        UpdateInventoryCarryWeight();
    }

    private void UpdateInventoryResources()
    {
        _inventoryEmpty.SetActive(false);

        InventoryElement[] inventoryElements = _inventoryList.GetComponentsInChildren<InventoryElement>();

        foreach (var (itemId, totalWeight) in _player.Inventory)
        {

            InventoryElement inventoryElement = Array.Find(inventoryElements, element => element.Id == itemId);
            Item inventoryItem = GameManager.Instance.GetItemById(itemId);

            if (!inventoryElement)
            {
                GameObject inventoryElementGameObject = Instantiate(_inventoryElementPrefab, _inventoryList.transform);
                inventoryElement = inventoryElementGameObject.GetComponent<InventoryElement>();

                inventoryElements.Append(inventoryElement);
            }

            if (inventoryElement.ShouldUpdate(totalWeight))
                inventoryElement.SetValues(inventoryItem, totalWeight);
        }

        UpdateInventoryValueSum();
        SortInventoryElementsById(inventoryElements.Select(element => element.gameObject).ToArray());
    }

    private void UpdateInventoryValueSum()
    {
        _inventoryValueSumText.text = $"{_player.TotalItemValue}G";
    }

    private void UpdateInventoryCarryWeight()
    {
        _inventoryWeightCapacitySlider.maxValue = _player.CarryingCapacity;
        _inventoryWeightCapacitySlider.value = _player.TotalItemWeight;
        _inventoryWeightCapacityText.text = $"{_player.TotalItemWeight} / {_player.CarryingCapacity}KG";
    }

    public void SortInventoryElementsById(GameObject[] inventoryElements)
    {
        int[] ids = new int[inventoryElements.Length];

        for (int i = 0; i < inventoryElements.Length; i++)
            ids[i] = inventoryElements[i].GetComponent<InventoryElement>().Id;

        // Sorts the IDs and reorders the inventoryElements to match
        Array.Sort(ids, inventoryElements);

        // Apply the order in the Hierarchy
        for (int i = 0; i < inventoryElements.Length; i++)
            inventoryElements[i].transform.SetSiblingIndex(i);

        _inventoryListHeader.transform.SetAsFirstSibling();
        _inventorySum.transform.SetAsLastSibling();
    }

    private void UpdatePlayerDebug()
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
        if (!_player.SelectedObject || !_player.ShouldTryDisplayTargetName())
        {
            DisableTargetInfo();
            return;
        }

        // TODO: try to unify Interactable, Item and MineableObject
        if (_player.SelectedObject.TryGetComponent(out Interactable interactableTarget))
        {
            SetTargetNameInfo(interactableTarget.ShouldDisplayTargetInfo ? interactableTarget.Name : null);
            UpdateTargetHealthSlider();
            UpdateTargetInteractionTip(interactableTarget.ShouldDisplayTargetInfo ? interactableTarget : null);
        }
        else if (_player.SelectedObject.TryGetComponent(out Item itemTarget))
        {
            SetTargetNameInfo(itemTarget.ShouldDisplayTargetInfo ? itemTarget.Name : null);
            UpdateTargetHealthSlider();
            UpdateTargetInteractionTip(itemTarget.ShouldDisplayTargetInfo ? itemTarget : null);
        }
        else if (_player.SelectedObject.TryGetComponent(out MineableObject mineableTarget))
        {
            SetTargetNameInfo(mineableTarget.ShouldDisplayTargetInfo ? mineableTarget.Name : null);
            UpdateTargetHealthSlider(mineableTarget.ShouldDisplayTargetInfo ? mineableTarget : null);
            UpdateTargetInteractionTip(mineableTarget.ShouldDisplayTargetInfo ? mineableTarget : null);
        }
    }

    private void DisableTargetInfo()
    {
        _targetNameText.gameObject.SetActive(false);
        _targetHealthSlider.gameObject.SetActive(false);
        _targetInteractionTipParent.gameObject.SetActive(false);
    }

    private void SetTargetNameInfo(string? name = null)
    {
        if (name == null)
        {
            _targetNameText.gameObject.SetActive(false);
            return;
        }

        _targetNameText.gameObject.SetActive(true);
        _targetNameText.text = name;
    }

    private void UpdateTargetHealthSlider(MineableObject? mineableTarget = null)
    {
        VerticalLayoutGroup targetParent = _targetInteractionParent.GetComponent<VerticalLayoutGroup>();

        if (mineableTarget == null || !mineableTarget.ShouldDisplayTargetInfo)
        {
            _targetHealthSlider.gameObject.SetActive(false);
            targetParent.spacing = 0;
            return;
        }

        _targetHealthSlider.maxValue = mineableTarget.MaxHealth;
        _targetHealthSlider.value = mineableTarget.Health;
        _targetHealthSlider.gameObject.SetActive(true);
        targetParent.spacing = -5;
    }

    private void UpdateTargetInteractionTip(MineableObject? mineableTarget = null)
    {
        if (mineableTarget == null)
        {
            _targetInteractionTipParent.gameObject.SetActive(false);
            return;
        }

        _targetInteractionTipParent.gameObject.SetActive(true);
        _targetInteractionTipKeyText.text = MINEABLE_TARGET_INTERACTION_KEY;
        _targetInteractionTipText.text = MINEABLE_TARGET_INTERACTION_TIP;
    }
    private void UpdateTargetInteractionTip(Item? itemTarget = null)
    {
        if (itemTarget == null)
        {
            _targetInteractionTipParent.gameObject.SetActive(false);
            return;
        }

        _targetInteractionTipParent.gameObject.SetActive(true);
        _targetInteractionTipKeyText.text = ITEM_TARGET_INTERACTION_KEY;
        _targetInteractionTipText.text = ITEM_TARGET_INTERACTION_TIP;
    }
    private void UpdateTargetInteractionTip(Interactable? interactableTarget = null)
    {
        if (interactableTarget == null)
        {
            _targetInteractionTipParent.gameObject.SetActive(false);
            return;
        }

        _targetInteractionTipParent.gameObject.SetActive(true);
        _targetInteractionTipKeyText.text = INTERACTABLE_TARGET_INTERACTION_KEY;
        _targetInteractionTipText.text = INTERACTABLE_TARGET_INTERACTION_TIP;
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
}
