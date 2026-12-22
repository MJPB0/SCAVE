using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Mineable object", menuName = "Mineable object", order = 1)]
public class MineableScriptableObject : ScriptableObject
{
    [SerializeField] private float _maxHealth = 100f;
    [SerializeField] private int _pickaxeTierRequired;

    [Space]
    [SerializeField] private string _name;

    [Header("Visual")]
    [SerializeField] private Mesh _mesh;
    [SerializeField] private Material _material;

    [Header("Particles")]
    [SerializeField] private GameObject _debrisParticles;
    [SerializeField] private GameObject _successfulImpactParticles;
    [SerializeField] private GameObject _failedImpactParticles;


    public float MaxHealth { get { return _maxHealth; } }
    public int PickaxeTierRequired { get { return _pickaxeTierRequired; } }
    public string Name { get { return _name; } }

    public Mesh Mesh { get { return _mesh; } }
    public Material Material { get { return _material; } }

    public GameObject DebrisParticles { get { return _debrisParticles; } }
    public GameObject SuccessfulImpactParticles { get { return _successfulImpactParticles; } }
    public GameObject FailedImpactParticles { get { return _failedImpactParticles; } }
}
