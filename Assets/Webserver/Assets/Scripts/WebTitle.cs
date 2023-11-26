using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WebTitle : MonoBehaviour, IWebElement
{
    [SerializeField] string localKey;
    [SerializeField] string forcedText;

    public string Render()
    {
        return WebLocalizer.Instance.GetString(localKey)+ forcedText;
    }
}
