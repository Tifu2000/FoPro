using UnityEngine;
using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.IO;
using System.Threading;

public class BetterHTTPServer
{
    const string default404Page = @"
<head>
<style>*{
    transition: all 0.6s;
}

html {
    height: 100%;
}

body{
    font-family: 'Lato', sans-serif;
    color: #888;
    margin: 0;
}

#main{
    display: table;
    width: 100%;
    height: 100vh;
    text-align: center;
}

.fof{
	  display: table-cell;
	  vertical-align: middle;
}

.fof h1{
	  font-size: 50px;
	  display: inline-block;
	  padding-right: 12px;
	  animation: type .5s alternate infinite;
}

@keyframes type{
	  from{box-shadow: inset -3px 0px 0px #888;}
	  to{box-shadow: inset -3px 0px 0px transparent;}
}</style>
</head>
<body>
    <div id='main'>
    <div class='fof'>
        <h1>Error 404</h1>
    </div>
    </div>
</body>
";

    public Func<object, string> OnJsonSerialized;
    static int bufferSize = 16;
    public string lastResponse;
    private readonly string[] _indexFiles =
    {
                    "index.html",
                    "index.htm",
                    "default.html",
                    "default.htm"
            };

    private static IDictionary<string, string> _mimeTypeMappings = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
            {
			#region extension to MIME type list
					{ ".asf", "video/x-ms-asf" },
                    { ".asx", "video/x-ms-asf" },
                    { ".avi", "video/x-msvideo" },
                    { ".bin", "application/octet-stream" },
                    { ".cco", "application/x-cocoa" },
                    { ".crt", "application/x-x509-ca-cert" },
                    { ".css", "text/css" },
                    { ".deb", "application/octet-stream" },
                    { ".der", "application/x-x509-ca-cert" },
                    { ".dll", "application/octet-stream" },
                    { ".dmg", "application/octet-stream" },
                    { ".ear", "application/java-archive" },
                    { ".eot", "application/octet-stream" },
                    { ".exe", "application/octet-stream" },
                    { ".flv", "video/x-flv" },
                    { ".gif", "image/gif" },
                    { ".hqx", "application/mac-binhex40" },
                    { ".htc", "text/x-component" },
                    { ".htm", "text/html" },
                    { ".html", "text/html" },
                    { ".ico", "image/x-icon" },
                    { ".img", "application/octet-stream" },
                    { ".svg", "image/svg+xml" },
                    { ".iso", "application/octet-stream" },
                    { ".jar", "application/java-archive" },
                    { ".jardiff", "application/x-java-archive-diff" },
                    { ".jng", "image/x-jng" },
                    { ".jnlp", "application/x-java-jnlp-file" },
                    { ".jpeg", "image/jpeg" },
                    { ".jpg", "image/jpeg" },
                    { ".js", "application/x-javascript" },
                    { ".mml", "text/mathml" },
                    { ".mng", "video/x-mng" },
                    { ".mov", "video/quicktime" },
                    { ".mp3", "audio/mpeg" },
                    { ".mpeg", "video/mpeg" },
                    { ".mp4", "video/mp4" },
                    { ".mpg", "video/mpeg" },
                    { ".msi", "application/octet-stream" },
                    { ".msm", "application/octet-stream" },
                    { ".msp", "application/octet-stream" },
                    { ".pdb", "application/x-pilot" },
                    { ".pdf", "application/pdf" },
                    { ".pem", "application/x-x509-ca-cert" },
                    { ".pl", "application/x-perl" },
                    { ".pm", "application/x-perl" },
                    { ".png", "image/png" },
                    { ".prc", "application/x-pilot" },
                    { ".ra", "audio/x-realaudio" },
                    { ".rar", "application/x-rar-compressed" },
                    { ".rpm", "application/x-redhat-package-manager" },
                    { ".rss", "text/xml" },
                    { ".run", "application/x-makeself" },
                    { ".sea", "application/x-sea" },
                    { ".shtml", "text/html" },
                    { ".sit", "application/x-stuffit" },
                    { ".swf", "application/x-shockwave-flash" },
                    { ".tcl", "application/x-tcl" },
                    { ".tk", "application/x-tcl" },
                    { ".txt", "text/plain" },
                    { ".war", "application/java-archive" },
                    { ".wbmp", "image/vnd.wap.wbmp" },
                    { ".wmv", "video/x-ms-wmv" },
                    { ".xml", "text/xml" },
                    { ".xpi", "application/x-xpinstall" },
                    { ".zip", "application/zip" },
			#endregion
			};
    private Thread _serverThread;
    private string _rootDirectory;
    private HttpListener _listener;
    private int _port;
    public UnityHTTPServer server;

    private Dictionary<string, WebFile> _files;


    public int Port
    {
        get { return _port; }
        private set { }
    }

    public BetterHTTPServer(int port, Dictionary<string, WebFile> files, UnityHTTPServer server)
    {
        this.server = server;
        _files = files;
        Initialize( port);
    }

    public void Stop()
    {
        _serverThread.Abort();
        _listener.Stop();
    }

    private void Listen()
    {
        _listener = new HttpListener();
        _listener.Prefixes.Add("http://*:" + _port.ToString() + "/");
        _listener.Start();
        while (true)
        {
            try
            {
                HttpListenerContext context = _listener.GetContext();
                Process(context);
            }
            catch (Exception ex)
            {
                Debug.Log(ex);
            }
        }
    }

    private void Process(HttpListenerContext context)
    {
        string filename = context.Request.Url.AbsolutePath;
        filename = filename.Remove(0, 1);
        //filename = filename.Split('.')[0];

        if (context.Request.Url.Query != "")
        {
            server.lastRequest = context.Request.Url.Query.Remove(0, 1);
            server.requestContext = filename;
            //Debug.Log("Query:" + lastResponse);
        }

        if (filename != "")
        {
            Debug.Log("Request file:" + filename);
            if (filename == "shouldUpdate")
            {
                ServeHTML(ref context, server.updateWebpage ? "1" : "0", "json");
                server.updateWebpage = false;
            }
            else if (filename == "conversation.json")
            {
                ServeHTML(ref context, ConversationTracker.Instance.GetJSON(), "json");
            }
            else if (filename == "files.json")
            {
                ServeHTML(ref context, server.pageRenderer.GetPDFList(), "json");
            }
            else if (filename == "preview.png")
            {
                ServeBytes(ref context, server.pageRenderer.RenderCameraPreview(), "png", "image");
            }
            else if (filename == "verlauf.pdf")
            {
                ServeBytes(ref context, server.pageRenderer.GetPDF(), "pdf", "file");
            }

            else if (_files.ContainsKey(filename))
            {
                String[] split = filename.Split(".");
                ServeHTML(ref context, _files.GetValueOrDefault(filename).content, split[1]);
            }
            else
            {
                ServeHTML(ref context, server.pageRenderer.RenderPage(filename), "html");
            }
        }
        else
        {
            
                //Debug.Log("Cant find File:'" + filename + "'\nServing index");
                //ServeHTML(ref context, _files.GetValueOrDefault("undex.html").content, "html");
                ServeHTML(ref context, server.pageRenderer.RenderPage(""), "html");

        }

        
        context.Response.OutputStream.Flush();
        context.Response.OutputStream.Close();

        
    }

    void ServeHTML(ref HttpListenerContext context, string code, string fileheader)
    {
        byte[] resultByte = Encoding.UTF8.GetBytes(code);
        Stream resultStream = new MemoryStream(resultByte);
        context.Response.StatusCode = (int)HttpStatusCode.OK;
        context.Response.ContentType = "text/" + fileheader;
        context.Response.ContentLength64 = resultByte.Length;
        context.Response.AddHeader("Date", DateTime.Now.ToString("r"));
        //context.Response.AddHeader("Last-Modified", File.GetLastWriteTime(filename).ToString("r"));

        byte[] buffer = new byte[1024 * bufferSize];
        int nbytes;
        while ((nbytes = resultStream.Read(buffer, 0, buffer.Length)) > 0)
            context.Response.OutputStream.Write(buffer, 0, nbytes);
        resultStream.Close();
    }

    void ServeBytes(ref HttpListenerContext context, byte[] code, string fileheader, string contenttype = "text")
    {
        byte[] resultByte = code;
        Stream resultStream = new MemoryStream(resultByte);
        context.Response.StatusCode = (int)HttpStatusCode.OK;
        context.Response.ContentType = contenttype + "/" + fileheader;
        context.Response.ContentLength64 = resultByte.Length;
        context.Response.AddHeader("Date", DateTime.Now.ToString("r"));
        //context.Response.AddHeader("Last-Modified", File.GetLastWriteTime(filename).ToString("r"));

        byte[] buffer = new byte[1024 * bufferSize];
        int nbytes;
        while ((nbytes = resultStream.Read(buffer, 0, buffer.Length)) > 0)
            context.Response.OutputStream.Write(buffer, 0, nbytes);
        resultStream.Close();
    }

    private void Initialize(int port)
    {
        _port = port;
        _serverThread = new Thread(Listen);
        _serverThread.Start();
    }

}
