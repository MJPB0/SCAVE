using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Item", order = 3)]
public class ItemScriptableObject : ScriptableObject
{
    [SerializeField] private ObjectId _id;

    [Space]
    [SerializeField] private Sprite _icon;
    [SerializeField] private string _name;
    [SerializeField] private float _price;

    [Space]
    [SerializeField] private Mesh[] _itemMeshes;
    [SerializeField] private Material _meshMaterial;

    public int ItemId { get { return (int)_id; } }

    public Mesh[] ItemMeshes { get { return _itemMeshes; } }
    public Mesh RandomMesh { get { return _itemMeshes[Random.Range(0, _itemMeshes.Length - 1)]; } }
    public Material MeshMaterial { get { return _meshMaterial; } }

    public Sprite Icon { get { return _icon; } }
    public string Name { get { return _name; } }
    public float Price { get { return _price; } }
}
