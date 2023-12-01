using Meta.WitAi;
using Meta.WitAi.Json;
using Oculus.Voice;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System;
using static Persona;

[RequireComponent(typeof(CharacterManager), typeof(AudioPlayer))]
public class ConversationDecider : MonoBehaviour
{
    [SerializeField] private AppVoiceExperience _voiceDetection;
    [SerializeField] private TabletProgressUI _tabletProgress;
    private AudioPlayer _audioPlayer;

    public Question NextQuestion => _persona.categories[_currentCategory].questions.FirstOrDefault(x => !x.Answered);

    private Persona _persona;
    [SerializeField] private int _currentCategory = 0;

    //Event erstellen
    public static event Action OnQuestionAsked;

    void Awake()
    {
        _tabletProgress.gameObject.SetActive(false);
        _voiceDetection.VoiceEvents.OnResponse.AddListener(OnWitResponse);
        _audioPlayer = GetComponent<AudioPlayer>();
        _audioPlayer.OnAudioEnded.AddListener(OnStoppedTalking);
    }

    public void StartSession()
    {
        _persona = GetComponent<CharacterManager>().SelectedPersona;
        _tabletProgress.SetCategories(_persona);
        _tabletProgress.gameObject.SetActive(true);
        _currentCategory = 0;
    }

    private void OnWitResponse(WitResponseNode response)
    {
        string intent = response.GetIntentName();
        print(intent);

        if (intent != "")
        {
            if (_persona.GetQuestion(intent, out Category category, out Question question))
            {
                int categroyIndex = System.Array.IndexOf(_persona.categories, category);

                if (question.severity.Equals("NH")){
                    Debug.Log("Asked a Non-Heavy Question");
                }

                if (question.severity.Equals("H")) {
                    Debug.Log("Asked a Heavy Question");
                }

                if (question.Answered)
                {
                    Debug.Log("Question already answered");
                }
                else
                {
                    _tabletProgress.AddQuestionComplete(categroyIndex);
                    //Event soll aufgerufen werden im else Fall
                    //OnQuestionAsked?.Invoke();

                }
                
                question.SetAnswered();
                PlayAnswer(question);
            }
        }
        else
        {
            Debug.LogError("No intent found. Transcription:" + response.GetTranscription());
            _audioPlayer.PlayAudio("Unknown");
        }
    }

    private void PlayAnswer(Question question)
    {
        Debug.Log("Answer:"+question.soundName);
        _audioPlayer.PlayAudio(question.soundName);
    }

    private void OnStoppedTalking()
    { 
        TabletUI.Singleton.OnAvatarStoppedTalking();

        if (_persona.categories[_currentCategory].IsComplete)
        {
            _currentCategory++;
            _tabletProgress.StartNextProgressAnimation();
        }
    }

    private void Update(){
        if(Input.GetKeyDown(KeyCode.P)){
            OnQuestionAsked?.Invoke();
        }
    }
}