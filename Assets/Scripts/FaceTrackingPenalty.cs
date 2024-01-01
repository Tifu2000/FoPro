using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FaceTrackingPenalty : MonoBehaviour
{
    [SerializeField] AudioSource _lisa;
    [SerializeField] float _maxTimeWrongFacialExpression, _timeInterval;
    private float _currentTimeWrongFacialExpression;
    private int _localWrongFace;
    private FaceTest _faceTest;

    private void Start()
    {
        _faceTest= GetComponent<FaceTest>();
        _currentTimeWrongFacialExpression = 0f;
    }
    public void checkFacialTracking(int _wrongFace) {
        if (_wrongFace != 0)
        {
            _localWrongFace = _wrongFace;
            StartCoroutine(facialTrackingCoroutine());
        }
    }

    private IEnumerator facialTrackingCoroutine() { 
        while(_lisa.isPlaying) {
            if (_faceTest.playerExpression() == _localWrongFace) {
                _currentTimeWrongFacialExpression += _timeInterval;
            }
            yield return new WaitForSecondsRealtime(_timeInterval);
        }
        if (_currentTimeWrongFacialExpression == _maxTimeWrongFacialExpression)
        {
            penalizePlayer();
        }
        else {
            rewardPlayer();
        }
        _currentTimeWrongFacialExpression = 0f;
    }

    private void penalizePlayer() {
        GetComponent<TrustBarManager>().addTrust(2.5f);
    }

    private void rewardPlayer() {
        GetComponent<TrustBarManager>().reduceTrust(2.5f);
    }
}
