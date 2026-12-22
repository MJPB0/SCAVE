using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerPickaxe : MonoBehaviour
{
    private const string OBJECT_SELECTED = "objectSelected";
    private const string PICKAXE_SWUNG = "pickaxeSwung";
    private const string PICKAXE_SWING_END = "pickaxeSwingEnd";
    private const string SWING_ANIMATION = "swingAnimation";

    [SerializeField] private int _tier;
    [SerializeField] private float _damage;
    [SerializeField] private Sprite _icon;
    [SerializeField] private PickaxeScriptableObject _pickaxeSO;

    [Space]
    [SerializeField] private AnimationClip[] _swingAnimations;
    [SerializeField] private AnimationClip[] _swingHitAnimations;

    private PlayerController _playerController;
    private Animator _animationController;

    public int Tier { get { return _tier; } }
    public float Damage { get { return _damage; } }
    public Sprite Icon { get { return _icon; } }

    private void Awake()
    {
        _animationController = GetComponent<Animator>();
        _playerController = GetComponentInParent<PlayerController>();
    }

    public void ChangePickaxe(PickaxeScriptableObject newPickaxe)
    {
        if (newPickaxe == _pickaxeSO) return;

        _pickaxeSO = newPickaxe;
        _tier = _pickaxeSO.Tier;
        _damage = _pickaxeSO.Damage;
        _icon = _pickaxeSO.Icon;

        PlayerController.OnPickaxeChange?.Invoke();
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
            _animationController.SetInteger(SWING_ANIMATION, Random.Range(0, _swingHitAnimations.Length));
        else
            _animationController.SetInteger(SWING_ANIMATION, Random.Range(0, _swingAnimations.Length));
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
}
