using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WebPopup : MonoBehaviour, IWebElement
{
    [SerializeField] string openButtonCSS;
    [SerializeField] string popupWrapCSS;
    [SerializeField] SettingType settingType;
    [SerializeField] WebDiv popupContent;

    public string Render()
    {
        string randomTag = settingType.ToString() + popupWrapCSS.Length.ToString() ;

        return $"<button id=\"popupButton{randomTag}\" class=\"{openButtonCSS}\">Öffne Auswahl</button>" +
            $"<div id=\"popupContainer{randomTag}\" class=\"{popupWrapCSS}\">"+
            $"<script> const popupButton = document.getElementById('popupButton{randomTag}'); const popupContainer = document.getElementById('popupContainer{randomTag}');popupButton.addEventListener('click', " + " () => {popupContainer.style.display = 'block';});</script >" +
            $"<style>#popupContainer{randomTag}" + "{display: none;position: fixed;top: 50 %;left: 50 %;transform: translate(-50 %, -50 %);z - index: 9999;}</style>" +
            popupContent.Render() +
            "</div>";

    }
}
