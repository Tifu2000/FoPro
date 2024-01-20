using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Microlight.MicroBar;

public class TrustBarRework : MonoBehaviour
{
    int _startTrust;
    int _currentTrust;
    [SerializeField] private MicroBar _trustBar;
    [SerializeField] private float _maxTrust, _heavyThreshhold;

    private void Start()
    {
        _currentTrust = 0;
        _startTrust = 10; 
        _trustBar.Initialize(_maxTrust);
    }

    private void Update()
    {
        if (Input.GetKeyDown("space"))
        {
            reduceTrust();
            Debug.Log("Trust has been reduced");
            Debug.Log(_currentTrust);
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            addTrust();
            Debug.Log("Trust has been added");
            Debug.Log(_currentTrust);
        }
    }

    public void reduceTrust()
    {
        _currentTrust -= 1;
        _trustBar.UpdateHealthBar(_currentTrust);
    }

    public void addTrust()
    {
        _currentTrust += 1;
        _trustBar.UpdateHealthBar(_currentTrust);
    }
}
