using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HtmlToPdfConverter
{
    public class HtmlToPdfConverter
    {
        AndroidJavaClass unityPlayer;
        AndroidJavaObject unityActivity;
        AndroidJavaClass androidClass = new AndroidJavaClass("com.plugin.unityplugin.CustomPlugin");
        AndroidJavaObject androidObject;
        private static HtmlToPdfConverter Instance;
        private HtmlToPdfConverter()
        {
            unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            unityActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            if (unityActivity != null)
            {
                androidObject = androidClass.CallStatic<AndroidJavaObject>("instance");
            }

        }
        public static HtmlToPdfConverter getInstance()
        {
            if (Instance == null) Instance = new HtmlToPdfConverter();
            return Instance;
        }

        public string convert(string html, string folder, string file_name)
        {
            string path = "";
            if (unityActivity != null)
            {
                html = html.Length > 0 ? html : "<html><body><p>No Data</p></body></html>";
                path = androidObject.Call<string>("convertToPdf", unityActivity, html, folder, file_name);
            }
            else
            {
                Debug.Log("Didn't found any activity");
            }
            return path; 
        }
        public string getPath()
        {
            string path = androidObject.Call<string>("convertToPdf", unityActivity, "", "", "");
            string[] pathSplit = path.Split('/');
            path = "";
            int index = 1;
            foreach (string s in pathSplit)
            {
                if(index >= pathSplit.Length)
                {
                    break;
                }
                path += s + "/";
                index++;
            }
            return path;
        }

        public void share(string path)
        {

            if (unityActivity != null)
            {
                androidObject.Call("shareFile", unityActivity, path);
            }
            else
            {
                Debug.Log("Didn't found any activity");
            }
        }
        public void view(string path)
        {
            Debug.Log($"Path:{path}");
            if (unityActivity != null)
            {
                androidObject.Call("viewFile", unityActivity, path);
            }
            else
            {
                Debug.Log("Didn't found any activity");
            }
        }

    }

}
