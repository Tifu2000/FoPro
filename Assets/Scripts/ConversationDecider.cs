using Meta.WitAi;
using Meta.WitAi.Json;
using Oculus.Voice;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System;
using UnityEngine.UI;
using TMPro;
using static UnityEngine.GraphicsBuffer;
using static Persona;
using System.Collections;

[RequireComponent(typeof(CharacterManager), typeof(AudioPlayer))]
public class ConversationDecider : MonoBehaviour
{
    [SerializeField] private AppVoiceExperience _voiceDetection;
    [SerializeField] private TabletProgressUI _tabletProgress;
    [SerializeField] private Image _smile;
    [SerializeField] private Image _sad;
    [SerializeField] private TextMeshProUGUI _doppelt;
    [SerializeField] private TextMeshProUGUI _heavy;
    [SerializeField] private TextMeshProUGUI _wrongFace;
    [SerializeField] private TextMeshProUGUI _noeyeContact;
    [SerializeField] private TextMeshProUGUI _eyeContact;
    [SerializeField] private TextMeshProUGUI _richtigeFrage;
    private PausePenaltyManager _pausePenaltyManager;
    private AudioPlayer _audioPlayer;
    private EyeTrackingPenalty _eyeTrackingPenalty;
    private FaceTrackingPenalty _faceTrackingPenalty;

    public Question NextQuestion => _persona.categories[_currentCategory].questions.FirstOrDefault(x => !x.Answered);

    private Persona _persona;
    private TrustBarRework _trustBar;
    private ProgressionBarManager _progressBar;
    [SerializeField] private int _currentCategory = 0;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _repeatedQuestion1;
    [SerializeField] private AudioClip _repeatedQuestion2;
    [SerializeField] private AudioClip _HinNH;
    private bool _lisaIsTakling = false;
    private bool _sessionHasStarted = false;
    private bool _countingDown = false;

    //Event erstellen
    public static event Action OnQuestionAsked;

    void Awake()
    {
        _progressBar = GetComponent<ProgressionBarManager>();
        _tabletProgress.gameObject.SetActive(false);
        _voiceDetection.VoiceEvents.OnResponse.AddListener(OnWitResponse);
        _audioPlayer = GetComponent<AudioPlayer>();
        _audioPlayer.OnAudioEnded.AddListener(OnStoppedTalking);
        _trustBar = GetComponent<TrustBarRework>();
        _smile.enabled = false;
        _sad.enabled = false;
        _doppelt.enabled = false;
        _heavy.enabled = false;
        _wrongFace.enabled = false;
        _eyeContact.enabled = false;
        _noeyeContact.enabled = false;
        _richtigeFrage.enabled = false;
        _pausePenaltyManager= GetComponent<PausePenaltyManager>();
        _eyeTrackingPenalty = GetComponent<EyeTrackingPenalty>();
        _faceTrackingPenalty = GetComponent<FaceTrackingPenalty>();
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

                if (severity == 1 && !_trustBar.isinHeavy())
                {
                    _trustBar.reduceTrust(10);
                    _audioSource.clip = _HinNH;
                    _audioSource.Play();
                    StartCoroutine(PopUp(_sad, 4, _heavy));
                    //Heavy Frage aber nicht Heavy Bereich
                }
                else {
                    if (question.Answered)
                    {
                        StartCoroutine(PopUp(_sad, 4, _doppelt));
                        int temp = UnityEngine.Random.Range(0, 2);
                        if (temp == 0)
                        {
                            _audioSource.clip = _repeatedQuestion1;
                        }
                        else {
                            _audioSource.clip = _repeatedQuestion2;
                        }
                        if (severity == 0) {_trustBar.reduceTrust(5f);
                            _audioSource.Play();
                            //Frage doppelt
                        } else {_trustBar.reduceTrust(10f);
                            _audioSource.Play();
                            //Frage doppelt
                        }
                    }
                    else
                    {
                        _trustBar.addTrust(10);
                        _progressBar.addProgress();
                        StartCoroutine(PopUp(_smile, 4, _richtigeFrage));
                        _tabletProgress.AddQuestionComplete(categroyIndex);
                        OnQuestionAsked?.Invoke();
                        question.SetAnswered();
                        PlayAnswer(question);
                        if (!(question.intention == "saying_hello"))
                        {
                            _eyeTrackingPenalty.checkEyeTracking();
                        }
                        _faceTrackingPenalty.checkFacialTracking(question.wrongFacialExpression);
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