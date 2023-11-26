using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestPerformance : MonoBehaviour
{
    private void Awake()
    {
        Application.targetFrameRate = -1;
        QualitySettings.vSyncCount = 0;
    }
}
