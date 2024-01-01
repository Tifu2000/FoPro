using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EyeTrackingPenalty : MonoBehaviour
{
    [SerializeField] private float haveToLookAtLisaForThisLong, _timeInterval;
    [SerializeField] private AudioSource _lisa;
    private EyeTrackingRay _eyeTracking;
    private float _lookedAtLisaForThisLong;


    private void Start()
    {
        _eyeTracking= GetComponent<EyeTrackingRay>();
    }
    public void checkEyeTracking() {
        StartCoroutine(eyeTrackingPenaltyCoroutine());
    }

    private IEnumerator eyeTrackingPenaltyCoroutine() {
        while (_lisa.isPlaying) {
            if (_eyeTracking.checkEyeContact()) {
                _lookedAtLisaForThisLong += _timeInterval;
            }
            yield return new WaitForSecondsRealtime(_timeInterval);
        }
        if (_lookedAtLisaForThisLong >= haveToLookAtLisaForThisLong)
        {
            rewardPlayer();
        }
        else {
            penalizePlayer();
        }
        _lookedAtLisaForThisLong = 0f;
    }

    private void rewardPlayer() {
        GetComponent<TrustBarManager>().addTrust(2.5f);
    }

    private void penalizePlayer() {
        GetComponent<TrustBarManager>().reduceTrust(2.5f);
    }
}
