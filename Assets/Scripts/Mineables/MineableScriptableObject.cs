using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Mineable object", menuName = "Mineable object", order = 1)]
public class MineableScriptableObject : ScriptableObject
{
    [SerializeField] private float _maxHealth = 100f;
    //Minimal pickaxe tier required to mine this object
    [SerializeField] private int _pickaxeTierRequired;
    [SerializeField] private Material _material;
    [SerializeField] private Mesh[] _meshes;

    public Mesh[] Meshes { get { return _meshes; } }
    public float Health { get { return _maxHealth; } }
    public int PickaxeTierRequired { get { return _pickaxeTierRequired; } }
    public Material Material { get { return _material; } }
}
