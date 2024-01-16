using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationLose : MonoBehaviour
{
    private Animator _animationDocLose;
    private bool _talkMovement = false;
    private bool _audioHasFinished = false;
    [SerializeField] private AudioSource _loseaudio;
    [SerializeField] private SkinnedMeshRenderer _professorMesh;
    [SerializeField] private GameObject _buttonUI;

    // Start is called before the first frame update
    void Start()
    {
        _animationDocLose = GetComponent<Animator>();
        _loseaudio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (_animationDocLose != null && _loseaudio != null)
        {
            float timeTolerance = 0.1f;
            if (_loseaudio.isPlaying && Mathf.Abs(_loseaudio.time - 0.0f) < timeTolerance)
            {
                _animationDocLose.SetTrigger("Headshake");
            }
            if (_loseaudio.isPlaying && Mathf.Abs(_loseaudio.time - 2.0f) < timeTolerance)
            {
                _animationDocLose.SetTrigger("Talk");
            }
            if (_talkMovement == false && _audioHasFinished == false)
            {
                StartCoroutine(MouthMovement());
            }
            if (!_loseaudio.isPlaying)
            {
                _audioHasFinished = true;
                _animationDocLose.SetTrigger("Idle");
                //_buttonUI.SetActive(true);
            }
        }

    }

    private IEnumerator MouthMovement()
    {
        _talkMovement = true;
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
        _talkMovement = false;
    }
}
