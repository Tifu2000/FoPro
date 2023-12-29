using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;

    public static event Action OnAudioFinished;

    // Start is called before the first frame update
    void Start()
    {
        //_animator = GetComponent<Animator>();
        AnimationManager.OnIntroStarted += PlayIntroAudio;
        AnimationManager.OnFightIntroStarted += PlayFightActivatedAudio;
    }

    // Update is called once per frame
    void Update()
    {
        if (!_audioSource.isPlaying)
        {
            OnAudioFinished?.Invoke();
        }
    }

    public void PlayIntroAudio()
    {
        _audioSource.Play();
        Debug.Log("AudioManager spielt");
    }

    public void PlayFightActivatedAudio()
    {
        // _audioSource.Play();
        Debug.Log("AudioManager spielt");
    }
}
