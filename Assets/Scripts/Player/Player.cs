using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

public class Player : MonoBehaviour
{
    public string MINEABLE_TAG { get; } = "Mineable";
    public string PICKABLE_TAG { get; } = "Pickable";
    public string INTERACTABLE_TAG { get; } = "Interactable";

    //ItemId, amount
    private Dictionary<int, float> _inventory;

    private Dictionary<string, int> _minedTracker;

    public GameObject SelectedObject;

    [Header("Mining")]
    public bool CanSwing = true;
    [SerializeField] private Pickaxe _playerPickaxe;
    [SerializeField] private PickaxeScriptableObject _startingPickaxe;

    [Space]
    [SerializeField] private float _timeBetweenSwings = 1f;
    public float TimeToNextSwing = 1f;
    [SerializeField] private float _timeBetweenSwingsModifier = 1f;

    [Header("Swing strength")]
    [SerializeField] private float _defaultStrength = 15f;
    [SerializeField] private float _strength = 15f;
    [SerializeField] private float _strengthModifier = 1f;

    [Space]
    [SerializeField] private float _baseCriticalDamageMultiplier = 2f;
    [SerializeField] private float _criticalDamageMultiplierModifier = 1f;
    [SerializeField][Range(0f, 1f)] private float _baseCriticalDamageChance = 0.5f;
    [SerializeField][Range(1f, 2f)] private float _criticalDamageChanceModifier = 1f;

    [Header("Pickaxe Swing speed")]
    [SerializeField] private float _defaultSwingSpeed = 2f;
    [SerializeField] private float _swingSpeed = 2f;
    [SerializeField] private float _swingSpeedModifier = 1f;

    [Header("Pickaxe Stamina loss")]
    [SerializeField] private float _defaultSwingStaminaLoss = 10f;
    [SerializeField] private float _swingStaminaLoss = 10f;
    [SerializeField] private float _swingStaminaLossModifier = 1f;

    [Header("Score")]
    public float CurrentScore = 0f;

    [Header("Player health")]
    [SerializeField] private float _maxHealth = 100f;
    [SerializeField] private float _health = 100f;
    [SerializeField] private float _healthModifier = 1f;

    [Space]
    [SerializeField] private float _healthRegeneration = 5f;
    [SerializeField] private float _healthRegenerationModifier = 1f;

    [Header("Player stamina")]
    [SerializeField] private float _maxStamina = 100f;
    [SerializeField] private float _stamina = 100f;
    [SerializeField] private float _staminaModifier = 1f;

    [Space]
    [SerializeField] private float _staminaRegeneration = 15f;
    [SerializeField] private float _staminaRegenerationModifier = 1f;

    [Header("Perks")]
    [SerializeField] private int _defaultPerksMaxAmount = 5;
    [SerializeField] private int _perksMaxAmount = 5;
    [SerializeField] private int _perksMaxAmountModifier = 10;
    public List<Perk> PlayerPerks;

    [Header("Regeneration")]
    public bool IsRegeneratingStamina;
    public bool IsRegeneratingHealth;


    [Header("Reach")]
    [SerializeField] private float _defaultReach = 3f;
    [SerializeField] private float _reach = 3f;
    [SerializeField] private float _reachModifier = 1f;

    [Header("Movement")]
    public bool IsCrouching;
    public bool IsSprinting;
    public bool IsGrounded;
    public bool IsMoving;
    public bool IsSwinging;
    public bool ChangingPositionInProgress;

    [Space]
    public bool CanMove = true;
    public bool CanSprint;
    public bool CanJump;
    public bool CanStand;

    [Header("Jump")]
    [SerializeField] private float _defaultJumpForce = 9f;
    [SerializeField] private float _jumpForce = 9f;
    [SerializeField] private float _jumpForceModifier = 1f;
    [SerializeField] private float _jumpHorizontalForce = 3f;
    [SerializeField] private float _jumpHorizontalForceModifier = 1f;

    [Header("Movement speeds")]
    [SerializeField] private float _defaultMovementSpeed = 4f;
    [SerializeField] private float _movementSpeed = 4f;
    [SerializeField] private float _movementSpeedModifier = 1f;
    [SerializeField] private float _movementAcceleration = 50f;
    [SerializeField] private float _movementAccelerationModifier = 1f;
    [SerializeField] private float _movementDeceleration = 100f;
    [SerializeField] private float _movementDecelerationModifier = 1f;

    [Space]
    [SerializeField] private float _defaultSprintMultiplier = 1.5f;
    [SerializeField] private float _sprintMultiplier = 1.5f;
    [SerializeField] private float _sprintSpeedModifier = 1f;

    [Space]
    [SerializeField] private float _defaultCrouchMultiplier = .5f;
    [SerializeField] private float _crouchMultiplier = .5f;
    [SerializeField] private float _crouchSpeedModifier = 1f;

    [Header("Change position speed")]
    [SerializeField] private float _defaultChangePositionSpeed = 1f;
    [SerializeField] private float _changePositionSpeed = 1f;
    [SerializeField] private float _changePositionSpeedModifier = 1f;

    [Header("Sprint stamina loss")]
    [SerializeField] private float _defaultSprintStaminaLoss = 10f;
    [SerializeField] private float _sprintStaminaLoss = 10f;
    [SerializeField] private float _sprintStaminaLossModifier = 1f;

    [Header("Jump stamina loss")]
    [SerializeField] private float _defaultJumpStaminaLoss = 15f;
    [SerializeField] private float _jumpStaminaLoss = 15f;
    [SerializeField] private float _jumpStaminaLossModifier = 1f;

    [Space]
    public LayerMask WalkableLayerMask;

    private PlayerController _playerController;

    [Header("Inventory")]
    [SerializeField] private float _carryingCapacity = 100f;
    [SerializeField] private float _carryingCapacityModifier = 1f;

    #region  Getters
    public float Health { get { return _health; } }
    public float BaseHealth { get { return _maxHealth; } }
    public float MaxHealth { get { return _maxHealth + _healthModifier; } }

    public float Stamina { get { return _stamina; } }
    public float BaseStamina { get { return _maxStamina; } }
    public float MaxStamina { get { return _maxStamina + _staminaModifier; } }

    public float BaseStrength { get { return _strength; } }
    public float Strength { get { return _strength + _strengthModifier; } }

    public float CriticalChance { get { return _baseCriticalDamageChance * _criticalDamageChanceModifier > 1 ? 1 : _baseCriticalDamageChance * _criticalDamageChanceModifier; } }
    public float CriticalMultiplier { get { return _baseCriticalDamageMultiplier * _criticalDamageMultiplierModifier; } }

    public float BaseSwingSpeed { get { return _swingSpeed; } }
    public float SwingSpeed { get { return _swingSpeed + _swingSpeedModifier; } }

    public float BasePerksAmount { get { return _perksMaxAmount; } }
    public int PerksMaxAmount { get { return _perksMaxAmount + _perksMaxAmountModifier; } }

    public float BaseJumpForce { get { return _jumpForce; } }
    public float JumpForce { get { return _jumpForce * _jumpForceModifier; } }
    public float JumpHorizontalForce { get { return _jumpHorizontalForce * _jumpHorizontalForceModifier; } }

    public float BaseMovementSpeed { get { return _movementSpeed; } }
    public float MovementSpeed { get { return _movementSpeed * _movementSpeedModifier; } }

    public float BaseMovementAcceleration { get { return _movementAcceleration; } }
    public float MovementAcceleration { get { return _movementAcceleration * _movementAccelerationModifier; } }
    public float BaseMovementDeceleration { get { return _movementDeceleration; } }
    public float MovementDeceleration { get { return _movementDeceleration * _movementAccelerationModifier; } }

    public float SprintMultiplier { get { return _sprintMultiplier * _sprintSpeedModifier; } }
    public float CrouchMultiplier { get { return _crouchMultiplier * _crouchSpeedModifier; } }
    public float ChangePositionSpeed { get { return _changePositionSpeed * _changePositionSpeedModifier; } }

    public float SwingStaminaLoss { get { return _swingStaminaLoss * _swingStaminaLossModifier; } }
    public float SprintStaminaLoss { get { return _sprintStaminaLoss * _sprintStaminaLossModifier; } }
    public float JumpStaminaLoss { get { return _jumpStaminaLoss * _jumpStaminaLossModifier; } }

    public float BaseStaminaRegenerationRate { get { return _staminaRegeneration; } }
    public float StaminaRegenerationRate { get { return _staminaRegeneration * _staminaRegenerationModifier; } }

    public float BaseHealthRegenerationRate { get { return _healthRegeneration; } }
    public float HealthRegenerationRate { get { return _healthRegeneration * _healthRegenerationModifier; } }

    public float BaseReach { get { return _reach; } }
    public float Reach { get { return _reach * _reachModifier; } }

    public float TimeBetweenSwings { get { return _timeBetweenSwings * _timeBetweenSwingsModifier; } }

    public float PlayerBodyHeight { get { return GetComponentInChildren<CapsuleCollider>().height; } }
    public PlayerController Controller { get { return _playerController; } }

    public Pickaxe Pickaxe { get { return _playerPickaxe; } }
    public Dictionary<int, float> Inventory { get { return _inventory; } }

    public float TotalItemWeight { get { return _inventory.Sum(item => item.Value); } }
    public float CarryingCapacity { get { return _carryingCapacity * _carryingCapacityModifier; } }
    public float TotalItemValue { get { return _inventory.Sum(item => GameManager.Instance.GetItemById(item.Key).Value); } }

    public bool IsSelectedObjectInteractable() => SelectedObject.CompareTag(INTERACTABLE_TAG);
    public bool IsSelectedObjectPickable() => SelectedObject.CompareTag(PICKABLE_TAG);
    public bool IsSelectedObjectMineable() => SelectedObject.CompareTag(MINEABLE_TAG);
    public bool ShouldTryDisplayTargetName() => IsSelectedObjectInteractable() || IsSelectedObjectMineable() || IsSelectedObjectPickable();
    #endregion

    private void Awake()
    {
        PlayerPerks = new List<Perk>();

        _inventory = new Dictionary<int, float>();
        _minedTracker = new Dictionary<string, int>();

        _playerController = GetComponent<PlayerController>();
        _playerPickaxe = GetComponentInChildren<Pickaxe>();
    }

    private void Start()
    {
        SetDefaultValues();

        TimeToNextSwing = _timeBetweenSwings;
    }

    private void Update()
    {
        if (!IsSprinting && !IsSwinging)
            RegenerateStamina();

        // TODO: Regenerate health only if not engaged
        RegenerateHealth();

        ManageCanSprint();
        ManageSwingTime();
    }

    private void SetDefaultValues()
    {
        ResetModifiers();
        SetMaxValues();
    }

    private void ResetModifiers()
    {
        _healthModifier = 1f;
        _staminaModifier = 1f;
        _swingSpeedModifier = 1f;
        _swingStaminaLossModifier = 1f;
        _perksMaxAmountModifier = 10;
        _jumpForceModifier = 1f;
        _movementSpeedModifier = 1f;
        _sprintSpeedModifier = 1f;
        _crouchSpeedModifier = 1f;
        _changePositionSpeedModifier = 1f;
        _sprintStaminaLossModifier = 1f;
        _jumpStaminaLossModifier = 1f;
        _staminaRegenerationModifier = 1f;
        _healthRegenerationModifier = 1f;
        _strengthModifier = 1f;
        _reachModifier = 1f;
        _timeBetweenSwingsModifier = 1f;
    }

    private void SetMaxValues()
    {
        _health = MaxHealth;
        _stamina = MaxStamina;
        _swingSpeed = SwingSpeed;
        _swingStaminaLoss = SwingStaminaLoss;
        _perksMaxAmount = PerksMaxAmount;
        _jumpForce = JumpForce;
        _movementSpeed = MovementSpeed;
        _sprintMultiplier = SprintMultiplier;
        _crouchMultiplier = CrouchMultiplier;
        _changePositionSpeed = ChangePositionSpeed;
        _sprintStaminaLoss = SprintStaminaLoss;
        _jumpStaminaLoss = JumpStaminaLoss;
        _strength = Strength;
        _reach = Reach;
        _timeBetweenSwings = TimeBetweenSwings;
    }

    private void RegenerateStamina()
    {
        if (_stamina == MaxStamina)
        {
            IsRegeneratingStamina = false;
            return;
        }

        if (_stamina < MaxStamina)
        {
            _stamina += StaminaRegenerationRate * Time.deltaTime;
            IsRegeneratingStamina = true;
        }
        else
            _stamina = MaxStamina;

        PlayerController.OnPlayerStaminaRestored?.Invoke();
    }

    private void RegenerateHealth()
    {
        if (_health == MaxHealth)
        {
            IsRegeneratingHealth = false;
            return;
        }

        if (_health < MaxHealth)
        {
            _health += HealthRegenerationRate * Time.deltaTime;
            IsRegeneratingHealth = true;
        }
        else
            _health = MaxHealth;

        PlayerController.OnPlayerHealthRestored?.Invoke();
    }

    private void ManageCanSprint()
    {
        if (_stamina <= .01f * MaxStamina)
            CanSprint = false;
        else if (_stamina >= .5f * MaxStamina)
            CanSprint = true;
    }

    private void ManageSwingTime()
    {
        if (CanSwing) return;

        if (TimeToNextSwing > 0f)
            TimeToNextSwing -= Time.deltaTime;
        else
        {
            TimeToNextSwing = TimeBetweenSwings;
            CanSwing = true;
        }

        PlayerController.OnSwingTimeChanged?.Invoke();
    }

    public void ReduceStamina(float value)
    {
        if (value > _stamina)
            _stamina = 0f;
        else if (IsMoving || IsSwinging)
            _stamina -= value;

        PlayerController.OnPlayerStaminaLost?.Invoke();
    }

    public void ReduceHealth(float value)
    {
        if (value > _health)
            _health = 0f;
        else
            _health -= value;

        PlayerController.OnPlayerHealthLost?.Invoke();
    }

    public void RestoreStamina(float value)
    {
        if (_stamina + value > MaxStamina)
            _stamina = MaxStamina;
        else
            _stamina += value;

        PlayerController.OnPlayerStaminaRestored?.Invoke();
    }

    public void RestoreHealth(float value)
    {
        if (_health + value > MaxHealth)
            _health = MaxHealth;
        else
            _health += value;

        PlayerController.OnPlayerHealthRestored?.Invoke();
    }

    public void InteractWithObject(Interactable interactable)
    {
        Logger.Log(LogType.OBJECT_INTERACTION, interactable.name);
        interactable.Interact();
    }

    public bool CanPickUpItem(float newItemWeight) => TotalItemWeight + newItemWeight <= CarryingCapacity;
    public bool HasInInventory(int id, float amount) => _inventory.TryGetValue(id, out float value) && value >= amount;

    public void AddItemToInventory(Item item)
    {
        if (_inventory.ContainsKey(item.ItemId))
            _inventory[item.ItemId] += item.Weight;
        else
            _inventory.Add(item.ItemId, item.Weight);

        //todo delete this code once game manager is implemented
        CurrentScore += item.Value;
    }

    public void AddMinedObjectToTracker()
    {
        string objName = SelectedObject.gameObject.GetComponent<MineableObject>().Name;

        if (_minedTracker.ContainsKey(objName))
            _minedTracker[objName]++;
        else
            _minedTracker.Add(objName, 1);
    }

    public bool CanUpgradePickaxe(int anvilTier)
    {
        if (Pickaxe.IsFullyUpgraded())
        {
            Logger.Log(LogType.PICKAXE_FULLY_UPGRADED_WARNING, gameObject.name);
            return false;
        }

        UpgradeCost upgradeCost = Pickaxe.NextLevelUpgradeCost;
        if (anvilTier < upgradeCost.anvilTier)
        {
            Logger.Log(LogType.PICKAXE_UPGRADE_REQUIRES_HIGHER_ANVIL_TIER_WARNING, gameObject.name, anvilTier.ToString(), upgradeCost.anvilTier.ToString());
            return false;
        }

        _inventory.TryGetValue((int)ObjectId.GOLD, out float playerGold);
        if (upgradeCost.goldCost > playerGold)
        {
            Logger.Log(LogType.PICKAXE_UPGRADE_REQUIRES_MORE_GOLD_WARNING, gameObject.name);
            return false;
        }

        bool canUpgrade = true;
        foreach (ObjectRequirement materialCost in upgradeCost.materialsCost)
        {
            _inventory.TryGetValue((int)materialCost.itemId, out float playerMaterial);

            if (materialCost.amount > playerMaterial)
            {
                canUpgrade = false;
                Logger.Log(LogType.PICKAXE_UPGRADE_REQUIRES_MORE_RESOURCES_WARNING, gameObject.name);
                break;
            }
        }

        return canUpgrade;
    }

    public void TryUpgradePickaxe()
    {
        SelectedObject.TryGetComponent(out Anvil anvil);
        if (anvil == null) return;

        if (!CanUpgradePickaxe(anvil.Tier)) return;

        anvil.SuccessfulUpgrade(Pickaxe);
    }
}
