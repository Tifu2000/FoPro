using HtmlToPdfConverter;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class PageRenderer : MonoBehaviour
{
    [SerializeField] WebPage[] pages;
    [SerializeField] FileLister fileLister;
    [SerializeField] RenderTexture texturePreview;
    [SerializeField] DEVIAPDFGernerator pdfGenerator;
    private byte[] image;
    [SerializeField] string testHTML = "";
    string latestPDFPath = "";


    public string RenderPage(string page)
    {
        switch (page)
        {
            case "timeline":
                return pages[1].Render();
            case "downloads":
                return pages[2].Render();
        }
        string output = pages[0].Render();
        Debug.Log(output);
        return output;
    }

    private void Start()
    {
        Texture2D tex = new Texture2D(texturePreview.width, texturePreview.height, TextureFormat.BGRA32, false);
        RenderTexture.active = texturePreview;
        tex.ReadPixels(new Rect(0, 0, texturePreview.width, texturePreview.height), 0, 0);
        tex.Apply();
        image = tex.EncodeToPNG();
        RenderPDF();
    }


    public byte[] RenderCameraPreview()
    {
        //return new byte[] { 1 };
        
        return image; 
    }

    public void RenderPDF()
    {
        //string path = pdfGenerator.CreatePDF(testHTML);
        latestPDFPath = pdfGenerator.OldCreatePDF();
        
        //return File.ReadAllBytes("assets/Resources/test.pdf");
    }

    public byte[] GetPDF()
    {
        return File.ReadAllBytes(latestPDFPath);
    }

    public string GetPDFList()
    {
        return fileLister.filesJSON;
    }
}


class MyStream
{
    private string FILE_NAME = "Test.data";

    public MyStream(string path) {
        FILE_NAME = path;
    }

    public byte[] Read()
    {
        return File.ReadAllBytes(FILE_NAME);
    }
}