using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] private float _weight;
    [SerializeField] private bool _isPickable;
    [SerializeField] private bool _requireHoldInteraction;

    [Space]
    [SerializeField] private ItemScriptableObject _itemSO;

    [Space]
    [SerializeField] protected bool shouldDisplayTargetInfo;

    public float Weight { get { return _weight; } }
    public int ItemId { get { return _itemSO.ItemId; } }
    public bool IsPickable { get { return _isPickable; } }
    public bool RequireHoldInteraction { get { return _requireHoldInteraction; } }

    public Sprite Icon { get { return _itemSO.Icon; } }
    public string Name { get { return _itemSO.Name; } }
    public float Price { get { return _itemSO.Price; } }
    public float Value { get { return _weight * _itemSO.Price; } }
    public bool ShouldDisplayTargetInfo { get { return shouldDisplayTargetInfo; } }

    private void Awake()
    {
        if (_itemSO.MeshMaterial)
            GetComponentInChildren<MeshRenderer>().material = _itemSO.MeshMaterial;
        if (_itemSO.ItemMeshes.Count() > 0)
            GetComponentInChildren<MeshCollider>().sharedMesh = _itemSO.RandomMesh;
        GetComponentInChildren<MeshFilter>().mesh = _itemSO.RandomMesh;
    }

    public void Setup(bool pickable = true, bool holdInteraction = false)
    {
        _isPickable = pickable;
        // TODO: implement hold interaction item pick up
        _requireHoldInteraction = holdInteraction;
    }
}
