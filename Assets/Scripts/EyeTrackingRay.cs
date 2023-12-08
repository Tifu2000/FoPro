using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EyeTrackingRay : MonoBehaviour
{
    private float _rayDistance = 5.0f;
    private float _rayWidth = 0.01f;
    [SerializeField] private LayerMask _layersToInclude;
    private Color _rayDefault = Color.yellow;
    private Color _rayHover = Color.red;
    private LineRenderer _lineRenderer;
    private List<EyeInteractable> eyeInteractables = new List<EyeInteractable>();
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

    /*private void FixedUpdate()
    {
        RaycastHit hit;

        Vector3 rayCastDirection = transform.TransformDirection(Vector3.forward) * _rayDistance;

        if (Physics.Raycast(transform.position, rayCastDirection, out hit, Mathf.Infinity, _layersToInclude))
        {
            UnSelect();
            _lineRenderer.startColor = _rayHover;
            _lineRenderer.endColor = _rayHover;
            var eyeInteractable = hit.transform.GetComponent<EyeInteractable>();
            eyeInteractables.Add(eyeInteractable);
            eyeInteractable.IsHovered = true;

        }
        else {
            _lineRenderer.startColor = _rayDefault;
            _lineRenderer.endColor = _rayDefault;
            UnSelect(true);
        }
    }*/

    private void UnSelect(bool clear = false) {
        foreach (var interactable in eyeInteractables) {
            interactable.IsHovered = false;
        }
        if (clear) {
            eyeInteractables.Clear();
        }
    
    }
}
