using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallClock : MonoBehaviour
{
    [SerializeField] private Transform _hourHand, _minuteHand, _secondHand;
    [SerializeField] private int seconds, minutes, hours;

    [SerializeField] private float _secondHandSpeed = 1;

    private float _currentSeconds;

    private void Update()
    {
        SetTime(DateTime.Now);

        _currentSeconds = Mathf.MoveTowardsAngle(_currentSeconds, seconds * 6, _secondHandSpeed * Time.deltaTime);

        _secondHand.eulerAngles = new Vector3(-90 + _currentSeconds, -90, 90);
        _minuteHand.eulerAngles = new Vector3(-minutes * 6, 90, -90);
        _hourHand.eulerAngles = new Vector3(-hours * 30, 90, -90);
    }

    private void SetTime(DateTime time)
    {
        seconds = time.Second;
        minutes = time.Minute;
        hours = time.Hour;
    }
}
