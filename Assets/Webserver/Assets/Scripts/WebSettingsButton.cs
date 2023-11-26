using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WebSettingsButton : MonoBehaviour, IWebElement
{
    [Header("Function")]
    [SerializeField] AllSettings setting;
    [SerializeField] string localKey;

    [Header("Rendering")]
    [SerializeField] string disabledCSS;
    [SerializeField] string enabledCSS;
    [SerializeField] string outsideCSS;

    [SerializeField] IWebElement[] disabledChildren;
    [SerializeField] IWebElement[] enabledChildren;

    public string Render()
    {
        WebButtonState state = RequestHandler.Instance.GetBoolValue(setting);
        string css = "";
        switch (state)
        {
            case WebButtonState.Idle:
                css = disabledCSS;
                break;
            case WebButtonState.Selected:
                css = enabledCSS;
                break;
            case WebButtonState.Disabled:
                css = outsideCSS;
                break;
        }
        string[] settingsub = setting.ToString().Split("_");

        string children = "";
        if(state == WebButtonState.Selected) if(enabledChildren != null) foreach (IWebElement child in enabledChildren) children += child.Render();
        else if (disabledChildren != null)  foreach (IWebElement child in disabledChildren) children += child.Render();

        return $"<form action=\"\" method=\"get\" class=\"\"> <button " + 
            $"type=\"submit\" name=\"{settingsub[0]}\" value=\"{settingsub[1]}\" " + 
            $"class=\"{css}\">" +
            WebLocalizer.Instance.GetString(localKey) + 
            children + 
            "</button></form>"
            ;
    }
}
