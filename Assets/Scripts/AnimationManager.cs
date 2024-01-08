using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class AnimationManager : MonoBehaviour
{
    public static event Action OnIntroStarted;
    public static event Action OnFortschrittStarted;
    public static event Action OnEndStarted;
    public static event Action OnFightIntroStarted;
    public static event Action OnArmAnimation;
    [SerializeField] private GameObject _canvas;
    [SerializeField] private GameObject _tablet;
    private Animator _animator;
    private bool _audioplayed = false;
    private bool _arms = true;
    private bool _fortschritt = false;

    private IEnumerator coroutine;

    //muss hier noch andere Überprüfung eingebaut werden ob fight enabled
    //private bool _fightactivated = true;

    // Start is called before the first frame update
    void Start()
    {
        _animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (_animator.GetCurrentAnimatorStateInfo(0).IsName("BasicMotions@Talk01") && !_audioplayed)
        {
            
            OnIntroStarted?.Invoke();
            Debug.Log("Event wird invoked");
            AudioManager.OnBeginAudioFinished += StopAnimation;
            AudioManager.OnFortschrittAudioFinished += GestureAnimation;
            AudioManager.OnEndAudioFinished += EnableCanvas;
            AudioManager.OnEndAudioFinished += PointAnimation;
            _audioplayed = true;
        }
    }

    public void StopAnimation()
    {
        //_animator.enabled = false;
        if (_arms)
        {
            ArmAnimation();
            _arms = false;
        }
        
    }

    public void EnableCanvas() {
        Debug.Log("In Enable Canvas!");
        _canvas.SetActive(true);
    }

    private void disableTablet()
    {
        _tablet.SetActive(false);
    }

    public void ArmAnimation()
    {
        _fortschritt = true;
        coroutine = PlayNextAnimation("ArmGesture");
        StartCoroutine(coroutine);
        _tablet.SetActive(true);
    }

    public void GestureAnimation()
    {
        coroutine = PlayNextAnimation("ArmGesture");
        StartCoroutine(coroutine);
        _tablet.SetActive(true);
    }

    public void PointAnimation()
    {
        coroutine = PlayNextAnimation("PointGesture");
        StartCoroutine(coroutine);
    }

    private void ContinueAnimation()
    {
        Debug.Log("Continue Animation");
        disableTablet();
        _animator.Play("BasicMotions@Talk01");
        if (_fortschritt)
        {
            _fortschritt = false;
            OnFortschrittStarted?.Invoke();
        }
        else
        {
            OnEndStarted?.Invoke();
        }
    }

    IEnumerator PlayNextAnimation(String _animationClip)
    {
        _animator.enabled = true;
        _animator.Play(_animationClip);
        yield return new WaitForSeconds(6f);
        ContinueAnimation();
    }

    public void OnDisable()
    {
        AudioManager.OnBeginAudioFinished -= StopAnimation;
        AudioManager.OnBeginAudioFinished -= ArmAnimation;
        AudioManager.OnFortschrittAudioFinished -= ArmAnimation;
        AudioManager.OnEndAudioFinished -= EnableCanvas;
        AudioManager.OnEndAudioFinished -= PointAnimation;
    }
   
}
