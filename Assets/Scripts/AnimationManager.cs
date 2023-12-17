using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class AnimationManager : MonoBehaviour
{
    public static event Action OnIntroStarted;
    private Animator _animator;
    private bool _audioplayed = false;
    private bool _introplayed = false;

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
            _audioplayed = true;
            _introplayed = true;
        }
        if (!_animator.GetCurrentAnimatorStateInfo(0).IsName("BasicMotions@Talk01") && _audioplayed)
        {
            _animator.Play("BasicMotions@Idle02 0");
        }

    }

    public void StopAnimation()
    {
        _animator.enabled = false;
    }
    private void Awake()
    {
       
    }
}
