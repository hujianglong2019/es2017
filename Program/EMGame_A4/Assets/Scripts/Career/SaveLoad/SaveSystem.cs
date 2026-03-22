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
using Ionic.Zlib;

namespace Career.SaveLoad
{
    [Serializable]
    public class GameSaveData
    {
        public string fileName;
        public DateTime createDate;
        public DateTime lastModifyDate;
        public string fileSize;

        public int saveIndex;
        public bool tutorial;
        public DateTime gameTime;
        public string gameTimeBlock;
        public string playerName;
        public int playerLevel;
        public string modName;
    }

    public class SaveSystem
    {
        public enum Status
        {
            InActive,
            Loading,
            LoadComplete,
            LoadFailed,
            Saving,
            SaveComplete,
            SaveFailed
        }

        public static readonly float _releaseVerson = 0.1f; //´ó°æ±¾ºÅ a.b
        public static readonly int _saveFileVersion = 05; //´æµµ¿ØÖÆºÅ cd
        public static readonly int _buildVerson = 58; //Ð¡°æ±¾ºÅ ef
        public string GameVerson
        {
            get
            {
                return _releaseVerson.ToString("0.0") + _saveFileVersion.ToString("00") + _buildVerson.ToString("00");
            }
        }


        public static readonly string _saveLocationCloud;
        public const string _fileExtension = "savCareer";
        private const string _fileExtensionWithDot = ".savCareer";

        private const int _saveSizeLimit = 268435456;
        private const int _saveFileSignature = 1932684653;

        private DateTime _timeCurrentOperationStarted;
        private DateTime _timeCurrentOperationPredictedToFinish;

        private float SaveDurationPrediction
        {
            get
            {
                return PlayerPrefs.GetFloat("LastSaveDuration", 10f);
            }
        }
        private float LoadDurationPrediction
        {
            get
            {
                return PlayerPrefs.GetFloat("LastLoadDuration", 10f);
            }
        }

        public Action OnLoadComplete;
        public Action OnSaveComplete;
        public Action OnGameReady;

        private Status _status;
        public EMCareerGame _loadGame = null;

        public SaveFileInfo[] _saveFileListCloud;
        public SaveFileInfo _mostRecentSave;
        private SaveFileInfo _mostRecentlyManuallySavedOrLoadedFile;
        private Exception _errorException;

        public float CurrentOperationProgress
        {
            get
            {
                TimeSpan timeSpan = DateTime.Now - this._timeCurrentOperationStarted;
                TimeSpan timeSpan2 = this._timeCurrentOperationPredictedToFinish - this._timeCurrentOperationStarted;
                return Mathf.Clamp01((float)(timeSpan.TotalSeconds / timeSpan2.TotalSeconds));
            }
        }

        static SaveSystem()
        {
            string saveLocationLocal = Path.Combine(Application.persistentDataPath, "GameSaveData").Replace('/', Path.DirectorySeparatorChar);
            _saveLocationCloud = Path.Combine(saveLocationLocal, "Cloud").Replace('/', Path.DirectorySeparatorChar);
            if (WeGameManager.Initialized)
                _saveLocationCloud = Path.Combine(saveLocationLocal, "Cloud_Wegame").Replace('/', Path.DirectorySeparatorChar);
 
            if (!Directory.Exists(_saveLocationCloud))
                Extension.RecursivelyCreateDirectory(_saveLocationCloud);
        }

        public void Update()
        {
            if (this._status == SaveSystem.Status.SaveComplete || this._status == SaveSystem.Status.SaveFailed)
            {
                GC.Collect();
                if (this.OnSaveComplete != null)
                {
                    this.OnSaveComplete();
                    this.OnSaveComplete = null;
                }

                if (this._status == SaveSystem.Status.SaveFailed)
                {
                    Debug.LogError("Saving game failed", null);
                    if (this._errorException != null)
                    {
                        Debug.LogException(this._errorException);
                    }
                }
                else
                {
                    float num = (float)(DateTime.Now - this._timeCurrentOperationStarted).TotalSeconds;
                    Debug.LogFormat("Save completed in {0} seconds", new object[]
                    {
                    num
                    });
                    this.UpdateSaveDurationPrediction(num);
                }
                this._status = SaveSystem.Status.InActive;
            }


            if (this._status == SaveSystem.Status.LoadComplete || this._status == SaveSystem.Status.LoadFailed)
            {
                if (this._status == SaveSystem.Status.LoadComplete)
                {

                    if (this.OnGameReady != null)
                    {
                        this.OnGameReady();
                        this.OnGameReady = null;
                    }

                    float num2 = (float)(DateTime.Now - this._timeCurrentOperationStarted).TotalSeconds;
                    Debug.LogFormat("Load completed in {0} seconds", new object[]
                    {
                    num2
                    });
                    this.UpdateLoadDurationPrediction(num2);

                    if (this.OnLoadComplete != null)
                    {
                        this.OnLoadComplete();
                    }
                }
                if (this.OnLoadComplete != null)
                {
                    this.OnLoadComplete = null;
                }
                if (this._status == SaveSystem.Status.LoadFailed)
                {
                    UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerLoadingGame, UIManager.CanvasType.top);
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.Login, UIManager.CanvasType.normal);
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "STRINGS.UI.SAVELOAD.LOADGAME", "STRINGS.UI.SAVELOAD.INVALIDFILE", UIDialogBtnStat.ok, null);
                    Debug.LogError("Loading game failed", null);
                }

                this._status = SaveSystem.Status.InActive;
            }
        }

        private void UpdateSaveDurationPrediction(float lastSaveDuration)
        {
            PlayerPrefs.SetFloat("LastSaveDuration", lastSaveDuration);
            PlayerPrefs.Save();
        }
        private void UpdateLoadDurationPrediction(float lastLoadDuration)
        {
            PlayerPrefs.SetFloat("LastLoadDuration", lastLoadDuration);
            PlayerPrefs.Save();
        }

        #region Delete
        public void Delete(SaveFileInfo inSaveFileInfo)
        {
            if (File.Exists(inSaveFileInfo.fileInfo.FullName))
            {
                try
                {
                    File.Delete(inSaveFileInfo.fileInfo.FullName);
                    this.Refresh();
                }
                catch (IOException)
                {

                }
            }
        }
        #endregion

        #region Save

        public void SaveAs(string saveName,int saveIndex)
        {
            string fileName = SaveSystem.SanitiseFileNameCharacters(saveName);
            string filePath = this.GetFullPathFromSaveName(fileName);
            this.SaveImplementation(filePath, saveIndex);
        }

        private void SaveImplementation(string saveName, int saveIndex)
        {
            if (this._status != SaveSystem.Status.InActive)
            {
                return;
            }
            if (GameManager.Instance._careerGame!=null)
            {
                this._timeCurrentOperationStarted = DateTime.Now;
                this._timeCurrentOperationPredictedToFinish = this._timeCurrentOperationStarted + TimeSpan.FromSeconds((double)this.SaveDurationPrediction);
                this._status = SaveSystem.Status.Saving;
                EMCareerGame careerGame = Utility.Clone(GameManager.Instance._careerGame);
                Thread thread = new Thread(delegate ()
                {
                    this.SaveData(saveName, saveIndex, ref careerGame);
                });
                thread.Start();
            }
        }

        private void SaveData(string filePath, int saveIndex, ref EMCareerGame careerGame)
        {
            try
            {
                MemoryStream memoryStreamGame = new MemoryStream();
                BinaryFormatter binFormatGame = new BinaryFormatter();
                binFormatGame.Serialize(memoryStreamGame, careerGame);

                FileInfo fileInfo = new FileInfo(filePath);
                using (FileStream fileStream = File.Create(fileInfo.FullName))
                {
                    using (BinaryWriter binaryWriter = new BinaryWriter(fileStream))
                    {
                        binaryWriter.Write(SaveSystem._saveFileSignature);
                        binaryWriter.Write(SaveSystem._saveFileVersion);
                        byte[] buff2 = GZipUtil.Compress(memoryStreamGame.ToArray());

                        SaveFileInfo saveInfo = SaveFileInfo.Create(filePath, saveIndex, buff2.Length);
                        MemoryStream memoryStreamSaveInfo = new MemoryStream();
                        BinaryFormatter binFormatSaveInfo = new BinaryFormatter();
                        binFormatSaveInfo.Serialize(memoryStreamSaveInfo, saveInfo);
                        byte[] buff1 = GZipUtil.Compress(memoryStreamSaveInfo.ToArray());

                        binaryWriter.Write((int)buff1.Length);
                        binaryWriter.Write((int)buff2.Length);
                        fileStream.Write(buff1, 0, buff1.Length);
                        fileStream.Write(buff2, 0, buff2.Length);

                        memoryStreamSaveInfo.Close();
                    }
                }

                memoryStreamGame.Close();
                this.InnerRefresh();
                this._status = SaveSystem.Status.SaveComplete;

                this._mostRecentlyManuallySavedOrLoadedFile = this.GetSaveFileInfoWithFileInfo(fileInfo);
            }
            catch (Exception ex)
            {
                this._status = SaveSystem.Status.SaveFailed;
                this._errorException = ex;
            }

            careerGame = null;

            GC.Collect();
        }
        #endregion

        #region Load

        public void Load(SaveFileInfo inSaveFileInfo, bool isContinuingGame = false)
        {
            if (inSaveFileInfo.fileInfo.Exists)
            {
                this._timeCurrentOperationStarted = DateTime.Now;
                this._timeCurrentOperationPredictedToFinish = this._timeCurrentOperationStarted + TimeSpan.FromSeconds((double)this.LoadDurationPrediction);
                this._status = SaveSystem.Status.Loading;
                Thread thread = new Thread(delegate ()
                {
                    this.LoadData(inSaveFileInfo, isContinuingGame, ref this._loadGame);
                });
                thread.Start();
            }
        }

        private void LoadData(SaveFileInfo saveFile, bool isContinuingGame, ref EMCareerGame careerGame)
        {
            bool validFile = true;
            try
            {
                using (FileStream fileStream = File.Open(saveFile.fileInfo.FullName, FileMode.Open))
                {
                    if (fileStream.Length != 0L)
                    {
                        using (BinaryReader binaryReader = new BinaryReader(fileStream))
                        {
                            int num = binaryReader.ReadInt32();
                            if (num != SaveSystem._saveFileSignature)
                            {
                                throw new SaveException("Save file is not a valid save file for this game");
                            }
                            int num2 = binaryReader.ReadInt32();
                            if (num2 < SaveSystem._saveFileVersion)
                            {
                                throw new SaveException("Save file is an old format, and no upgrade path exists - must be from an old unsupported development version");
                            }
                            if (num2 > SaveSystem._saveFileVersion)
                            {
                                throw new SaveException("Save file version is newer than the game version! It's either corrupt, or the game executable is out of date");
                            }
                            int num3 = binaryReader.ReadInt32();
                            int num4 = binaryReader.ReadInt32();
                            if (num4 > SaveSystem._saveSizeLimit)
                            {
                                throw new SaveException("Save file game data size is apparently way too big - file has either been tampered with or become corrupt");
                            }

                            byte[] inputGameInfo = binaryReader.ReadBytes(num3);
                            byte[] inputGame = binaryReader.ReadBytes(num4);

                            if (GZipUtil.IsGZipHeader(inputGameInfo))
                            {
                                inputGameInfo = GZipUtil.Decompress(inputGameInfo);
                            }

                            if (GZipUtil.IsGZipHeader(inputGame))
                            {
                                inputGame = GZipUtil.Decompress(inputGame);
                            }

                            MemoryStream memoryStream = new MemoryStream();
                            memoryStream.Write(inputGameInfo, 0, inputGameInfo.Length);
                            memoryStream.Flush();
                            memoryStream.Position = 0;

                            BinaryFormatter binFormatSaveInfo = new BinaryFormatter();
                            SaveFileInfo saveInfo = (SaveFileInfo)binFormatSaveInfo.Deserialize(memoryStream);

                            memoryStream.Close();

                            MemoryStream memorySaveStream = new MemoryStream();
                            memorySaveStream.Write(inputGame, 0, inputGame.Length);
                            memorySaveStream.Flush();
                            memorySaveStream.Position = 0;

                            BinaryFormatter binFormatSaveGame = new BinaryFormatter();
                            careerGame = (EMCareerGame)binFormatSaveGame.Deserialize(memorySaveStream);

                            memorySaveStream.Close();
                        }
                    }

                }

                if (validFile)
                {
                    this._mostRecentlyManuallySavedOrLoadedFile = saveFile;
                }

                this._status = SaveSystem.Status.LoadComplete;
            }
            catch (Exception exception)
            {
                this._errorException = exception;
                this._status = SaveSystem.Status.LoadFailed;
            }
        }
        #endregion

        public void Refresh()
        {
            if (this._status != SaveSystem.Status.InActive)
            {
                return;
            }
            this.InnerRefresh();
        }

        private void InnerRefresh()
        {
            _saveFileListCloud = new SaveFileInfo[20];
            _mostRecentSave = null;
            InnerRefreshFile(SaveSystem._saveLocationCloud, true);
        }

        void InnerRefreshFile(string path, bool isCloud)
        {
            string[] files = Directory.GetFiles(path);
            for (int i = 0; i < files.Length; i++)
            {
                if (files[i].EndsWith(SaveSystem._fileExtensionWithDot))
                {
                    FileInfo fileInfo = new FileInfo(files[i]);
                    try
                    {
                        using (FileStream fileStream = File.Open(files[i], FileMode.Open, FileAccess.Read, FileShare.Read))
                        {
                            using (BinaryReader binaryReader = new BinaryReader(fileStream))
                            {
                                int num = binaryReader.ReadInt32();
                                if (num != SaveSystem._saveFileSignature)
                                {
                                    throw new SaveException("Save file is not a valid save file for this game");
                                }
                                int num2 = binaryReader.ReadInt32();
                                if (num2 < SaveSystem._saveFileVersion)
                                {
                                    throw new SaveException("Save file is an old format, and no upgrade path exists - must be from an old unsupported development version");
                                }
                                if (num2 > SaveSystem._saveFileVersion)
                                {
                                    throw new SaveException("Save file version is newer than the game version! It's either corrupt, or the game executable is out of date");
                                }
                                int num3 = binaryReader.ReadInt32();
                                int num4 = binaryReader.ReadInt32();

                                if (num3 > SaveSystem._saveSizeLimit)
                                {
                                    throw new SaveException("Save file header size is apparently way too big - file has either been tampered with or become corrupt");
                                }

                                byte[] input = binaryReader.ReadBytes(num3);
                                if (GZipUtil.IsGZipHeader(input))
                                {
                                    input = GZipUtil.Decompress(input);
                                }

                                MemoryStream memoryStream = new MemoryStream();
                                memoryStream.Write(input, 0, input.Length);
                                memoryStream.Flush();
                                memoryStream.Position = 0;
                                BinaryFormatter binFormatSaveInfo = new BinaryFormatter();
                                SaveFileInfo saveFileInfo = (SaveFileInfo)binFormatSaveInfo.Deserialize(memoryStream);
                                memoryStream.Close();

                                saveFileInfo.fileInfo = fileInfo;
                                _saveFileListCloud[saveFileInfo._gameInfo.saveIndex] = saveFileInfo;
                                if (this._mostRecentSave == null || saveFileInfo._gameInfo.lastModifyDate > this._mostRecentSave._gameInfo.lastModifyDate)
                                {
                                    this._mostRecentSave = saveFileInfo;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        /*target.Add(new SaveFileInfo
                        {
                            fileInfo = fileInfo,
                            isBroken = true
                        });*/

                        this._errorException = ex;
                        Debug.LogWarning(ex.Message);
                    }
                }
            }
        }

        private string GetFullPathFromSaveName(string inSaveName)
        {
            string text = SaveSystem.SanitiseFileNameCharacters(inSaveName);
            text = "Save" + text;
            string directoryPath = SaveSystem._saveLocationCloud;
            int num = 260 - (directoryPath.Length + 1 + text.Length + SaveSystem._fileExtensionWithDot.Length + 1);
            if (num < 0)
            {
                if (-num > text.Length)
                {
                    throw new PathTooLongException("Path to save game is too long, even for blank save file name! Save directory must be a very long path");
                }
                text = text.Substring(0, text.Length + num);
            }
            return Path.Combine(directoryPath, text + SaveSystem._fileExtensionWithDot);
        }

        public static string SanitiseFileNameCharacters(string s)
        {
            string text = s;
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
            return text;
        }

        private SaveFileInfo GetSaveFileInfoWithFileInfo(FileInfo fileInfo)
        {
            for (int i = 0; i < this._saveFileListCloud.Length; i++)
            {
                if (this._saveFileListCloud[i] !=null && this._saveFileListCloud[i].fileInfo.FullName == fileInfo.FullName)
                {
                    return this._saveFileListCloud[i];
                }
            }
            return null;
        }

        public void ClearRecentlyFile()
        {
            _mostRecentlyManuallySavedOrLoadedFile = null;
        }
    }
}


