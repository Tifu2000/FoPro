using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class TabletRoatator : MonoBehaviour
{
    [SerializeField] private Transform _grabbingGrip;
    [SerializeField] private Transform _tablet;

    [SerializeField] private float _minScale;
    [SerializeField] private float _maxScale;

    [SerializeField] private float _startAngle;
    [SerializeField] private float _endAngle;

    [SerializeField] private AnimationCurve _transitionCurve;

    private void Update()
    {
        float rotateValue = Mathf.InverseLerp(_minScale,_maxScale, _grabbingGrip.localScale.x);
        float angle = Mathf.Lerp(_startAngle, _endAngle, _transitionCurve.Evaluate(rotateValue));
        _tablet.GetComponent<RotationConstraint>().rotationOffset = new Vector3(angle, 0, 0);
    }
}
