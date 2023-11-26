using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConversationTracker : MonoBehaviour
{
    [SerializeField] private SerializableList<Message> messages = new SerializableList<Message>();
    [SerializeField] int id = 0;
    [SerializeField] Intention2Emoji[] intention2Emojis = new Intention2Emoji[0];

    Dictionary<string, string> intentionMap = new Dictionary<string, string>();
    public static ConversationTracker Instance;

    private void Start()
    {
        Instance = this;

        intentionMap = new Dictionary<string, string>();

        for (int i = 0; i < intention2Emojis.Length; i++)
        {
            intentionMap.Add(intention2Emojis[i].intention, intention2Emojis[i].image);
        }
    }

    public void ResetConversation()
    {
        messages.conversation.Clear();
        id = 0;
    }

    public void AddPatientMessage(string msg)
    {
        messages.conversation.Add(new Message(msg, "patient", id++, ""));
    }

    public void AddHostMessage(string msg, string intention)
    {
        string img = intentionMap.GetValueOrDefault(intention);
        messages.conversation.Add(new Message(msg, "host", id++, img));
    }

    public string GetJSON()
    {
        return JsonUtility.ToJson(messages);
    }
}

[System.Serializable]
public class SerializableList<T>
{
    public List<T> conversation;
}

[System.Serializable]
public struct Message
{
    public Message(string msg, string sender, int id, string image)
    {
        this.msg = msg;
        this.sender = sender;
        this.id = id;
        this.image = image;
    }

    public string msg;
    public string sender;
    public int id;
    public string image;
}

[System.Serializable]
public struct Intention2Emoji
{
    public string intention;
    public string image;
}
