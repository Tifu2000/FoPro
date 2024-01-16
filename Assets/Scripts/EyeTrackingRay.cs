using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EyeTrackingRay : MonoBehaviour
{
    private float _rayDistance = 100.0f;
    private float _rayWidth = 0.01f;
    [SerializeField] private LayerMask _layersToInclude;
    private bool _hasEyeContact = false;
    private Color _rayDefault = Color.yellow;
    private Color _rayHover = Color.red;
    private LineRenderer _lineRenderer;
    OVRPose tracker = OVRManager.tracker.GetPose();


    // Start is called before the first frame update
    void Start()
    {
        _lineRenderer = GetComponent<LineRenderer>();
        SetupRay();
    }

    private void SetupRay() {
        _lineRenderer.useWorldSpace = false;
        _lineRenderer.positionCount = 2;
        _lineRenderer.startWidth = _rayWidth;
        _lineRenderer.startColor = _rayDefault;
        _lineRenderer.endColor = _rayHover;
        _lineRenderer.SetPosition(0, tracker.position);
        _lineRenderer.SetPosition(1, new Vector3(tracker.position.x, tracker.position.y, tracker.position.z + _rayDistance));
    }

    private void Update()
    {
    }

    public bool checkEyeContact() {
        RaycastHit hit;

        Vector3 rayCastDirection = transform.TransformDirection(Vector3.forward) * _rayDistance;

        if (Physics.Raycast(transform.position, rayCastDirection, out hit, Mathf.Infinity, _layersToInclude))
        {

            _hasEyeContact = true;

        }
        else {
            _hasEyeContact = false;
        }
        return _hasEyeContact;
    }
}
