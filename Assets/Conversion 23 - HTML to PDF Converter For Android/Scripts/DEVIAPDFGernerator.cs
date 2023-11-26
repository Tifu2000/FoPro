using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace HtmlToPdfConverter
{
    public class DEVIAPDFGernerator : MonoBehaviour
    {

        string templatePath;
        [SerializeField] string testHTML = "";

        private void Start()
        {
            templatePath = Path.Combine(Application.streamingAssetsPath, "table.html");
        }

        public string CreatePDF(string html)
        {
            string path = "";
            /*UnityEngine.Networking.UnityWebRequest www = UnityEngine.Networking.UnityWebRequest.Get(templatePath);
            www.SendWebRequest();
            while (!www.isDone)
            {
            }*/
            //html = www.downloadHandler.text;
            Debug.Log(html);
            if (Application.platform == RuntimePlatform.Android)
            {
                path = HtmlToPdfConverter.getInstance().convert(html, "", "");
                print("pdf created successfully");
            }

            return path;
        }

        public string OldCreatePDF()
        {
            string html = "";
            string path = "";
            UnityEngine.Networking.UnityWebRequest www = UnityEngine.Networking.UnityWebRequest.Get(templatePath);
            www.SendWebRequest();
            while (!www.isDone)
            {
            }
            html = www.downloadHandler.text;
            //Debug.Log(html);
            if (Application.platform == RuntimePlatform.Android)
            {
                path = HtmlToPdfConverter.getInstance().convert(testHTML, "", "");
                print("pdf created successfully");
            }
            return path;

        }
    }

}

