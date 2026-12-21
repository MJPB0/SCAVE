using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] private float _weight;
    [SerializeField] private bool _isPickable;

    [Space]
    [SerializeField] private ItemScriptableObject _itemSO;

    public float Weight { get { return _weight; } }
    public int ItemId { get { return _itemSO.ItemId; } }
    public bool IsPickable { get { return _isPickable; } }

    public Sprite Icon { get { return _itemSO.Icon; } }
    public string Name { get { return _itemSO.Name; } }
    public float Price { get { return _itemSO.Price; } }
    public float Value { get { return _weight * _itemSO.Price; } }

    private void Awake()
    {
        Mesh mesh = _itemSO.ItemMeshes[Random.Range(0, _itemSO.ItemMeshes.Length)];
        GetComponent<MeshCollider>().sharedMesh = mesh;
        GetComponentInChildren<MeshFilter>().mesh = mesh;
    }

    //Set this item's values
    public void Setup(bool pickable, float weight)
    {
        _isPickable = pickable;
        gameObject.transform.localScale *= weight;
        GetComponent<SphereCollider>().radius /= weight;
    }
}
