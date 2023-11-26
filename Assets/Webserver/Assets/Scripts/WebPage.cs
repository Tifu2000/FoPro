using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WebPage : MonoBehaviour
{
    private IWebElement[] children;

    [SerializeField] string titel;
    [SerializeField] string meta;
    [SerializeField] string javaScript;
    [SerializeField] string onloadFunction;

    [SerializeField] string bruteForce;

    private void Awake()
    {
        children = new IWebElement[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            children[i] = transform.GetChild(i).GetComponent<IWebElement>();
        }
    }

    public string Render()
    {
        if (!string.IsNullOrEmpty(bruteForce)) return bruteForce;
        string childrenHTML = "";
        foreach(IWebElement elem in children)
        {
            childrenHTML += elem.Render();
        }
        //return result + htmlAfter;#

        return "<!DOCTYPE html> <html> <head> <link href=\"./output.css\" rel=\"stylesheet\">" +
            $"<title>{titel}</title> <meta {meta}> </head> " +
            $"<body onload=\"{onloadFunction}\">" +
            "<script>" +
            javaScript +
            "</script>" +
            childrenHTML +
            "</body>" +
            "</html>";
    }
}
