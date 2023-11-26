using Oculus.Platform;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DummyConvoCreator : MonoBehaviour
{
    [SerializeField] float delay = 2f;
    [SerializeField] float timeBetweenMessages = 2f;
    [SerializeField] bool generateConvo = true;
    [SerializeField] ConversationTracker conversationTracker;
    [SerializeField] DemoConvo[] demoConvos = new DemoConvo[0];

    void Start()
    {
        StartCoroutine(ConvoCreationCycle());
    }

    IEnumerator ConvoCreationCycle()
    {
        yield return new WaitForSecondsRealtime(delay);
        while (generateConvo)
        {
            yield return new WaitForSecondsRealtime(timeBetweenMessages);
            DemoConvo convo = demoConvos[Random.Range(0, demoConvos.Length)];
            conversationTracker.AddHostMessage(convo.question, convo.intention);
            conversationTracker.AddPatientMessage(convo.answer);
        }
    }
}

[System.Serializable]
struct DemoConvo {
    public string question;
    public string answer;
    public string intention;
}