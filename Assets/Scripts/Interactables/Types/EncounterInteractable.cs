using UnityEngine;

public class EncounterInteractable : Interactable
{
    [SerializeField] private GameObject[] _enemies;
    [SerializeField] private Transform _spawnPos;
    [SerializeField] private int _amount;

    public override void Interact()
    {
        // TODO spawn enemies at spawn pos

        alreadyInteracted = true;
    }
}
