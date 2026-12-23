using UnityEngine;

public class ChestInteractable : Interactable
{
    private const string LOOT_ANIMATION = "lootAnimation";

    [SerializeField] private GameObject[] _loot;
    [SerializeField] private int _lootAmount;

    [Space]
    [SerializeField] private float _minForce;
    [SerializeField] private float _maxForce;
    [SerializeField] private Transform _lootPos;

    [Space]
    [SerializeField] private Collider[] _lootedStateColliders;
    [SerializeField] private GameObject _chestLock;

    public override void Interact()
    {
        ManageColliders();
        LootAnimation();

        alreadyInteracted = true;
    }

    private void ManageColliders()
    {
        interactCollider.enabled = false;
        foreach (Collider collider in _lootedStateColliders)
        {
            collider.enabled = true;
        }

        if (_chestLock != null)
        {
            _chestLock.GetComponent<Collider>().isTrigger = false;
            _chestLock.GetComponent<Rigidbody>().useGravity = true;

            _chestLock.transform.Rotate(30, 0, 0);
        }
    }

    public void DropLoot()
    {
        for (int i = 0; i < _lootAmount; i++)
        {
            GameObject objectToDrop = _loot[Random.Range(0, _loot.Length)];
            GameObject instance = Instantiate(objectToDrop, _lootPos.position, Quaternion.identity, transform.parent);

            Vector3 force = LootUtils.CalculateLootForce(player.transform.position, _lootPos.position, _minForce, _maxForce);

            instance.GetComponent<Rigidbody>().AddForce(force);

            if (instance.TryGetComponent(out Item item))
            {
                item.Setup(true);
            }
        }
    }

    private void LootAnimation()
    {
        animator.SetTrigger(LOOT_ANIMATION);
    }

    public void Looted()
    {
        isInteractable = false;
    }
}
