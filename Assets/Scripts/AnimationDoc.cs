using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationDoc : MonoBehaviour
{
    private Animator _animationDocPreBoss;
    [SerializeField] private AudioSource _prebossaudio;
    [SerializeField] private GameObject _canvas;
    [SerializeField] private TriggerEnd _triggerEnd;
    private bool _talkMovement = false;
    private bool _audioHasFinished = false;
    [SerializeField] private SkinnedMeshRenderer _professorMesh;
    private float _runforthislong = 3.5f;
    private bool _startedEnd = false;

    void Start()
    {
        _animationDocPreBoss = GetComponent<Animator>();
        _prebossaudio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(_animationDocPreBoss != null && _prebossaudio != null)
        {
            //kleines Toleranzfenster für die Audio
            float timeTolerance = 0.1f;

            if (_prebossaudio.isPlaying && Mathf.Abs(_prebossaudio.time - 0.0f) < timeTolerance)
            {
                _animationDocPreBoss.SetTrigger("Talking");
            }
            if (_prebossaudio.isPlaying && Mathf.Abs(_prebossaudio.time - 5.10f) < timeTolerance)
            {
                _animationDocPreBoss.SetTrigger("ScaredReact");
            }
            if (_prebossaudio.isPlaying && Mathf.Abs(_prebossaudio.time - 16.0f) < timeTolerance)
            {
                transform.rotation = Quaternion.Euler(90f,-90f, 0f);
                _animationDocPreBoss.SetTrigger("Running");
                StartCoroutine(StartRunning());
            }
            if (!_prebossaudio.isPlaying && !_startedEnd)
            {
                _startedEnd = true;
                _triggerEnd.triggerEnd();
            }
            if (_talkMovement == false && _audioHasFinished == false)
            {
                StartCoroutine(MouthMovement());
            }

        }
    }



    private IEnumerator StartRunning() {
        while (_runforthislong >= 0f)
        {
            transform.position += new Vector3(-0.06f, 0, 0);
            _runforthislong -= 0.1f;
            yield return new WaitForSeconds(0.1f);
        }
    }
    private IEnumerator MouthMovement()
    {
        _talkMovement = true;
        // Gradually open the mouth
        for (float i = 0.0f; i <= 100f; i += 50f)
        {
            _professorMesh.SetBlendShapeWeight(0, i);
            yield return new WaitForSeconds(0.1f);
        }

        // Slowly close the mouth
        for (float i = 100f; i >= 0f; i -= 50f)
        {
            _professorMesh.SetBlendShapeWeight(0, i);
            yield return new WaitForSeconds(0.1f);
        }
        _talkMovement = false;
    }
}

