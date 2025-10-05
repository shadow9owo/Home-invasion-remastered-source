using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;

public class savefilemanager : MonoBehaviour
{
    public static int preferencesexist()
    {
        if (!File.Exists(globalvars.preferencesfile))
        {
            return 1;
        }else
        {
            return 0;
        }
    }
    public static int savepreferences()
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(globalvars.preferencesfile))
            {
                for (int i = 0; i < globalvars.keybinds.Length; i++)
                {
                    byte[] bytes = BitConverter.GetBytes(globalvars.keybinds[i]);
                    string base64 = Convert.ToBase64String(bytes);

                    writer.WriteLine(base64);
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save preferences: {e.Message}");
            return 1;
        }
        return 0;
    }

}
