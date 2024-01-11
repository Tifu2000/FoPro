using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationBat : MonoBehaviour
{
    private Animator _animationBat;
    [SerializeField] private AudioSource _prebossaudio;
    private float _moveDuration = 5;
    public Vector3 _target = new Vector3(-16.1800003f, 14.8599997f, 62.9700012f);

    private void Start()
    {
        _animationBat = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        float timeTolerance = 0.1f;
        if (_prebossaudio.isPlaying && Mathf.Abs(_prebossaudio.time - 3.0f) < timeTolerance)
        {
            _animationBat.SetTrigger("Fly");
            StartCoroutine(MovePosition(_target));
        }


        IEnumerator MovePosition(Vector3 targetPosition)
        {
            Vector3 startPosition = transform.position;
            float timeElapsed = 0;

            while (timeElapsed< _moveDuration)
            {
                transform.position = Vector3.Lerp(startPosition, targetPosition, timeElapsed / _moveDuration);
                timeElapsed += Time.deltaTime;
                yield return null;
            }

            transform.position = targetPosition;
        }
    }
}
