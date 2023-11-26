using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LayerSwitcher : MonoBehaviour
{
    [SerializeField] private Transform _camera;
    [SerializeField] private Transform _headset;

    [SerializeField] private int normalLayer;
    [SerializeField] private int frontLayer;

    private bool front;

    void Update()
    {
        Vector3 playerToCam = (_camera.position - _headset.position).normalized;
        Vector3 playerToObject = (transform.position - _headset.position).normalized;
        float dot = Vector3.Dot(playerToCam, playerToObject);

        bool newFront = dot > 0;
        if (newFront != front)
        {
            front = newFront;
            SetlayerRecursive(transform, front ? frontLayer : normalLayer);
        }
    }

    private void SetlayerRecursive(Transform t, int layer)
    { 
        t.gameObject.layer = layer;

        foreach (Transform child in t)
            SetlayerRecursive(child, layer);
    }
}
