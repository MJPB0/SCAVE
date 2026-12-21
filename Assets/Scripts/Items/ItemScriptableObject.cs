using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Item", order = 3)]
public class ItemScriptableObject : ScriptableObject
{
    //Item id only a single item can have this id
    [SerializeField] private int _id;
    [SerializeField] private Mesh[] _itemMeshes;

    [Space]
    [SerializeField] private Sprite _icon;
    [SerializeField] private string _name;
    //Items value (selling, gamescore)
    [SerializeField] private float _price;

    public int ItemId { get { return _id; } }
    public Mesh[] ItemMeshes { get { return _itemMeshes; } }

    public Sprite Icon { get { return _icon; } }
    public string Name { get { return _name; } }
    public float Price { get { return _price; } }
}
