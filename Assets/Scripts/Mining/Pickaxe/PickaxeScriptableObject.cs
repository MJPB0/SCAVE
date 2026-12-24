using UnityEngine;

[CreateAssetMenu(fileName = "Pickaxe", menuName = "Player pickaxe", order = 2)]
public class PickaxeScriptableObject : ScriptableObject
{
    [SerializeField] private ObjectId _id;

    [SerializeField] private Sprite _icon;
    [SerializeField] private Mesh _mesh;
    [SerializeField] private Material _material;

    public int ObjectId { get { return (int)_id; } }
    public Sprite Icon { get { return _icon; } }
    public Mesh Mesh { get { return _mesh; } }
    public Material Material { get { return _material; } }
}
