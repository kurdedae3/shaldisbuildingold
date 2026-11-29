using UnityEngine;
using System.Runtime.InteropServices;
using UnityEngine.UI;

public class Link : MonoBehaviour
{

    public void OpenChannel()
    {
        Application.OpenURL("https://gamebanana.com/wips/updates/98061");
    }
}