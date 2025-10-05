using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;

public class piracyutils : MonoBehaviour
{
    public static bool isrunningoncd()
    {
        return true;
        bool valid = false;
        try
        {
            FileInfo file = new FileInfo(Process.GetCurrentProcess().MainModule.FileName);
            DriveInfo drive = new DriveInfo(file.Directory.Root.ToString());
            switch (drive.DriveType)
            {
                case DriveType.CDRom:
                    valid = true;
                    break;
                default:
                    break;
            }
        }
        catch (System.Exception)
        {
            return valid; //no perms returns false
        }
        return valid;
    }
}
