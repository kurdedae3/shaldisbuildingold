using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class WindowsPFP : MonoBehaviour
{
    public RawImage displayImage;

    void Start()
    {
        LoadWindowsProfilePicture();
    }

    void LoadWindowsProfilePicture()
    {
        try
        {
            // 1. Path to the Windows AccountPictures folder
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string pfpPath = Path.Combine(appData, @"Microsoft\Windows\AccountPictures");

            if (Directory.Exists(pfpPath))
            {
                // 2. Get the most recent image file in that folder
                var directory = new DirectoryInfo(pfpPath);
                var file = directory.GetFiles()
                    .OrderByDescending(f => f.LastWriteTime)
                    .FirstOrDefault();

                if (file != null)
                {
                    // 3. Read the file bytes
                    byte[] fileData = File.ReadAllBytes(file.FullName);

                    // 4. Create texture and load the data
                    Texture2D tex = new Texture2D(2, 2);
                    if (tex.LoadImage(fileData))
                    {
                        displayImage.texture = tex;
                        Debug.Log("PFP loaded from: " + file.FullName);
                    }
                }
                else
                {
                    Debug.LogWarning("No profile pictures found in the folder.");
                }
            }
            else
            {
                Debug.LogError("Windows AccountPictures directory not found.");
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Failed to load Windows PFP: " + e.Message);
        }
    }
}