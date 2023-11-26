using Meta.WitAi;
using Meta.WitAi.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Oculus.Interaction.Deprecated;
using Oculus.Voice;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(ConversationDecider))]
public class TipManager : MonoBehaviour
{
    [Header("Refferences")]
    [SerializeField] private TabletUI _tabletUI;
    private ConversationDecider _conversationDecider;

    [Header("Settings")]
    [SerializeField] string _jsonPath = "DEVIA/TipList.json";
    [SerializeField] string _emojiPath = "DEVIA/Emoji";

    [Header("Changing")]
    [SerializeField] private List<Tip> _tips;

    private void Awake()
    {
        _conversationDecider = GetComponent<ConversationDecider>();
    }

    private void Start()
    {
        _tabletUI.OnTipButtonPressed.AddListener(OnTipButtonPressed);

        TextAsset file = Resources.Load<TextAsset>(_jsonPath);
        JArray array = JArray.Parse(file.text);

        for (int i = 0; i < array.Count; i++)
        {
            Tip tip = new Tip();
            JToken entry = array[i];
            
            tip.intention = entry["intention"].ToString();
            tip.question = entry["question"].ToString();
            string emojiPath = entry["emoji"].ToString();
            Sprite emoji = Resources.Load<Sprite>(_emojiPath + "/" + emojiPath);
            if(emoji != null)
                tip.emoji = emoji;

            _tips.Add(tip);
        }
    }

    private void OnTipButtonPressed()
    { 
        Persona.Question next = _conversationDecider.NextQuestion;
        print("Tip");
        if (next != null)
        {
            print(next.intention);
            ShowTip(next.intention);
        }
    }

    public void ShowTip(string intent)
    {
        Tip tip = _tips.Find(x => x.intention == intent);
        _tabletUI.ShowTip(intent);
        if (tip != null)
        {
            _tabletUI.ShowTip(tip.emoji);
            _tabletUI.ShowTip(tip.question);
        }
    }

    [System.Serializable]
    public class Tip
    {
        public string intention;
        public Sprite emoji;
        public string question;
    }
}
