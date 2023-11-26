using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterIK : MonoBehaviour
{
    [SerializeField] private Transform _lookTarget;
    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _animator.SetLookAtWeight(1);
    }

    private void OnAnimatorIK(int layerIndex)
    {
        if (_lookTarget != null)
        {
            _animator.SetLookAtPosition(_lookTarget.position);
        }
    }
}
