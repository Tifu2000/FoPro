using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WebButton : MonoBehaviour, IWebElement
{
    [SerializeField] string htmlSelected = "<button>";
    [SerializeField] string htmlIdle = "<button>";
    [SerializeField] string htmlInactive = "<button>";
    [SerializeField] string htmlTail = "</button>";

    [SerializeField] AllSettings boundSetting;

    [SerializeField] string onClick;
    [SerializeField] string localKey;

    private IWebElement[] children;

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
        string result = RequestHandler.Instance.GetBoolValue(boundSetting) == WebButtonState.Selected ? htmlSelected : htmlIdle;
        result += WebLocalizer.Instance.GetString(localKey);
        foreach (IWebElement elem in children)
        {
            result += elem.Render();
        }
        return result + htmlTail;
    }
}
