using UnityEngine;
using UnityEngine.UI;

public class ToggleSave : MonoBehaviour
{
    public Toggle myToggle;
    private string saveKey = "MyToggleState";

    void Start()
    {
        // Load saved value
        if (PlayerPrefs.HasKey(saveKey))
        {
            myToggle.isOn = PlayerPrefs.GetInt(saveKey) == 1;
        }

        // Add listener
        myToggle.onValueChanged.AddListener(SaveToggle);
    }

    void SaveToggle(bool value)
    {
        PlayerPrefs.SetInt(saveKey, value ? 1 : 0);
        PlayerPrefs.Save();
    }
}