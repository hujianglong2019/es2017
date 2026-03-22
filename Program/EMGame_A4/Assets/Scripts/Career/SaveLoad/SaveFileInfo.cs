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

namespace Career.SaveLoad
{
    [Serializable]
    public class SaveFileInfo
    {
        public GameSaveData _gameInfo = new GameSaveData();

        [NonSerialized]
        private FileInfo _fileInfo;
        [NonSerialized]
        private string _displayName;

        //正则表达式
        public static Regex filenameToDisplayNameRegex = new Regex("^Save(.+?)\\s*\\((\\d+)\\).sav$|Save(.+?).sav$");//Savexxx.save or Savexxx(1).save


 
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

        public static SaveFileInfo Create(string name, int saveIndex, long streamLength)
        {
            SaveFileInfo saveFileInfo = new SaveFileInfo();

            EMCareerGame instance = GameManager.Instance._careerGame;
            saveFileInfo._gameInfo.fileName = name;
            saveFileInfo._gameInfo.lastModifyDate = DateTime.Now;
            saveFileInfo._gameInfo.fileSize = (streamLength / 1024 / 1024f).ToString("F2") + "MB";
            saveFileInfo._gameInfo.saveIndex = saveIndex;

            saveFileInfo._gameInfo.gameTime = GameManager.Instance._careerGame._currentDate;
            saveFileInfo._gameInfo.playerName = GameManager.Instance._careerGame._player._nickName;
            saveFileInfo._gameInfo.modName = GameManager.Instance._careerGame._modName;
            saveFileInfo._gameInfo.playerLevel = GameManager.Instance._careerGame._player._level;
            saveFileInfo._gameInfo.gameTimeBlock = GameManager.Instance._careerGame.DayScheduleIndex.ToString();

            bool exits = false;
            foreach (var item in GameManager.Instance._saveSystemCareer._saveFileListCloud)
            {
                if (item == null)
                    continue;

                if (item._gameInfo!=null && item._gameInfo.fileName.Equals(saveFileInfo._gameInfo.fileName))
                {
                    saveFileInfo._gameInfo.createDate = item._gameInfo.createDate;
                    exits = true;
                    break;
                }
            }

            if (!exits)
                saveFileInfo._gameInfo.createDate = DateTime.Now;

            return saveFileInfo;
        }

        public string GetDisplayName()
        {
            string filename = this._fileInfo.Name;
            return filename + "(" + _gameInfo.playerName + "LV" + _gameInfo.playerLevel.ToString() + ")";
            //return this._displayName;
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
    }
}