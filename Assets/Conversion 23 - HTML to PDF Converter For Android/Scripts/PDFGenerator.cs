using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
namespace HtmlToPdfConverter
{
    public class PDFGenerator : MonoBehaviour
    {
        public GameObject optionPanel;
        public TMP_Dropdown dropdown;
        private string path;
        string templatePath;
        string html;
        void Start()
        {
            templatePath = Path.Combine(Application.streamingAssetsPath, "table.html");
            dropdown.onValueChanged.AddListener((value) =>
            {
                templatePath = Path.Combine(Application.streamingAssetsPath, dropdown.options[value].text);
                Debug.Log(templatePath);
            });


        }

        public void CreatePDF()
        {

            UnityEngine.Networking.UnityWebRequest www = UnityEngine.Networking.UnityWebRequest.Get(templatePath);
            www.SendWebRequest();
            while (!www.isDone)
            {
            }
            html = www.downloadHandler.text;
            Debug.Log(html);
            if (Application.platform == RuntimePlatform.Android)
            {
                path = HtmlToPdfConverter.getInstance().convert(html, "", "");
                print("pdf created successfully");
                optionPanel.SetActive(true);
            }


        }
        public void Share()
        {
            HtmlToPdfConverter.getInstance().share(path);
        }
        public void Preview()
        {
            HtmlToPdfConverter.getInstance().view(path);
        }
    }
}
