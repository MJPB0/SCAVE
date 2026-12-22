using System.Collections;
using UnityEngine;

public class TeleportationInteractable : Interactable
{
    [SerializeField] private Transform _teleportPos;

    [Space]
    [SerializeField] private GameObject _teleportationVFX;
    [SerializeField] private Transform _teleportationVFXParent;

    private void Start()
    {
        Setup();
    }

    public override void Interact()
    {
        alreadyInteracted = true;
        player.transform.position = new(_teleportPos.position.x, _teleportPos.position.y + player.PlayerBodyHeight / 2, _teleportPos.position.z);
        StartCoroutine(TeleportationParticles());
    }

    private IEnumerator TeleportationParticles()
    {
        Vector3 vfxPos = new(player.transform.position.x, player.transform.position.y - player.PlayerBodyHeight, player.transform.position.z);
        GameObject particles = Instantiate(_teleportationVFX, vfxPos, Quaternion.identity, _teleportationVFXParent);
        ParticleSystem system = particles.GetComponent<ParticleSystem>();

        yield return new WaitUntil(() => !system.isPlaying);
        Destroy(particles);
    }
}
