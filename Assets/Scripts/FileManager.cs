using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;
using TMPro;
public class FileManager : MonoBehaviour
{
    public bool indexedFiles = false;
    public List<string> allImages = new List<string>();
    public int numImages;
    [SerializeField] private MenuManager mm;
    void Start()
    {
        
    }
    void Update()
    {
        
    }
    public void IndexFiles()
    {
        string userPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        GetImages(userPath);
        numImages = allImages.Count;
        indexedFiles = true;
        mm.CreateGallery(true);
    }
    private void GetImages(string path)
    {
        string[] filePathsPng = Directory.GetFiles(path, "*.png");
        string[] filePathsJpg = Directory.GetFiles(path, "*.jpg");
        string[] directoryPaths = Directory.GetDirectories(path);
        foreach(string currentPath in filePathsPng)
        {
            allImages.Add(currentPath);
        }
        foreach(string currentPath in filePathsJpg)
        {
            allImages.Add(currentPath);
        }
        foreach(string newPath in directoryPaths)
        {
            DirectoryInfo dir = new DirectoryInfo(newPath);
            if((dir.Attributes & FileAttributes.Hidden) != FileAttributes.Hidden && !newPath.Contains('.'))
            {
                GetImages(newPath);
            }
        }
    }
}
