using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Pickaxe", menuName = "Player pickaxe", order = 2)]
public class PickaxeScriptableObject : ScriptableObject
{
    [SerializeField] private int _tier;
    [SerializeField] private float _damage;
    [SerializeField] private Sprite _icon;
    [SerializeField] private Mesh _mesh;
    [SerializeField] private Material _material;

    public Sprite Icon { get { return _icon; } }
    public int Tier { get { return _tier; } }
    public float Damage { get { return _damage; } }
    public Mesh Mesh { get { return _mesh; } }
    public Material Material { get { return _material; } }
}
