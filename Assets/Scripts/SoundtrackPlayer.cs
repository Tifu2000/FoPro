using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundtrackPlayer : MonoBehaviour
{
    [SerializeField] AudioClip _soundtrack;
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<AudioSource>().clip = _soundtrack;
        GetComponent<AudioSource>().Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
