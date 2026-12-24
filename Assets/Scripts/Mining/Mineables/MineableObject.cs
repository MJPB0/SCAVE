using System.Collections;
using UnityEngine;

public class MineableObject : MonoBehaviour
{
    [SerializeField] private float _health;
    [SerializeField] private float _maxHealth;

    [Space]
    [SerializeField] private bool _isMineable = true;
    [SerializeField] private bool _dropOnMine = true;

    [Space]
    [SerializeField] protected bool shouldDisplayTargetInfo;

    [Space]
    [SerializeField] private float _minOnMinedForceMultiplier = 0f;
    [SerializeField] private float _maxOnMinedForceMultiplier = 15f;

    [Space]
    [SerializeField] private DropChance[] _drops;

    [Space]
    [SerializeField] private MineableScriptableObject _mineableSO;

    private Vector3 _playerPos;
    private Vector3 _hitPos;

    public float Health { get { return _health; } }
    public float MaxHealth { get { return _maxHealth; } }

    public string Name { get { return _mineableSO.Name; } }
    public bool ShouldDisplayTargetInfo { get { return shouldDisplayTargetInfo; } }
    public bool IsMineable { get { return _isMineable; } }

    private void Start()
    {
        Setup();
    }

    private void Setup()
    {
        _health = _mineableSO.MaxHealth;
        _maxHealth = _mineableSO.MaxHealth;

        if (_mineableSO.Mesh)
        {
            GetComponentInChildren<MeshCollider>().sharedMesh = _mineableSO.Mesh;
            GetComponentInChildren<MeshFilter>().mesh = _mineableSO.Mesh;
        }

        if (_mineableSO.Material)
            GetComponentInChildren<Renderer>().material = _mineableSO.Material;
    }

    public void SetIsMineable(int pickaxeTier)
    {
        _isMineable = pickaxeTier >= _mineableSO.PickaxeTierRequired;
    }

    public bool Mine(float damage, Vector3 currentPlayerPos, Vector3 currentHitPos)
    {
        _playerPos = currentPlayerPos;
        _hitPos = currentHitPos;

        if (!_isMineable)
        {
            Logger.Log(LogType.NOT_MINEABLE_WARNING, gameObject.name);
            return false;
        }

        if (_health > damage)
            ReduceHealth(damage);
        else
            WasMined();

        if (_drops.Length > 0)
            DropItems();

        return true;
    }

    private void ReduceHealth(float value)
    {
        Logger.Log(LogType.DAMAGE_DEALT, gameObject.name, value.ToString());
        _health -= value;
    }

    private void WasMined()
    {
        _isMineable = false;

        Logger.Log(LogType.OBJECT_MINED, gameObject.name);
        PlayerController.OnObjectMined?.Invoke();

        gameObject.SetActive(false);
    }

    public void DropItems()
    {
        Transform dropsParent = GameObject.FindGameObjectWithTag(Tags.ORE_PARENT_TAG).transform;

        foreach (DropChance dropChance in _drops)
        {
            for (int i = 0; i < dropChance.amount; i++)
            {
                if (Random.Range(0f, 1f) < dropChance.chance) continue;

                GameObject instance = Instantiate(dropChance.item, _hitPos, Quaternion.identity, dropsParent);

                Vector3 force = LootUtils.CalculateLootForce(_playerPos, instance.transform.position, _minOnMinedForceMultiplier, _maxOnMinedForceMultiplier);

                instance.GetComponent<Rigidbody>().AddForce(force);
                instance.GetComponent<Item>().Setup(true);

                Logger.Log(LogType.LOOT_DROPPED, gameObject.name, instance.name);
            }
        }
    }

    public IEnumerator InstantiateImpactParticles(bool isSuccess)
    {
        Vector3 direction = _playerPos - _hitPos;
        Vector3 rotation = Vector3.RotateTowards(Vector3.one, direction, 360f, 0f);

        GameObject impactParticles = isSuccess ? _mineableSO.SuccessfulImpactParticles : _mineableSO.FailedImpactParticles;
        GameObject particles = Instantiate(impactParticles, _hitPos, Quaternion.LookRotation(rotation), transform.parent);
        ParticleSystem system = particles.GetComponent<ParticleSystem>();

        yield return new WaitUntil(() => !system.isPlaying);
        Destroy(particles);
    }

    public IEnumerator InstantiateDebrisParticles()
    {
        Vector3 direction = _playerPos - _hitPos;
        Vector3 rotation = Vector3.RotateTowards(Vector3.one, direction, 360f, 0f);

        GameObject particles = Instantiate(_mineableSO.DebrisParticles, _hitPos, Quaternion.LookRotation(rotation), transform.parent);

        ParticleSystem system = particles.GetComponent<ParticleSystem>();
        var mainSystem = system.main;

        Color materialColor = GetComponentInChildren<MeshRenderer>().material.color;
        mainSystem.startColor = new Color(materialColor.r, materialColor.g, materialColor.b, 1);

        yield return new WaitUntil(() => !system.isPlaying);
        Destroy(particles);
    }
}
