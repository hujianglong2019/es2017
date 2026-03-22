using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading;
using UnityEngine;

public enum SaveType
{
    Normal = 0,
    Quick = 1,
    Auto = 2,
}

[Serializable]
public class SaveFileInfo
{
    [Serializable]
    public class SaveInfo
    {
        public DateTime date;
        public VersionNumber version;
        public SaveType type;
        public bool isCloud;
    }

    public SaveFileInfo.SaveInfo _saveInfo = new SaveInfo();
    public GameSaveData _gameInfo = new GameSaveData();

    [NonSerialized]
    private FileInfo _fileInfo;
    [NonSerialized]
    private string _displayName;

    //正则表达式
    public static Regex autosavePathAllBracketsRegex = new Regex("(( \\(\\d+\\))+)$");//(1)(2)
    public static Regex autosavePathLastBracketsRegex = new Regex(" \\(\\d+\\)$");//(1)
    private static Regex autosavePathLastBracketsAndExtensionRegex = new Regex("( \\(\\d+\\))\\.sav$");//(1).sav
    public static Regex filenameToDisplayNameRegex = new Regex("^Save(.+?)\\s*\\((\\d+)\\).sav$|Save(.+?).sav$");//Savexxx.save or Savexxx(1).save


    public string FilenameNoAutoSave
    {
        get
        {
            return SaveFileInfo.DisplayNameToSaveName(this._displayName);
        }
    }
    public int AutoSaveVersion
    {
        get
        {
            return SaveFileInfo.DisplayNameToAutoSave(this._displayName);
        }
    }
    public bool isBroken
    {
        get;
        set;
    }
    public FileInfo fileInfo
    {
        get
        {
            return this._fileInfo;
        }
        set
        {
            this._fileInfo = value;
            this._displayName = this.CalculateDisplayName();
        }
    }

    public static SaveFileInfo Create(string name, SaveType saveType, long streamLength, DateTime date)
    {
        SaveFileInfo saveFileInfo = new SaveFileInfo();
        saveFileInfo._saveInfo = new SaveFileInfo.SaveInfo
        {
            date = DateTime.Now,
            version = GameVersionNumber.version,
            type = saveType
        };

        EMGame instance = GameManager.Instance._game;
        saveFileInfo._gameInfo.gameTime = date;
        saveFileInfo._gameInfo.tutorial = instance._tutorial;
        saveFileInfo._gameInfo.clubName = instance.GetPlayerClub()._data.name;
        saveFileInfo._gameInfo.fileName = name;
        saveFileInfo._gameInfo.nation = instance.GetPlayerClub()._data.nation.ToString();
        saveFileInfo._gameInfo.region = instance.GetPlayerClub()._data.region;
        saveFileInfo._gameInfo.clubIcon = instance.GetPlayerClub()._data.figure;
        saveFileInfo._gameInfo.clubName = instance.GetPlayerClub()._data.name;
        saveFileInfo._gameInfo.competitionIcon = instance.GetPlayerClub().GetHighestTeam().GetCurrentLeague().Const.icon;
        saveFileInfo._gameInfo.competitionName = instance.GetPlayerClub().GetHighestTeam().GetCurrentLeague().Const.name;
        saveFileInfo._gameInfo.clubLevel = instance.GetPlayerClub()._data.level;
        saveFileInfo._gameInfo.fund = instance._finance.CirculatingFund;
        saveFileInfo._gameInfo.followers = instance.GetPlayerClub()._data.Follower;

        saveFileInfo._gameInfo.lastModifyDate = DateTime.Now;
        saveFileInfo._gameInfo.fileSize = (streamLength / 1024 / 1024f).ToString("F2") + "MB";

        bool exits = false;
        foreach (var item in GameManager.Instance._saveSystem._saveFileList)
        {
            if(item._gameInfo.fileName.Equals(saveFileInfo._gameInfo.fileName))
            {
                saveFileInfo._gameInfo.createDate = item._gameInfo.createDate;
                exits = true;
                break;
            }
        }

        if(!exits)
            saveFileInfo._gameInfo.createDate = DateTime.Now;

        return saveFileInfo;
    }
    public string GetDisplayName()
    {
        return this._displayName;
    }
    public string GetAutoSaveName()
    {
        int autoVerson = AutoSaveVersion;
        if (autoVerson < 5)
            autoVerson++;
        else
            autoVerson = 1;

        return TrimAutoSaves(_displayName) + "(" + autoVerson + ")";
    }
    public static string DisplayNameToSaveName(string inDisplayName)
    {
        string text = SaveFileInfo.TrimAutoSaves(inDisplayName);
        char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
        for (int i = 0; i < invalidFileNameChars.Length; i++)
        {
            char oldChar = invalidFileNameChars[i];
            text = text.Replace(oldChar, '_');
        }
        char[] invalidPathChars = Path.GetInvalidPathChars();
        for (int j = 0; j < invalidPathChars.Length; j++)
        {
            char oldChar2 = invalidPathChars[j];
            text = text.Replace(oldChar2, '_');
        }
        return text.ToLowerInvariant();
    }
    public static string TrimAutoSaves(string inDisplayName)
    {
        Match match = SaveFileInfo.autosavePathAllBracketsRegex.Match(inDisplayName);
        if (match.Success)
        {
            return inDisplayName.Substring(0, match.Index);
        }
        return inDisplayName;
    }
    public static int DisplayNameToAutoSave(string inDisplayName)
    {
        Match match = SaveFileInfo.autosavePathLastBracketsRegex.Match(inDisplayName);
        if (match.Success)
        {
            string value = inDisplayName.Substring(match.Index + 2, match.Length - 3);
            return Convert.ToInt32(value);
        }
        return 0;
    }
    private string CalculateDisplayName()
    {
        StringBuilder stringBuilder = StringBuilderCache.Acquire();
        Match match = SaveFileInfo.filenameToDisplayNameRegex.Match(this.fileInfo.Name);
        if (match.Success)
        {
            if (match.Groups[1].Success)
            {
                stringBuilder.Append(match.Groups[1].Value);
                stringBuilder.Append(" (");
                stringBuilder.Append(match.Groups[2].Value);
                stringBuilder.Append(")");
            }
            else
            {
                stringBuilder.Append(match.Groups[3].Value);
            }
        }

        string result = StringBuilderCache.GetStringAndRelease(stringBuilder);
        return result;
    }
    public string GetPathOfMainSaveIfExists()
    {
        Match match = SaveFileInfo.autosavePathLastBracketsAndExtensionRegex.Match(this.fileInfo.FullName);
        if (match.Success)
        {
            return this.fileInfo.FullName.Substring(0, match.Index) + ".sav";
        }
        return this.fileInfo.FullName;
    }
}