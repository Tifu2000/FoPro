using Meta.WitAi;
using Meta.WitAi.Json;
using Oculus.Voice;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System;
using static Persona;
using System.Collections;

[RequireComponent(typeof(CharacterManager), typeof(AudioPlayer))]
public class ConversationDecider : MonoBehaviour
{
    [SerializeField] private AppVoiceExperience _voiceDetection;
    [SerializeField] private TabletProgressUI _tabletProgress;
    [SerializeField] private EyeTrackingRay _playerEyes;
    private PausePenaltyManager _pausePenaltyManager;
    private AudioPlayer _audioPlayer;
    private FaceTest _faceTest;

    public Question NextQuestion => _persona.categories[_currentCategory].questions.FirstOrDefault(x => !x.Answered);

    private Persona _persona;
    private TrustBarManager _trustBar;
    [SerializeField] private int _currentCategory = 0;
    [SerializeField] private AudioSource _audioSource;
    private bool _hasSucceededEyeTracking,_hasFailedFacialTracking = false;
    private bool _lisaIsTakling = false;
    private bool _sessionHasStarted = false;
    private bool _countingDown = false;
    private int _currentWrongFacialExpression;

    //Event erstellen
    public static event Action OnQuestionAsked;

    void Awake()
    {
        _tabletProgress.gameObject.SetActive(false);
        _voiceDetection.VoiceEvents.OnResponse.AddListener(OnWitResponse);
        _audioPlayer = GetComponent<AudioPlayer>();
        _audioPlayer.OnAudioEnded.AddListener(OnStoppedTalking);
        _trustBar = GetComponent<TrustBarManager>();
        _pausePenaltyManager= GetComponent<PausePenaltyManager>();
        _faceTest = GetComponent<FaceTest>();
    }

    private void FixedUpdate()
    {
        if (_sessionHasStarted == true) {
            if (_audioSource.isPlaying)
            {
                _lisaIsTakling = true;
            }
            else {
                _lisaIsTakling = false;
            }
        }
        if (!_lisaIsTakling && !_countingDown && _sessionHasStarted) {
            _pausePenaltyManager.resetTimer();
            _countingDown = true;
        }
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
        _countingDown = false;
        _pausePenaltyManager.stopTimer();

        if (intent != "")
        {
            if (_persona.GetQuestion(intent, out Category category, out Question question))
            {
                int categroyIndex = System.Array.IndexOf(_persona.categories, category);
                int severity = prepareSeverity(question);
                _currentWrongFacialExpression = question.wrongFacialExpression;

                if (severity == 1 && !_trustBar.isinHeavy())
                {
                    _trustBar.reduceTrust(10);
                }
                else {
                    if (question.Answered)
                    {
                        if (severity == 0) {_trustBar.reduceTrust(5f);} else {_trustBar.reduceTrust(10f);}
                    }
                    else
                    {
                        //TODO:Insert detection for Eyecontact and Facial Expression
                        _trustBar.addTrust(10);
                        _tabletProgress.AddQuestionComplete(categroyIndex);
                        OnQuestionAsked?.Invoke();
                        question.SetAnswered();
                        PlayAnswer(question);
                        StartCoroutine(startFacialTracking());
                        _sessionHasStarted = true;
                    }
                }
            }
        }
        else
        {
            Debug.LogError("No intent found. Transcription:" + response.GetTranscription());
            _audioPlayer.PlayAudio("Unknown");
        }
    }

    private IEnumerator checkLisaTalking() {
        while (_audioSource.isPlaying) { 
                    
        }
        _pausePenaltyManager.resetTimer();
        yield return null;
    }
    private IEnumerator startFacialTracking() {
        if (_currentWrongFacialExpression == 0) {
            _hasFailedFacialTracking = true; //Dont Check for Facial Tracking
        }
        while (_audioSource.isPlaying)
        {
            if (!_hasSucceededEyeTracking && !_hasFailedFacialTracking)
            {
                if (!_hasSucceededEyeTracking && _playerEyes.checkEyeContact())
                {
                    _hasSucceededEyeTracking = true;
                    checkEyeContact();
                }
                if (!_hasFailedFacialTracking)
                {
                    checkFacialTracking();
                }
                yield return null;
            }
            yield break;
        }
        checkEyeContact();
        _hasSucceededEyeTracking = false;
        _hasFailedFacialTracking = false;
    }

    private int prepareSeverity(Question question) {
        if (question.severity.Equals("NH")){
            return 0;
        }
        if (question.severity.Equals("H")) { 
            return 1; 
        }
        if (question.severity.Equals("MH")){
            return UnityEngine.Random.Range(0, 2);
        }
        return 0;
    }

    private void checkEyeContact() {
        if (_playerEyes.checkEyeContact())
        {
            _trustBar.addTrust(2.5f);
            Debug.Log("Looked at Lisa");
        }
        else {
            _trustBar.reduceTrust(2.5f);
            Debug.Log("Didnt look at Lisa");
        }
    
    }

    private void checkFacialTracking() {
        if (_currentWrongFacialExpression == _faceTest.playerExpression()) {
            _trustBar.reduceTrust(2.5f);
            Debug.Log("Wrong Facial Expression");
            _hasFailedFacialTracking = true;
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