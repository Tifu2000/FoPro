using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class AnimationManager : MonoBehaviour
{
    public static event Action OnIntroStarted;
    public static event Action OnFortschrittStarted;
    public static event Action OnFortschritt2Started;
    public static event Action OnEndStarted;
    public static event Action OnFightIntroStarted;
    public static event Action OnArmAnimation;
    [SerializeField] private GameObject _canvas;
    [SerializeField] private GameObject _tablet;
    [SerializeField] private GameObject _trustBar;
    [SerializeField] private GameObject _progressBar;
    [SerializeField] private SkinnedMeshRenderer _professorMesh;
    [SerializeField] private GameObject _smileys;
    private Animator _animator;
    private bool _isTalking = true;
    private bool _finishedTalking = false;
    private bool _audioplayed = false;
    private bool _arms = true;
    private bool _fortschritt = false;
    private bool _fortschritt2 = false;
    private bool _end = false;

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
            AudioManager.OnFortschritt2AudioFinished += enableSmileys;
            AudioManager.OnEndAudioFinished += EnableCanvas;
            AudioManager.OnEndAudioFinished += PointAnimation;
            _audioplayed = true;
            if (_isTalking) {
                StartCoroutine(MouthAnimation());
            }
        }
    }

    IEnumerator MouthAnimation()
    {
        while (_isTalking && !_finishedTalking)
        {
            // Gradually open the mouth
            for (float i = 0.0f; i <= 100f; i += 33.3f)
            {
                _professorMesh.SetBlendShapeWeight(0, i);
                yield return new WaitForSeconds(0.1f);
            }

            // Slowly close the mouth
            for (float i = 100f; i >= 0f; i -= 33.3f)
            {
                _professorMesh.SetBlendShapeWeight(0, i);
                yield return new WaitForSeconds(0.1f);
            }
        }
            _professorMesh.SetBlendShapeWeight(0, 0f);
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
        _animator.enabled = false;
        _isTalking = false;
        _finishedTalking = true;
    }

    private void enableSmileys() {
        coroutine = PlayNextAnimation("ArmGesture");
        StartCoroutine(coroutine);
        _smileys.SetActive(true);
        _isTalking = false;
    }

    private void disableTablet()
    {
        _tablet.SetActive(false);
        _trustBar.SetActive(false);
        _progressBar.SetActive(false);
        _smileys.SetActive(false);
        _isTalking = true;
        StartCoroutine(MouthAnimation());
    }

    public void ArmAnimation()
    {
        _fortschritt = true;
        _fortschritt2 = true;
        coroutine = PlayNextAnimation("ArmGesture");
        StartCoroutine(coroutine);
        _tablet.SetActive(true);
        _trustBar.SetActive(true);
        _isTalking = false;
    }

    public void GestureAnimation()
    {
        _end = true;
        coroutine = PlayNextAnimation("ArmGesture");
        if (this != null)
        {
            StartCoroutine(coroutine);
            _tablet.SetActive(true);
            _progressBar.SetActive(true);
            _isTalking = false;
        }    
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
        else if (_fortschritt2) {
            _fortschritt2 = false;
            OnFortschritt2Started?.Invoke();
        }
        else if (_end)
        {
            _end = false;
            OnEndStarted?.Invoke();
        }
        else { _animator.Play("BasicMotions@Idle02 0"); }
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
        AudioManager.OnFortschritt2AudioFinished -= enableSmileys;
        AudioManager.OnEndAudioFinished -= EnableCanvas;
        AudioManager.OnEndAudioFinished -= PointAnimation;
    }
   
}
