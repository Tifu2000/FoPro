using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PausePenaltyManager : MonoBehaviour
{
    [SerializeField] private float pauseTime;
    TrustBarManager trustBarManager;


    private void Awake()
    {
        trustBarManager = GetComponent<TrustBarManager>();
    }
    public void resetTimer() {
        StopAllCoroutines();
        StartCoroutine(pauseTimer());
    }

    public void stopTimer() {
        StopAllCoroutines();
    }

    private IEnumerator pauseTimer() {
        while (true) { 
            yield return new WaitForSeconds(pauseTime);
            penalizePlayer();
        }
    }
    private void penalizePlayer() {
        trustBarManager.reduceTrust(5f);
        Debug.Log("Penalty after 10 seconds");
        resetTimer();
    }
}
