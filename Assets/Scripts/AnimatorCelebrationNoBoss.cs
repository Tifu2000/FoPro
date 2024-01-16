using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorCelebrationNoBoss : MonoBehaviour

{
    private Animator _animationDocCelebration;
    private bool _talkMovement = false;
    private bool _audioHasFinished = false;
    [SerializeField] private AudioSource _celebaudio;
    [SerializeField] private SkinnedMeshRenderer _professorMesh;
    [SerializeField] private GameObject _buttonUI;

    // Start is called before the first frame update
    void Start()
    {
        _animationDocCelebration = GetComponent<Animator>();
        _celebaudio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(_animationDocCelebration != null && _celebaudio != null)
        {
            float timeTolerance = 0.1f;
            if (_celebaudio.isPlaying && Mathf.Abs(_celebaudio.time - 0.0f) < timeTolerance )
            {
                _animationDocCelebration.SetTrigger("Clap");
            }
            if (_celebaudio.isPlaying && Mathf.Abs(_celebaudio.time - 2.0f) < timeTolerance)
            {
                _animationDocCelebration.SetTrigger("Talk");
            }
            if (_celebaudio.isPlaying && Mathf.Abs(_celebaudio.time - 3.86f) < timeTolerance)
            {
                _animationDocCelebration.SetTrigger("Point");
            }
           
            if (_talkMovement == false && _audioHasFinished == false)
            {
                StartCoroutine(MouthMovement());
            }
            if (!_celebaudio.isPlaying)
            {
                _audioHasFinished = true;
                _animationDocCelebration.SetTrigger("Idle");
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
