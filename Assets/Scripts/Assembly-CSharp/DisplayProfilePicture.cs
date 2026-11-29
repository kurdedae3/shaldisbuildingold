using UnityEngine;
using UnityEngine.UI;
using System;
using System.IO;
using System.Linq;

public class DisplayProfilePicture : MonoBehaviour
{
    private RawImage rawImage;

    void Start()
    {
        rawImage = GetComponent<RawImage>();

        // Path to Windows Account Pictures
        string userPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string accountPixPath = Path.Combine(userPath, @"Microsoft\Windows\AccountPictures");

        if (Directory.Exists(accountPixPath))
        {
            // Get the most recently modified image file in that folder
            var directory = new DirectoryInfo(accountPixPath);
            var lastImage = directory.GetFiles()
                .OrderByDescending(f => f.LastWriteTime)
                .FirstOrDefault();

            if (lastImage != null)
            {
                LoadImage(lastImage.FullName);
            }
            else
            {
                Debug.LogWarning("No account pictures found in the Windows folder.");
            }
        }
        else
        {
            Debug.LogWarning("Account picture directory does not exist.");
        }
    }

    void LoadImage(string path)
    {
        byte[] fileData = File.ReadAllBytes(path);
        Texture2D texture = new Texture2D(2, 2);

        // This will automatically resize the texture based on the image bytes
        if (texture.LoadImage(fileData))
        {
            rawImage.texture = texture;
        }
    }
}