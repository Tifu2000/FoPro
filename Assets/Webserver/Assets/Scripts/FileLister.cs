using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace HtmlToPdfConverter
{
    public class FileLister : MonoBehaviour
    {
        public string filesJSON = "{'files':[{'name':'weikrfgj4wi2gj',            'date':'23.10.1500',            'time':'14:20'        }    ]}";

        public FileInfo[] GetList()
        {
            Debug.Log(HtmlToPdfConverter.getInstance().getPath());
            var info = new DirectoryInfo(HtmlToPdfConverter.getInstance().getPath());
            FileInfo[] fileInfo = info.GetFiles();
            //foreach (FileInfo file in fileInfo) print(file);
            return fileInfo;
        }

        public void DeleteFile(string file)
        {
            try
            {
                Debug.Log(HtmlToPdfConverter.getInstance().getPath() + file + ".pdf");
                File.Delete(HtmlToPdfConverter.getInstance().getPath() + file + ".pdf");
            }
            catch (System.Exception e)
            {
                Debug.Log(e);
            }
        }

        void DeleteAll() { 
            FileInfo[] fileInfo = GetList();
             ; ; ; ; ;     ; ; ;    ; ; ; ;    ; ; ; ; ;    ; ; ; foreach (FileInfo file in fileInfo)
            {
                File.Delete(file.ToString());
            };
        }

        public string[] GetListAsStrings()
        {
            FileInfo[] fileInfo = GetList();
            string[] files = new string[fileInfo.Length];
            int index = 0;
            foreach (FileInfo file in fileInfo)
            {
                files[index] = file.ToString();
                index++;
            };
            return files;
        }

        public string GetListAsJSON()
        {
            FileInfo[] fileInfo = GetList();
            List<ProtFile> files = new List<ProtFile>();
            foreach (FileInfo file in fileInfo)
            {
                string[] name = file.ToString().Split('_');
                string[] splitPath = file.ToString().Split('/');
                string nameID = splitPath[splitPath.Length - 1].ToString().Split('.')[0];
                if (name.Length > 1)
                {
                    string date = name[0];
                    string time = name[1];

                    files.Add(new ProtFile(nameID, date, time));
                }
                else
                {
                    files.Add(new ProtFile(nameID, nameID, "now"));
                }
            };
            return JsonUtility.ToJson(new SerializableList<ProtFile> { files = files });
        }

        private void Start()
        {
            //filesJSON = GetListAsJSON();
            //StartCoroutine(updateList());
        }

        IEnumerator updateList() { 
            while (true)
            {
                yield return new WaitForSecondsRealtime(1f);
                try
                {
                    filesJSON = GetListAsJSON();
                }
                catch (System.Exception e)
                {
                    Debug.Log(e);
                }
            }
            
        }

    }

    [System.Serializable]
    public class SerializableList<T>
    {
        public List<T> files;
    }

    [System.Serializable]
    public struct ProtFile
    {
        public ProtFile(string name, string date, string time)
        {
            this.name = name;
            this.date = date;
            this.time = time;
        }

        public string name;
        public string date;
        public string time;
    }
}


