using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Item", order = 3)]
public class ItemScriptableObject : ScriptableObject
{
    //Item id only a single item can have this id
    [SerializeField] private int _id;
    [SerializeField] private float _unitWeight;
    [SerializeField] private Mesh[] _itemMeshes;

    //Items value (selling, gamescore)
    public float Value;

    public int ObjectId { get { return _id; } }
    public float UnitWeight { get { return _unitWeight; } }
    public Mesh[] ItemMeshes { get { return _itemMeshes; } }
}
