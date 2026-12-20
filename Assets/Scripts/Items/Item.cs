using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] private float _weight;
    [SerializeField] private bool _isPickable;
    [SerializeField] private ItemScriptableObject _itemSO;

    public float Weight { get { return _weight; } }
    public int ItemId { get { return _itemSO.ObjectId; } }
    public bool IsPickable { get { return _isPickable; } }
    public float BaseValue { get { return _itemSO.Value; } }

    private void Awake()
    {
        Mesh mesh = _itemSO.ItemMeshes[Random.Range(0, _itemSO.ItemMeshes.Length)];
        GetComponent<MeshCollider>().sharedMesh = mesh;
        GetComponentInChildren<MeshFilter>().mesh = mesh;
    }

    //Set this item's values
    public void Setup(bool pickable, float sizeValue)
    {
        _isPickable = pickable;
        _weight = sizeValue * _itemSO.UnitWeight;
        gameObject.transform.localScale *= sizeValue;
        GetComponent<SphereCollider>().radius /= sizeValue;
    }
}
