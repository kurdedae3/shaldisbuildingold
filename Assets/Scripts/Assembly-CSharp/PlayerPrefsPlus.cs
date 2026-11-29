using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PlayerPrefsPlus
{
    public static void SetBool(string key, bool value)
    {
        PlayerPrefs.SetInt(key, value ? 1 : 0);
    }

    public static bool GetBool(string key)
    {
        if (PlayerPrefs.GetInt(key, 0) == 1)
        {
            return true;
        }
        else
        { return false; }
    }
}