using UnityEngine;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Net;
using UnityEngine.Events;

public class UnityHTTPServer : MonoBehaviour
{
    public static UnityHTTPServer Instance;

    [SerializeField] private int port;

    public string[] _fileNames;
    public bool updateWebpage;

    public WebFile[] _webFiles;
    public PageRenderer pageRenderer;
    public RequestHandler requestHandler;

    public UnityEvent<string, string> OnGetRequestRecieved = new UnityEvent<string, string>();
    public string lastRequest = "";
    public string requestContext = "";

    BetterHTTPServer myServer;
    void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
        if (myServer == null)
        {
            Init();
        }
    }

    private void Update()
    {
        if ("" != lastRequest && lastRequest != null)
        {
            Debug.Log("r: " + lastRequest);
            OnGetRequestRecieved.Invoke(lastRequest, requestContext);
            lastRequest = "";
        }
    }

    public void SetUpdateWebpage()
    {
        updateWebpage = true;
    }

    void Init()
    {
        StartServer();
    }

    public void StartServer()
    {
        Dictionary<string, WebFile> files = new Dictionary<string, WebFile>();

        for (int i = 0; i < _webFiles.Length; i++)
        {
            //files.Add(_fileNames[i], Resources.Load<TextAsset>(split[0]).text);
            files.Add(_webFiles[i].name + "." + _webFiles[i].extension,  _webFiles[i]);
        }

        myServer = new BetterHTTPServer(port, files, this);
        myServer.OnJsonSerialized += (result) =>
        {
#if UseLitJson
            return LitJson.JsonMapper.ToJson(result);
#else
            return JsonUtility.ToJson(result);
#endif
        };
    }

    public string GetHttpUrl()
    {
        return $"http://{GetLocalIPAddress()}:" + myServer.Port + "/";
    }

    /// <summary>
    /// Get the Host IPv4 adress
    /// </summary>
    /// <returns>IPv4 address</returns>
    public static string GetLocalIPAddress()
    {
        var host = Dns.GetHostEntry(Dns.GetHostName());
        foreach (var ip in host.AddressList)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
            {
                return ip.ToString();
            }
        }
        throw new Exception("No network adapters with an IPv4 address in the system!");
    }
    public void StopServer()
    {
        myServer.Stop();
    }

    void OnApplicationQuit()
    {
        myServer.Stop();
    }

}
