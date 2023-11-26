using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LocalString
{
    public string localKey;
    [SerializeField] string german;
    [SerializeField] string english;
    public string GetString(Lang lang)
    {
        switch (lang)
        {
            case Lang.english:
                return english;
            case Lang.german:
                return german;
        }
        return "";
    }
}
