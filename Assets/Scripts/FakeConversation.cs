using Meta.WitAi.Json;
using Oculus.Voice;
using Unity.VisualScripting;
using UnityEngine;

public class FakeConversation : MonoBehaviour
{
    [SerializeField] private AppVoiceExperience _voiceDetection;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private Answer[] _answers;
    [SerializeField] private int _currentAnswer;

    private void Awake()
    {
        _voiceDetection.VoiceEvents.OnResponse.AddListener(OnWitResponse);
    }

    private void OnWitResponse(WitResponseNode response)
    {
        if (_currentAnswer >= _answers.Length)
            return;

        _audioSource.clip = _answers[_currentAnswer].clip;
        _audioSource.Play();

        _currentAnswer++;
    }

    [System.Serializable]
    private struct Answer
    {
        public AudioClip clip;
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space)) 
        {
            if (_currentAnswer >= _answers.Length)
                return;

            _audioSource.clip = _answers[_currentAnswer].clip;
            _audioSource.Play();

            _currentAnswer++;
        }
    
    }
}
