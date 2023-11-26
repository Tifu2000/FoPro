using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WebImage : MonoBehaviour, IWebElement
{
    [SerializeField] string source;
    [SerializeField] string alt;
    [SerializeField] string CSS;

    public string Render()
    {
        return $"<img src=\"{source}\" alt=\"{alt}\" class=\"{CSS}\"";
    }
}
