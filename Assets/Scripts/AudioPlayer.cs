using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AudioPlayer : MonoBehaviour
{
    [SerializeField] private AudioClip[] _clips;
    [SerializeField] private AudioGrup[] _audioGroups;
    [SerializeField] private AudioSource _audioSource;

    public UnityEvent OnAudioEnded;

    public void PlayAudio(string name)
    {
        foreach (AudioGrup group in _audioGroups)
        {
            if (group.Name.Equals(name, System.StringComparison.OrdinalIgnoreCase))
            {
                _audioSource.clip = group.Clips[Random.Range(0, group.Clips.Length)];
                _audioSource.Play();
                return;
            }
        }

        foreach (var clip in _clips)
        {
            if (clip.name.Equals(name,System.StringComparison.OrdinalIgnoreCase))
            {
                _audioSource.clip = clip;
                _audioSource.Play();
                return;
            }
        }
        Debug.LogError($"Audio clip {name} not found");
    }

    private void Update()
    {
        if(_audioSource.clip!=null)
            if(_audioSource.isPlaying == false)
            {
                OnAudioEnded.Invoke();
                _audioSource.clip = null;
            }
    }

    [System.Serializable]
    private struct AudioGrup
    {
        public string Name;
        public AudioClip[] Clips;
    }
}
