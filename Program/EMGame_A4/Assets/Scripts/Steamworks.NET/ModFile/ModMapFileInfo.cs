using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ModMapFileInfo : ModFileInfo
{
    public enum MapType
    {
        FpsMap,
        MobaMap,
        None
    }

    private MapType _mapType = MapType.None;
    public MapType mMapType
    {
        get
        {
            string fileNameWithNoExtension = base.FileInfo.NameWithoutExtension();
            switch (fileNameWithNoExtension)
            {
                case "CfgFpsMap":
                    _mapType = MapType.FpsMap;
                    break;
                case "CfgMobaMap":
                    _mapType = MapType.MobaMap;
                    break;
            }
            return _mapType;
        }
    }

    public static readonly string[] MapTags = new string[]
    {
           "FpsMap",
           "MobaMap"
    };

    public static readonly string[] MapTagsLocalisation = new string[]
    {
            "STRINGS.UI.MOD.TAG.FPSMAP",
            "STRINGS.UI.MOD.TAG.MOBAMAP",
    };

    /// <summary>
    /// 是否是模组数据文件
    /// </summary>
    /// <param name="inFileInfo"></param>
    /// <returns></returns>
    public static bool IsDataFile(FileInfo inFileInfo)
    {
        string text = inFileInfo.Name;
        if (text == "CfgFpsMap.lua" || text == "CfgMobaMap.lua")
            return true;
        return false;
    }

    public override string GetModFileTag()
    {
        switch (this._mapType)
        {
            case MapType.FpsMap:
                return MapTags[0];
            case MapType.MobaMap:
                return MapTags[1];
            default:
                return null;
        }
    }

}
 
