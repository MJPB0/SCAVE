using System;
using UnityEngine;

public class Pickaxe : MonoBehaviour
{
    private const string OBJECT_SELECTED = "objectSelected";
    private const string PICKAXE_SWUNG = "pickaxeSwung";
    private const string PICKAXE_SWING_END = "pickaxeSwingEnd";
    private const string SWING_ANIMATION = "swingAnimation";

    [SerializeField] private PickaxeScriptableObject _pickaxeSO;

    [Space]
    [SerializeField] private int _currentLevel;
    [SerializeField] private int _maxLevel;

    [Space]
    [SerializeField] private UpgradeCost[] _upgradeCosts;
    [SerializeField] private PickaxeValues[] _values;

    // TODO: effects

    [Space]
    [SerializeField] private AnimationClip[] _swingAnimations;
    [SerializeField] private AnimationClip[] _swingHitAnimations;

    private PlayerController _playerController;
    private Animator _animationController;

    public int Tier { get { return Array.Find(_values, value => value.level == _currentLevel).tier; } }
    public float Damage { get { return Array.Find(_values, value => value.level == _currentLevel).damage; } }

    public UpgradeCost NextLevelUpgradeCost { get { return Array.Find(_upgradeCosts, cost => cost.upgradeToLevel == _currentLevel + 1); } }

    public Sprite Icon { get { return _pickaxeSO.Icon; } }

    private void Awake()
    {
        _animationController = GetComponent<Animator>();
        _playerController = GetComponentInParent<PlayerController>();
    }

    private void ResetAnimatorParameters()
    {
        _animationController.SetBool(PICKAXE_SWUNG, false);
        _animationController.SetBool(OBJECT_SELECTED, false);
        _animationController.SetInteger(SWING_ANIMATION, 0);
    }

    public void SwingPickaxe(bool hitTarget)
    {
        _animationController.SetBool(PICKAXE_SWUNG, true);
        _animationController.SetBool(OBJECT_SELECTED, hitTarget);

        if (hitTarget)
            _animationController.SetInteger(SWING_ANIMATION, UnityEngine.Random.Range(0, _swingHitAnimations.Length));
        else
            _animationController.SetInteger(SWING_ANIMATION, UnityEngine.Random.Range(0, _swingAnimations.Length));
    }

    public void PickaxeSwung()
    {
        ResetAnimatorParameters();
    }

    public void PickaxeHit()
    {
        ResetAnimatorParameters();
        _playerController.PickaxeHit();
    }

    public void PickaxeSwingEnd()
    {
        _playerController.PickaxeSwingEnd();
    }

    public bool IsFullyUpgraded()
    {
        return _currentLevel == _maxLevel;
    }

    public void Upgrade()
    {
        Logger.Log(LogType.PICKAXE_UPGRADED, gameObject.name);
        this._currentLevel++;
    }

    public string GetUpgradeRequirementsList()
    {
        if (IsFullyUpgraded())
        {
            return $"{gameObject.name} \nis fully upgraded";
        }

        bool requiresGold = NextLevelUpgradeCost.goldCost > 0;
        bool requiresResources = NextLevelUpgradeCost.materialsCost.Length > 0;

        if (!requiresGold && !requiresResources)
        {
            return "Free";
        }

        string text = "";

        if (requiresGold)
        {
            string pluralGold = NextLevelUpgradeCost.goldCost > 1 ? "s" : "";
            text += $"{NextLevelUpgradeCost.goldCost} Gold nugget{pluralGold}\n";
        }

        foreach (ObjectRequirement material in NextLevelUpgradeCost.materialsCost)
        {
            string pluralMaterial = material.amount > 1 ? "s" : "";
            text += $"{material.amount} {material.itemId} nugget{pluralMaterial}\n";
        }

        return text;
    }
}
