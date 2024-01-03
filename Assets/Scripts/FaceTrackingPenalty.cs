using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FaceTrackingPenalty : MonoBehaviour
{
    [SerializeField] AudioSource _lisa;
    [SerializeField] float _maxTimeWrongFacialExpression;
    [SerializeField] private Image _sad;
    [SerializeField] private TextMeshProUGUI _wrongFace;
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
                _currentTimeWrongFacialExpression += Time.deltaTime;
            }
            yield return null;
        }
        if (_currentTimeWrongFacialExpression >= _maxTimeWrongFacialExpression)
        {
            penalizePlayer();
        }
        else {
            rewardPlayer();
        }
        _currentTimeWrongFacialExpression = 0f;
    }

    private void penalizePlayer() {
        Debug.Log("Wrong Face");
        StartCoroutine(PopUp(_sad, 4, _wrongFace));
        GetComponent<TrustBarManager>().reduceTrust(2.5f);
    }

    private void rewardPlayer() {
        GetComponent<TrustBarManager>().addTrust(2.5f);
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
