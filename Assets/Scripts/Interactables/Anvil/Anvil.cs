using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Anvil : Interactable
{
    private const string SWING_HAMMER = "swingHammer";

    [Space]
    [SerializeField] private Transform _transformVFX;
    [SerializeField] private GameObject _upgradeVFX;

    [Space]
    [SerializeField] private GameObject _requirementsUI;
    [SerializeField] private Text _requirementsText;

    [Space]
    [SerializeField] private int _tier;

    private Pickaxe _upgradedPickaxe;

    public int Tier { get { return _tier; } }

    private void Update()
    {
        if (player.SelectedObject == gameObject)
        {
            DisplayUpgradeRequirements(player.Pickaxe.GetUpgradeRequirementsList());
        }
        else
        {
            HideUpgradeRequirements();
        }
    }

    public override void Interact()
    {
        player.TryUpgradePickaxe();
    }

    public void SuccessfulUpgrade(Pickaxe pickaxe)
    {
        _upgradedPickaxe = pickaxe;
        animator.SetTrigger(SWING_HAMMER);
    }

    public void UpgradePickaxe()
    {
        _upgradedPickaxe.Upgrade();
        _upgradedPickaxe = null;
    }

    private IEnumerator ImpactParticles()
    {
        GameObject particles = Instantiate(_upgradeVFX, _transformVFX.position, new Quaternion(0, 0, 0, 0), _transformVFX);
        ParticleSystem system = particles.GetComponent<ParticleSystem>();

        yield return new WaitUntil(() => !system.isPlaying);
        Destroy(particles);
    }

    public void DisplayUpgradeRequirements(string text)
    {
        _requirementsUI.SetActive(true);
        _requirementsText.text = text;
    }

    public void HideUpgradeRequirements()
    {
        _requirementsUI.SetActive(false);
    }
}
