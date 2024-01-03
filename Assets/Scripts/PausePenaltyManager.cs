using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PausePenaltyManager : MonoBehaviour
{
    [SerializeField] private float pauseTime;
    private float _currentTime;
    private bool _countTime;
    TrustBarManager trustBarManager;
    [SerializeField] private Image _sad;
    [SerializeField] private TextMeshProUGUI _redepause;
    [SerializeField] private AudioClip _pausePenaltyClip;
    [SerializeField] private AudioSource _lisaVoice;


    private void Awake()
    {
        _countTime = false;
        trustBarManager = GetComponent<TrustBarManager>();
        _sad.enabled = false;
        _redepause.enabled = false;
    }

    private void FixedUpdate()
    {
        if (_countTime)
        {
            _currentTime += Time.fixedDeltaTime;
        }
        if(_currentTime >= pauseTime)
        {
            penalizePlayer();
        }
    }
    public void resetTimer() {
        _currentTime = 0;
        _countTime = true;
    }

    public void stopTimer() {
        _countTime = false;
    }

    private void penalizePlayer() {
        trustBarManager.reduceTrust(5f);
        StartCoroutine(PopUp(_sad, 4, _redepause));
        _lisaVoice.clip = _pausePenaltyClip;
        _lisaVoice.Play();
        Debug.Log("Penalty after 10 seconds");
        resetTimer();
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
