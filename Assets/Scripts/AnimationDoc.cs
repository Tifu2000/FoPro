using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationDoc : MonoBehaviour
{
    private Animator _animationDocPreBoss;
    [SerializeField] private AudioSource _prebossaudio;
    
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
                transform.rotation = Quaternion.Euler(0f, -90f, 0f);
                _animationDocPreBoss.SetTrigger("Running");
            }
            if (!_prebossaudio.isPlaying)
            {
                if (!UnityEngine.SceneManagement.SceneManager.GetSceneByName("Scenes/BossStage").isLoaded)
                {
                    UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/BossStage");
                }
            }

        }
    }
}

