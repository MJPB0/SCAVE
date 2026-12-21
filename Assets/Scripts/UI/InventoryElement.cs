using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public class InventoryElement : MonoBehaviour
{
    [SerializeField] private int _id;

    [Space]
    [SerializeField] private Image _icon;
    [SerializeField] private Text _name;
    [SerializeField] private Text _weight;
    [SerializeField] private Text _price;
    [SerializeField] private Text _value;

    public int Id { get { return _id; } }

    public void SetValues(Item item, float totalWeight)
    {
        this._id = item.ItemId;
        this._icon.sprite = item.Icon;
        this._name.text = item.Name;
        this._weight.text = $"{totalWeight} kg";
        this._price.text = $"{item.Price} G";
        this._value.text = $"{totalWeight * item.Price} G";
    }

    public bool ShouldUpdate(float weight)
    {
        float.TryParse(_weight.text.Split(" ")[0], out float inventoryElementWeight);

        return weight != inventoryElementWeight;
    }
}
