using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource _beginAudio;
    [SerializeField] private AudioSource _fortschrittAudio;
    [SerializeField] private AudioSource _endAudio;

    public static event Action OnBeginAudioFinished;
    public static event Action OnFortschrittAudioFinished;
    public static event Action OnEndAudioFinished;
    public static event Action OnNewAnimation;

    private bool _fortschritt = false;
    private bool _begin = true;
    private bool _end = false;


    // Start is called before the first frame update
    void Start()
    {
        //_animator = GetComponent<Animator>();
        AnimationManager.OnIntroStarted += PlayIntroAudio;
        AnimationManager.OnFortschrittStarted += PlayFortschrittAudio;
        AnimationManager.OnEndStarted += PlayEndAudio;
        AnimationManager.OnFightIntroStarted += PlayFightActivatedAudio;
    }

    // Update is called once per frame
    void Update()
    {
        if (!_beginAudio.isPlaying && _begin)
        {
            OnBeginAudioFinished?.Invoke();
        }

        else if (!_fortschrittAudio.isPlaying && _fortschritt)
        {
            OnFortschrittAudioFinished?.Invoke();
            _fortschritt = false;
            Debug.Log("Hier soll Fortschritt invoked werden.");
        }

        else if (!_endAudio.isPlaying && _end)
        {
            OnEndAudioFinished?.Invoke();
            _end = false;
            Debug.Log("Hier soll Ende invoked werden.");
        }


    }

    public void PlayIntroAudio()
    {
        _beginAudio.Play();
        Debug.Log("AudioManager spielt");
    }


    public void PlayFortschrittAudio()
    {
        _fortschrittAudio.Play();
        _fortschritt = true;
        _begin = false;
        Debug.Log("Fortschritt spielt");
    }

    public void PlayEndAudio()
    {
        _endAudio.Play();
        _end = true;
        _fortschritt = false;
        Debug.Log("Ende spielt");
    }

    public void PlayFightActivatedAudio()
    {
        // _audioSource.Play();
        Debug.Log("AudioManager spielt");
    }
}
