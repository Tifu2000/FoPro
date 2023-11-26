using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WebLocalizer : MonoBehaviour
{
    public static WebLocalizer Instance;
    [SerializeField] Lang lang;

    private void Awake()
    {
        Instance = this;
        foreach(LocalString l in localStrings)
        {
            stringDic.Add(l.localKey.ToLower(), l);
        }
    }

    [SerializeField] LocalString[] localStrings;

    [SerializeField] Dictionary<string, LocalString> stringDic = new Dictionary<string, LocalString>();

    public string GetString(string key)
    {
        try
        {
            return stringDic.GetValueOrDefault(key.ToLower()).GetString(lang);
        }
        catch
        {

        }
        return "";
    }
}


public enum Lang
{
    german,
    english,
}