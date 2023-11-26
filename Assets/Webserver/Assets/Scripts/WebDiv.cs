using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WebDiv : MonoBehaviour, IWebElement
{
    private IWebElement[] children;

    [SerializeField] string cssClasses;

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
        string result = "<div class=\"" + cssClasses + "\">";
        foreach (IWebElement elem in children)
        {
            result += elem.Render();
        }
        return result + "</div>";
    }
}
