using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using LuaInterface;
using XL.Game.Language;

public enum CurrencyType
{
    USD,
    CNY,
    EUR,
    GBP,
}

public enum BPStepType
{
    Hand        = 0,    //手动    
    FullAuto    = 1,    //全自动
    CustomAuto  = 2,    //自定义自动
}

public static class GameConst 
{
    public static bool bNetWork = false;

    #region Path
    public static string LocalStreamingAssetsPath
    {
        get
        {
            string pathStr = "";

            RuntimePlatform platform = Application.platform;
            switch (platform)
            {
                case RuntimePlatform.IPhonePlayer:
                    pathStr = Application.streamingAssetsPath + "/iOS";
                    break;
                case RuntimePlatform.Android:
                    pathStr = "jar:file://" + Application.dataPath + "!/assets" + "/Android";
                    break;
                default:
                    pathStr = "file://" + Application.streamingAssetsPath;
                    break;
            }

            return pathStr;
        }
    }

    public static string LocalPersisitentDataPath
    {
        get
        {
            string path =Application.persistentDataPath;
            return path;
        }
    }

    //数据存档存放路径
    public static string GameSaveDataPath
    {
        get
        {
            return Path.Combine(LocalPersisitentDataPath, "GameSaveData").Replace('/'
                 , Path.DirectorySeparatorChar);
        }
    }

    public static string GameFpsMapDataFilePath
    {
        get
        {
            string dataPath = Application.streamingAssetsPath + "/FpsMapDataFile";
            return dataPath;
        }
    }

    public static string GameFpsMapDataEditFilePath
    {
        get
        {
            string dataPath = Application.streamingAssetsPath + "/FpsMapEdit";
            return dataPath;
        }
    }

    public static string GameMobaMapDataFilePath
    {
        get
        {
            string dataPath = Application.streamingAssetsPath + "/MobaMapDataFile";
            return dataPath;
        }
    }

    //得到存档文件
    public static string[] GetGameSaveFiles()
    {
        string dataPath = GameConst.GameSaveDataPath;

        if (!Directory.Exists(dataPath))
            return new string[0];

        string[] files = Directory.GetFiles(dataPath);

        for(int i=0;i<files.Length;i++)
        {
            files[i] = Path.GetFileNameWithoutExtension(files[i]);
        }

        return files;
    }

    #endregion

    public static CurrencyType CurrencyType()
    {
        int _currencyIndex = PlayerPrefs.GetInt("currency");
        CurrencyType type = (CurrencyType)_currencyIndex;
        return type;
    }

    public static int CurrentAutoSaveType()//0: 每天 1: 每周 2: 每两周 3: 每月 4: 每年 5:从不
    {
        if(PlayerPrefs.HasKey("autosave"))
        {
            return PlayerPrefs.GetInt("autosave");
        }
        else
        {
            PlayerPrefs.SetInt("autosave", 1);
            return 1;
        }
    }

    public static string CurrentTimeFormat(DateTime time, bool showHM = false)
    {
        string result = "";
        int timeformatIndex = PlayerPrefs.GetInt("timeformat");
        switch (timeformatIndex)
        {
            case 0: //     dd/mm/yyyy
                if(showHM)
                    result = time.ToString("dd/MM/yyyy HH:mm");
                else
                    result = time.ToString("dd/MM/yyyy");
                break;
            case 1: //     mm/dd/yyyy
                if (showHM)
                    result = time.ToString("MM/dd/yyyy HH:mm");
                else
                    result = time.ToString("MM/dd/yyyy");
                break;
            case 2: //     yyyy/mm/dd
                if (showHM)
                    result = time.ToString("yyyy/MM/dd HH:mm");
                else
                    result = time.ToString("yyyy/MM/dd");
                break;
        }

        return result;
    }

    public static string CurrentTimeFormat2(DateTime time)
    {
        string result = "";
        int timeformatIndex = PlayerPrefs.GetInt("timeformat");
        switch (timeformatIndex)
        {
            case 0: //     dd/mm/yyyy
                result = time.ToString("dd/MM");
                break;
            case 1: //     mm/dd/yyyy
                result = time.ToString("MM/dd");
                break;
            case 2: //     yyyy/mm/dd
                result = time.ToString("MM/dd");
                break;
        }
        return result;
    }

    public static string CurrentTimeFormatCareer(DateTime time)
    {
        string str;
        if (LuaManager.Instance._languages[Language.Instance.CurrentLanguage].name == Language.Instance.GetText("STRINGS.WORD.SIMPLIFIEDCHINESE"))
            str = time.Month + Language.Instance.GetText("STRINGS.UI.CAREERUI.COMMON.MONTH") + time.Day + Language.Instance.GetText("STRINGS.UI.CAREERUI.COMMON.DAY");
        else
            str = time.GetDateTimeFormats('M')[0].ToString();

        return str;
    }

    public static bool TutorialAvaliable()
    {
        int tutorial = 1;
        if (PlayerPrefs.HasKey("tutorial"))
        {
            tutorial = PlayerPrefs.GetInt("tutorial");
        }
        else
        {
            PlayerPrefs.SetInt("tutorial", 1);
        }

        return tutorial == 1;
    }

    /// <summary>
    /// 故事模式是否解锁
    /// </summary>
    public static bool CareerUnlock
    {
        get
        {
            int unlock = 0;
            if (PlayerPrefs.HasKey("CareerUnlock"))
            {
                unlock = PlayerPrefs.GetInt("CareerUnlock");
            }
            else
            {
                PlayerPrefs.SetInt("CareerUnlock", 0);
            }

            if(unlock == 0)
            {
                //检查是否有老存档
                int fileCount = 0;
                GameManager.Instance._saveSystem.Refresh();
                List<SaveFileInfo> gameDatafiles = GameManager.Instance._saveSystem._saveFileList;
                List<SaveFileInfo> gameDatafilesCloud = GameManager.Instance._saveSystem._saveFileListCloud;

                if (null != gameDatafiles) fileCount += gameDatafiles.Count;
                if (null != gameDatafilesCloud) fileCount += gameDatafilesCloud.Count;

                if (fileCount > 0)
                {
                    PlayerPrefs.SetInt("CareerUnlock", 1);
                    return true;
                }
            }

            return unlock == 1;
        }
        set
        {
            if(value)
                PlayerPrefs.SetInt("CareerUnlock", 1);
        }
    }
}
