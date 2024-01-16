using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class EyeTrackingPenalty : MonoBehaviour
{
    [SerializeField] private float haveToLookAtLisaForThisLong;
    [SerializeField] private AudioSource _lisa;
    [SerializeField] private EyeTrackingRay _eyeTracking;
    [SerializeField] private Image _smile;
    [SerializeField] private Image _sad;
    [SerializeField] private TextMeshProUGUI _noeyeContact;
    [SerializeField] private TextMeshProUGUI _eyeContact;
    private float _lookedAtLisaForThisLong;

    public void checkEyeTracking() {
        StartCoroutine(eyeTrackingPenaltyCoroutine());
    }

    private IEnumerator eyeTrackingPenaltyCoroutine() {
        while (_lisa.isPlaying) {
            if (_eyeTracking.checkEyeContact()) {
                _lookedAtLisaForThisLong += Time.deltaTime;
                Debug.Log(_lookedAtLisaForThisLong);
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
        _lookedAtLisaForThisLong = 0;
    }

    private void rewardPlayer() {
        StartCoroutine(PopUp(_smile, 4, _eyeContact));
        GetComponent<TrustBarManager>().addTrust(2.5f);
    }

    private void penalizePlayer() {
        StartCoroutine(PopUp(_sad, 4, _noeyeContact));
        GetComponent<TrustBarManager>().reduceTrust(2.5f);
    }

    IEnumerator PopUp(Image _popUp, float delay, TextMeshProUGUI _text)
    {
        _popUp.enabled = true;
        _text.enabled = true;
        _popUp.color = new Color(_popUp.color.r, _popUp.color.b, _popUp.color.g, 1.0f);
        _text.color = new Color(_popUp.color.r, _popUp.color.b, _popUp.color.g, 1.0f);
        yield return new WaitForSeconds(delay);
        for (float alpha = 1.0f; alpha > 0.0f; alpha -= Time.deltaTime)
        {
            _popUp.color = new Color(_popUp.color.r, _popUp.color.b, _popUp.color.g, alpha);
            _text.color = new Color(_popUp.color.r, _popUp.color.b, _popUp.color.g, alpha);
            yield return null;
        }
    }
}
