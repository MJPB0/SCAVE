using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractableHover : MonoBehaviour
{
    [SerializeField] GameObject hoverObject;

    [Space]
    [SerializeField] private float _maxY;
    [SerializeField] private float _minY;
    [SerializeField] private float _hoverSpeed;

    [Space]
    [SerializeField] private float _rotationSpeed;

    [Space]
    [SerializeField] private bool _isAscending;

    private void FixedUpdate()
    {
        Hover();
    }

    private void Hover()
    {
        hoverObject.transform.Translate((_isAscending ? Vector3.up : Vector3.down) * _hoverSpeed * Time.deltaTime);
        hoverObject.transform.Rotate(new Vector3(0, _rotationSpeed, 0));

        if (hoverObject.transform.localPosition.y <= _minY)
            _isAscending = true;
        else if (hoverObject.transform.localPosition.y >= _maxY)
            _isAscending = false;
    }
}
