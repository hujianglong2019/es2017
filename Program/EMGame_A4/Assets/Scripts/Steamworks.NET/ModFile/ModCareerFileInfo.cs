using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ModCareerFileInfo : ModFileInfo
{
    public static readonly string[] Tags = new string[]
    {
           "Career"
    };

    public static readonly string[] TagsLocalisation = new string[]
    {
            "STRINGS.UI.MOD.TAG.CAREER"
    };

    public static bool IsDataFile(FileInfo inFileInfo)
    {
        string text = inFileInfo.Name.ToLowerInvariant();
        if (text == "career_data")
            return true;
        if (text == "career_data_champion")
            return true;
        return false;
    }

    public override string GetModFileTag()
    {
        return Tags[0];
    }
}
 
