using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class EyeTrackingPenalty : MonoBehaviour
{
    [SerializeField] private float haveToLookAtLisaForThisLong;
    [SerializeField] private AudioSource _lisa;
    [SerializeField] private EyeTrackingRay _eyeTracking;
    private float _lookedAtLisaForThisLong;

    public void checkEyeTracking() {
        StartCoroutine(eyeTrackingPenaltyCoroutine());
    }

    private IEnumerator eyeTrackingPenaltyCoroutine() {
        while (_lisa.isPlaying) {
            if (_eyeTracking.checkEyeContact()) {
                _lookedAtLisaForThisLong += Time.deltaTime;
            }
            yield return null;
        }
        if (_lookedAtLisaForThisLong >= haveToLookAtLisaForThisLong)
        {
            rewardPlayer();
        }
        else {
            penalizePlayer();
        }
    }

    private void rewardPlayer() {
        GetComponent<TrustBarManager>().addTrust(2.5f);
    }

    private void penalizePlayer() {
        GetComponent<TrustBarManager>().reduceTrust(2.5f);
    }
}
