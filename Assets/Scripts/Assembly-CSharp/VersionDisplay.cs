
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameVersionDisplay : MonoBehaviour
{
    [Header("Settings")]
    public string gamePrefix = "SHS";

    [Header("UI References")]
    public TMP_Text versionText;
    public Image statusImage;

    [Header("Status Sprites")]
    public Sprite alphaSprite;
    public Sprite betaSprite;
    public Sprite preReleaseSprite;
    public Sprite rcSprite;

    void Start()
    {
        UpdateVersionDisplay();
    }

    void UpdateVersionDisplay()
    {
        string coreVersion = Application.version;
        string fullDisplay = $"{gamePrefix}: {coreVersion}";

#if UNITY_EDITOR
        fullDisplay += " <color=#888888>(Editor)</color>";
#endif

        if (versionText != null)
            versionText.text = fullDisplay;

        UpdateStatusIcon(coreVersion.ToLower());
    }

    void UpdateStatusIcon(string version)
    {
        if (statusImage == null) return;

        Sprite selectedSprite = null;

        // Logic check
        if (version.Contains("alpha"))
            selectedSprite = alphaSprite;
        else if (version.Contains("beta"))
            selectedSprite = betaSprite;
        else if (version.Contains("Pre"))
            selectedSprite = preReleaseSprite;
        else if (version.Contains("rc"))
            selectedSprite = rcSprite;

        // Apply sprite and fix size
        if (selectedSprite != null)
        {
            statusImage.sprite = selectedSprite;
            statusImage.enabled = true;

            // This is the magic line for different sizes:
            statusImage.SetNativeSize();
        }
        else
        {
            statusImage.enabled = false;
        }
    }
}