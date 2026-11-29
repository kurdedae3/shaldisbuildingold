using UnityEngine;
using TMPro;

public class MinecrapText : MonoBehaviour
{
    public TextMeshProUGUI displayOptions;
    public string[] phrases;

    void Awake()
    {
        // This makes this object survive scene loads
        DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
        // Set a random word when the game/object is first created
        UpdateText();
    }

    // You can call this function whenever you go back to the Main Menu
    public void UpdateText()
    {
        if (phrases.Length > 0)
        {
            displayOptions.text = phrases[Random.Range(0, phrases.Length)];
        }
    }
}