using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] private string _name;
    [SerializeField] private bool _shouldDisplayTargetInfo;

    public string Name { get { return _name; } }
    public bool ShouldDisplayTargetInfo { get { return _shouldDisplayTargetInfo; } }

    public void ToggleDisplayTargetInfo()
    {
        _shouldDisplayTargetInfo = !_shouldDisplayTargetInfo;
    }
}
