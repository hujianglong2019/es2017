using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ModLanguageFileInfo : ModFileInfo
{
    public static readonly string[] Tags = new string[]
    {
           "Language"
    };

    public static readonly string[] TagsLocalisation = new string[]
    {
            "STRINGS.UI.SETTING.LANGUAGE",
    };

    public static bool IsDataFile(FileInfo inFileInfo)
    {
        string text = inFileInfo.Extension.ToLowerInvariant();
        if (text == ".po")
            return true;
        return false;
    }

    public override string GetModFileTag()
    {
        string text = _fileInfo.Extension.ToLowerInvariant();
        if (text == ".po")
            return Tags[0];
        else return null;
    }

    public override void LoadAssets()
    {
        
    }

}
 
