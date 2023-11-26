using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FilmingCameraMover : MonoBehaviour
{
    [Header("Refferences")]
    [SerializeField] TrackerTCPServer Server;
    [SerializeField] private Transform _otherTracker;
    [SerializeField] private Transform _cameraFrontRefference;
    [SerializeField] private Transform _leftOculusController;
    [SerializeField] private Transform _relativeOffsetter;

    [Header("Smoothing")]
    [SerializeField] private float _rotateSpeed;
    [SerializeField] private float _moveSpeed;

    [Header("Offset")]
    [SerializeField] private Vector3 _positionOffset;
    [SerializeField] private Vector3 _rotationOffset;

    private Vector3 pos;
    private Quaternion rot;

    void Update()
    {
        Vector3 targetPos = Server._recievedCameraPos;
        float dist = Vector3.Distance(pos, targetPos);
        pos = Vector3.MoveTowards(pos, targetPos, Time.deltaTime * dist * _moveSpeed);

        transform.localPosition = pos + _positionOffset;

        Quaternion targetRotation = Quaternion.Euler(Server._recievedCameraRot + _rotationOffset);
        float angle = Quaternion.Angle(rot, targetRotation);
        rot = Quaternion.RotateTowards(rot, targetRotation,Time.deltaTime*angle* _rotateSpeed);

        transform.localRotation = rot;

        _otherTracker.transform.localPosition = Server._otherRecievedCameraPos;

        /*if (Input.GetKeyDown(KeyCode.Space))
        {
            if (_positionOffset == Vector3.zero)
            {
                Vector3 delta = _leftOculusController.position - _cameraFrontRefference.position;
                _positionOffset = delta;
            }
            else
            {
                _positionOffset = Vector3.zero;
            }
        }
        */
    }
}
