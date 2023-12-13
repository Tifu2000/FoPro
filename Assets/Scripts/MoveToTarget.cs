using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static OVRPlugin;

public class MoveToTarget : MonoBehaviour
{

    [SerializeField] private Transform _target;
    [SerializeField] private float _speed = 1.0f;
    private bool _animationPlay = false;
    private Animator _animator;
   
    private void Start()
    {
        _animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (_animator.GetCurrentAnimatorStateInfo(0).IsName("WalkFWD")) { 
            _animationPlay = true; 
        }
        
        if (_animationPlay) { 
            transform.position = Vector3.MoveTowards(transform.position, _target.position, _speed); 
        }
    }
}
