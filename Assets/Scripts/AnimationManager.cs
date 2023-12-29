using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class AnimationManager : MonoBehaviour
{
    public static event Action OnIntroStarted;
    public static event Action OnFightIntroStarted;
    [SerializeField] private GameObject _canvas;
    private Animator _animator;
    private bool _audioplayed = false;
    //muss hier noch andere Überprüfung eingebaut werden ob fight enabled
    private bool _fightactivated = true;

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
            AudioManager.OnAudioFinished += StopAnimation;
            AudioManager.OnAudioFinished += IdleAnimation;
            AudioManager.OnAudioFinished += EnableCanvas;
            _audioplayed = true;
        }

        if (_fightactivated)
        {
            OnFightIntroStarted?.Invoke();

        }
    }

    public void StopAnimation()
    {
        _animator.enabled = false;

    }

    public void EnableCanvas() {
        _canvas.SetActive(true);
    }
    public void IdleAnimation()
    {
        _animator.enabled = true;
        _animator.Play("BasicMotions@Idle02");
    }
    public void OnDisable()
    {
        AudioManager.OnAudioFinished -= StopAnimation;
        AudioManager.OnAudioFinished -= IdleAnimation;
        AudioManager.OnAudioFinished -= EnableCanvas;
    }
    private void Awake()
    {
       
    }
}
