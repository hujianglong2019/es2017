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


[Serializable]
public class GameSaveData
{
    public string fileName;
    public DateTime createDate;
    public DateTime lastModifyDate;
    public string fileSize;
    public string clubIcon;
    public string clubName;
    public string nation;
    public string region;
    public string competitionName;
    public string competitionIcon;
    public int clubLevel;
    public long fund;
    public int followers;
    public DateTime gameTime;
    public bool tutorial;
}

[Serializable]
public class CloudFile
{
    public int signature;
    public int verson;
    public int saveInfoLength;
    public int gameLength;
    public byte[] saveInfoContent;
    public byte[] gameContent;
}

[Serializable]
public class CloudFileInfo
{
    public string fileName;
    public SaveFileInfo saveInfo;

    public CloudFileInfo(string name, SaveFileInfo info)
    {
        fileName = name;
        saveInfo = info;
    }
}

public class SaveSystem
{
    public enum DirectoryLocation
    {
        Local,
        Cloud
    }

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

    public static readonly string _saveLocationLocal;
    public static readonly string _saveLocationCloud;
    public static readonly float _releaseVerson = 0.1f; //大版本号 a.b
    public static readonly int _saveFileVersion = 05; //存档控制号 cd
    public static readonly int _buildVerson = 62; //小版本号 ef
    public const string _fileExtension = "sav";
    private const string _fileExtensionWithDot = ".sav";

    //public static readonly string _fileListPath = "UserFilesList.cloud";

    private const int _saveSizeLimit = 268435456;
    private const int _saveFileSignature = 1932684653;

    private DateTime _timeCurrentOperationStarted;
    private DateTime _timeCurrentOperationPredictedToFinish;

    public string GameVerson
    {
        get
        {
            return  _releaseVerson.ToString("0.0") + _saveFileVersion.ToString("00") + _buildVerson.ToString("00");
        }
    }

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
    public EMGame _loadGame = null;
    public List<SaveFileInfo> _saveFileList;
    public List<SaveFileInfo> _saveFileListCloud;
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

    /**
    #region Cloud Files

    public List<CloudFileInfo> _cloudFiles;

    public void AddCloudFile(string name, SaveFileInfo info)
    {
        if (null == _cloudFiles) return;

        bool modify = false;
        for (int i = 0; i < _cloudFiles.Count; i++)
        {
            if (_cloudFiles[i].fileName.Equals(name))
            {
                _cloudFiles[i] = new CloudFileInfo(name, info);
                modify = true;
                break;
            }
        }

        if(!modify)
            _cloudFiles.Add(new CloudFileInfo(name, info));

        SaveUserCloudFilesList();
    }

    void RemoveCloudFile(string name)
    {
        if (null == _cloudFiles) return;

        if (DeleteFileOnCloud(name))
        {
            for (int i = 0; i < _cloudFiles.Count; i++)
            {
                if (_cloudFiles[i].fileName.Equals(name))
                {
                    _cloudFiles.RemoveAt(i);
                    SaveUserCloudFilesList();
                    break;
                }
            }
        }
    }

    public void CloudInit()
    {
        if (SteamManager.Initialized)
        {
            if (!SteamManager.Instance.CheckFileListExists())
            {
                _cloudFiles = new List<CloudFileInfo>();
                SaveUserCloudFilesList();
            }
        }
    }

    public bool FileIsCloud(SaveFileInfo save)
    {
        string fileName = save.GetDisplayName();
        if (null != _cloudFiles)
        {
            foreach (var item in _cloudFiles)
            {
                if (item.fileName.Equals(fileName) && save._saveInfo.date == item.saveInfo._saveInfo.date)
                {
                    return true;
                }
            }
        }
        return false;
    }

    void SaveUserCloudFilesList()
    {
        if (null != _cloudFiles)
            UploadFileToCloud(_fileListPath, _cloudFiles);
    }

    void UploadFileToCloud(string name, object obj)
    {
        if (SteamManager.Initialized)
        {
            //if (isFile)
            //    name = "Save" + name;

            Byte[] content = new byte[] { };

            BinaryFormatter b = new BinaryFormatter();
            using (MemoryStream m = new MemoryStream())
            {
                b.Serialize(m, obj);
                content = m.GetBuffer();
            }

            SteamManager.Instance.UploadFileToCloud(name, content);
        }
    }

    bool DeleteFileOnCloud(string name)
    {
        if(SteamManager.Initialized)
        {
            return SteamManager.Instance.DeleteFileOnCloud(name);
        }
        return false;
    }

    #endregion
    **/
    static SaveSystem()
    {
        _saveLocationLocal = Path.Combine(Application.persistentDataPath, "GameSaveData").Replace('/', Path.DirectorySeparatorChar);
        _saveLocationCloud = Path.Combine(_saveLocationLocal, "Cloud").Replace('/', Path.DirectorySeparatorChar);
        if(WeGameManager.Initialized)
            _saveLocationCloud = Path.Combine(_saveLocationLocal, "Cloud_Wegame").Replace('/', Path.DirectorySeparatorChar);

        if (!Directory.Exists(_saveLocationLocal))
            Extension.RecursivelyCreateDirectory(_saveLocationLocal);
        if (!Directory.Exists(_saveLocationCloud))
            Extension.RecursivelyCreateDirectory(_saveLocationCloud);

        string dataPath = Path.Combine(_saveLocationLocal, "ClubData").Replace('/', Path.DirectorySeparatorChar);
        if (!Directory.Exists(dataPath))
            ResourceManager.RecursivelyCreateDirectory(dataPath);

        //不需要每次都拷贝？
        for(int i=1;i<=13;i++)
        {
            string fileName = "ClubData/" + i.ToString() + ".png";
            string s = Path.Combine(Application.streamingAssetsPath, fileName).Replace('/', Path.DirectorySeparatorChar);
            string d = Path.Combine(SaveSystem._saveLocationLocal, fileName).Replace('/', Path.DirectorySeparatorChar);
            if(!File.Exists(d))
                ResourceManager.CopyFile(s, d);
        }

        dataPath = Path.Combine(SaveSystem._saveLocationLocal, "PlayerData").Replace('/', Path.DirectorySeparatorChar);
        if (!Directory.Exists(dataPath))
            ResourceManager.RecursivelyCreateDirectory(dataPath);

        for (int i = 1; i <= 23; i++)
        {
            string fileName = "PlayerData/" + i.ToString() + ".png";
            string s = Path.Combine(Application.streamingAssetsPath, fileName).Replace('/', Path.DirectorySeparatorChar);
            string d = Path.Combine(SaveSystem._saveLocationLocal, fileName).Replace('/', Path.DirectorySeparatorChar);
            if (!File.Exists(d))
                ResourceManager.CopyFile(s, d);
        }

        dataPath = Path.Combine(SaveSystem._saveLocationLocal, "CoachData").Replace('/', Path.DirectorySeparatorChar);
        if (!Directory.Exists(dataPath))
            ResourceManager.RecursivelyCreateDirectory(dataPath);

        for (int i = 1; i <= 15; i++)
        {
            string fileName = "CoachData/coach_" + i.ToString() + ".png";
            string s = Path.Combine(Application.streamingAssetsPath, fileName).Replace('/', Path.DirectorySeparatorChar);
            string d = Path.Combine(SaveSystem._saveLocationLocal, fileName).Replace('/', Path.DirectorySeparatorChar);
            if (!File.Exists(d))
                ResourceManager.CopyFile(s, d);
        }

        dataPath = Path.Combine(SaveSystem._saveLocationLocal, "ObserverData").Replace('/', Path.DirectorySeparatorChar);
        if (!Directory.Exists(dataPath))
            ResourceManager.RecursivelyCreateDirectory(dataPath);

        for (int i = 1; i <= 15; i++)
        {
            string fileName = "ObserverData/observers_" + i.ToString() + ".png";
            string s = Path.Combine(Application.streamingAssetsPath, fileName).Replace('/', Path.DirectorySeparatorChar);
            string d = Path.Combine(SaveSystem._saveLocationLocal, fileName).Replace('/', Path.DirectorySeparatorChar);
            if (!File.Exists(d))
                ResourceManager.CopyFile(s, d);
        }

        dataPath = Path.Combine(SaveSystem._saveLocationLocal, "SecretaryData").Replace('/', Path.DirectorySeparatorChar);
        if (!Directory.Exists(dataPath))
            ResourceManager.RecursivelyCreateDirectory(dataPath);

        for (int i = 1; i <= 5; i++)
        {
            string fileName = "SecretaryData/secretary_" + i.ToString() + ".png";
            string s = Path.Combine(Application.streamingAssetsPath, fileName).Replace('/', Path.DirectorySeparatorChar);
            string d = Path.Combine(SaveSystem._saveLocationLocal, fileName).Replace('/', Path.DirectorySeparatorChar);
            //if (!File.Exists(d))
                ResourceManager.CopyFile(s, d);
        }

        for (int i = 1; i <= 5; i++)
        {
            string fileName = "SecretaryData/secretary_" + i.ToString() + "_halflength.png";
            string s = Path.Combine(Application.streamingAssetsPath, fileName).Replace('/', Path.DirectorySeparatorChar);
            string d = Path.Combine(SaveSystem._saveLocationLocal, fileName).Replace('/', Path.DirectorySeparatorChar);
            if (!File.Exists(d))
                ResourceManager.CopyFile(s, d);
        }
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
                UIManager.Instance.Command(UIOperation.Hide, UIModelName.LoginLoading, UIManager.CanvasType.normal);
                UIManager.Instance.Command(UIOperation.Show, UIModelName.Login, UIManager.CanvasType.normal);
                UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top, "STRINGS.UI.SAVELOAD.LOADGAME", "STRINGS.UI.SAVELOAD.INVALIDFILE", UIDialogBtnStat.ok, null);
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
        //RemoveCloudFile(inSaveFileInfo.GetDisplayName());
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
    public void AutoSave()
    {
        if (null != _mostRecentlyManuallySavedOrLoadedFile)
            SaveAs(_mostRecentlyManuallySavedOrLoadedFile.GetAutoSaveName(), SaveType.Auto, false);
        else
        {
            Save(); //新建游戏的第一次自动保存使用快速存档，以实现同名存档的区分
            //SaveAs(defaultSaveName + "(1)", true, false);
        }
    }
    public void Save()
    {
        SaveAs(this.nextSaveName, SaveType.Normal, false);
    }
    public void SaveAs(string saveName, SaveType saveType, bool forceOverwrite)
    {
        string fileName = SaveSystem.SanitiseFileNameCharacters(saveName);
        string filePath = this.GetFullPathFromSaveName(fileName);
        this.SaveImplementation(filePath, saveType, true, new DateTime(GameManager.Instance._game.CurrentDate.Year, GameManager.Instance._game.CurrentDate.Month, GameManager.Instance._game.CurrentDate.Day));
    }
    private void SaveImplementation(string saveName, SaveType saveType, bool forceOverwrite, DateTime date)
    {
        if (this._status != SaveSystem.Status.InActive)
        {
            return;
        }
        if (GameManager.Instance.IsGameActive())
        {
            this._timeCurrentOperationStarted = DateTime.Now;
            this._timeCurrentOperationPredictedToFinish = this._timeCurrentOperationStarted + TimeSpan.FromSeconds((double)this.SaveDurationPrediction);
            this._status = SaveSystem.Status.Saving;
            EMGame game = Utility.Clone(GameManager.Instance._game);
            Thread thread = new Thread(delegate()
            {
                this.SaveData(saveName, saveType, forceOverwrite, date, ref game);
            });
            thread.Start();
        }
    }
    private void SaveData(string filePath, SaveType saveType, bool forceOverwrite, DateTime date, ref EMGame game)
    {
        try
        {
            MemoryStream memoryStreamGame = new MemoryStream();
            BinaryFormatter binFormatGame = new BinaryFormatter();
            binFormatGame.Serialize(memoryStreamGame, game);

            FileInfo fileInfo = new FileInfo(filePath);
            using (FileStream fileStream = File.Create(fileInfo.FullName))
            {
                using (BinaryWriter binaryWriter = new BinaryWriter(fileStream))
                {
                    binaryWriter.Write(SaveSystem._saveFileSignature);
                    binaryWriter.Write(SaveSystem._saveFileVersion);
                    byte[] buff2 = GZipUtil.Compress(memoryStreamGame.ToArray());

                    SaveFileInfo saveInfo = SaveFileInfo.Create(filePath, saveType, buff2.Length, date);
                    saveInfo._saveInfo.isCloud = game._isCloud;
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
      
            //if (saveInfo._saveInfo.isCloud)
            //{
            //    AddCloudFile(saveInfo.GetDisplayName(), saveInfo);

            //    CloudFile cloudFile = new CloudFile();
            //    cloudFile.signature = _saveFileSignature;
            //    cloudFile.verson = _saveFileVersion;
            //    cloudFile.saveInfoLength = (int)memoryStreamSaveInfo.Length;
            //    cloudFile.gameLength = (int)memoryStreamGame.Length;
            //    cloudFile.saveInfoContent = memoryStreamSaveInfo.ToArray();
            //    cloudFile.gameContent = memoryStreamGame.ToArray();
            //    UploadFileToCloud(saveInfo.GetDisplayName(), cloudFile);

            //    //TODO: 云存档可能会拖慢速度 是否添加读条？
            //}
            //else
            //{
            //    //RemoveCloudFile(saveInfo.GetDisplayName());
            //}
           
            memoryStreamGame.Close();
            this.InnerRefresh();
            this._status = SaveSystem.Status.SaveComplete;

            //if (!isAutoSave)
            {
                this._mostRecentlyManuallySavedOrLoadedFile = this.GetSaveFileInfoWithFileInfo(fileInfo, game._isCloud);
            }
        }
        catch (Exception ex)
        {
            this._status = SaveSystem.Status.SaveFailed;
            this._errorException = ex;
        }

        game = null;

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
            Thread thread = new Thread(delegate()
            {
                this.LoadData(inSaveFileInfo, isContinuingGame, ref this._loadGame);
            });
            thread.Start();
        }
    }
    private void LoadData(SaveFileInfo saveFile, bool isContinuingGame, ref EMGame targetGame)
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

                        if (!saveInfo._saveInfo.version.ToString().Equals(GameVersionNumber.version.ToString())) //版本不对 不再加载
                        {
                            validFile = false;
                            OnLoadComplete = null;
                            OnLoadComplete = (Action)Action.Combine(OnLoadComplete, new Action(() => {
                                UIManager.Instance.Command(UIOperation.Hide, UIModelName.LoginLoading, UIManager.CanvasType.normal);
                                UIManager.Instance.Command(UIOperation.Show, UIModelName.Login, UIManager.CanvasType.normal);
                                UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "STRINGS.UI.SAVELOAD.LOAD", "STRINGS.UI.SAVELOAD.INVALIDFILE", UIDialogBtnStat.ok, null);
                            }));
                        }
                        else
                        {
                            MemoryStream memorySaveStream = new MemoryStream();
                            memorySaveStream.Write(inputGame, 0, inputGame.Length);
                            memorySaveStream.Flush();
                            memorySaveStream.Position = 0;

                            BinaryFormatter binFormatSaveGame = new BinaryFormatter();
                            targetGame = (EMGame)binFormatSaveGame.Deserialize(memorySaveStream);

                            memorySaveStream.Close();
                        }
                    }
                }

            }

            if (validFile)
            {
                this._mostRecentlyManuallySavedOrLoadedFile = saveFile;

                if (isContinuingGame && saveFile._saveInfo.type == SaveType.Auto)
                {
                    FileInfo fileInfo = new FileInfo(saveFile.GetPathOfMainSaveIfExists());
                    SaveFileInfo saveFileInfoWithFileInfo = this.GetSaveFileInfoWithFileInfo(fileInfo, targetGame._isCloud);
                    if (saveFileInfoWithFileInfo != null)
                    {
                        this._mostRecentlyManuallySavedOrLoadedFile = saveFileInfoWithFileInfo;
                    }
                }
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
        _saveFileList = new List<SaveFileInfo>();
        _saveFileListCloud = new List<SaveFileInfo>();
        _mostRecentSave = null;

        InnerRefreshFile(_saveFileList, GetDirectoryPath(), false);
        InnerRefreshFile(_saveFileListCloud, GetCloudDirectoryPath(), true);
    }

    void InnerRefreshFile(List<SaveFileInfo> target, string path, bool isCloud)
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
                            saveFileInfo._saveInfo.isCloud = isCloud;
                            target.Add(saveFileInfo);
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

        Dictionary<string, DateTime> datesByFilenameNoAutoSave = new Dictionary<string, DateTime>();
        foreach (SaveFileInfo current in target)
        {
            if (!current.isBroken)
            {
                string filenameNoAutoSave = current.FilenameNoAutoSave;
                if (!datesByFilenameNoAutoSave.ContainsKey(filenameNoAutoSave))
                {
                    datesByFilenameNoAutoSave.Add(filenameNoAutoSave, current._saveInfo.date);
                }
                else
                {
                    if (current._saveInfo.date > datesByFilenameNoAutoSave[filenameNoAutoSave])
                    {
                        datesByFilenameNoAutoSave[filenameNoAutoSave] = current._saveInfo.date;
                    }
                }
            }
        }

        target.Sort(delegate (SaveFileInfo x, SaveFileInfo y)
        {
            if (x.isBroken)
            {
                if (y.isBroken)
                {
                    return 0;
                }
                return 1;
            }
            else
            {
                if (y.isBroken)
                {
                    return -1;
                }
                string filenameNoAutoSave2 = x.FilenameNoAutoSave;
                string filenameNoAutoSave3 = y.FilenameNoAutoSave;
                if (filenameNoAutoSave2 == filenameNoAutoSave3)
                {
                    return y._saveInfo.date.CompareTo(x._saveInfo.date);
                }
                return datesByFilenameNoAutoSave[filenameNoAutoSave3].CompareTo(datesByFilenameNoAutoSave[filenameNoAutoSave2]);
            }
        });
    }

    private string GetDirectoryPath()
    {
        return SaveSystem._saveLocationLocal;
    }

    private string GetCloudDirectoryPath()
    {
        return SaveSystem._saveLocationCloud;
    }

    private string GetFullPathFromSaveName(string inSaveName)
    {
        string text = SaveSystem.SanitiseFileNameCharacters(inSaveName);
        text = "Save" + text;
        string directoryPath = GameManager.Instance._game._isCloud ? GetCloudDirectoryPath() : GetDirectoryPath();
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

    public string nextSaveName
    {
        get
        {
            if (this._mostRecentlyManuallySavedOrLoadedFile != null)
            {
                string displayName = _mostRecentlyManuallySavedOrLoadedFile.GetDisplayName();
                return SaveFileInfo.TrimAutoSaves(displayName);
            }
            return this.defaultSaveName;
        }
    }
    public string defaultSaveName
    {
        get
        {
            string text = GameManager.Instance._game.GetPlayerClub()._data.name;
            string text2 = text;
            int num = 1;
            while (this.SavingWithSaveNameWouldOverwriteExistingSave(text2) && num <= 10)
            {
                num++;
                text2 = text + " " + num;
            }
            if (num >= 10)
            {
                return text;
            }
            return text2;
        }
    }
    public bool SavingWithSaveNameWouldOverwriteExistingSave(string name)
    {
        string fullPathFromSaveName = this.GetFullPathFromSaveName(name);
        return File.Exists(fullPathFromSaveName);
    }

    private SaveFileInfo GetSaveFileInfoWithFileInfo(FileInfo fileInfo, bool isCloud)
    {
        if (!isCloud)
        {
            for (int i = 0; i < this._saveFileList.Count; i++)
            {
                if (this._saveFileList[i].fileInfo.FullName == fileInfo.FullName)
                {
                    return this._saveFileList[i];
                }
            }
        }
        else
        {
            for (int i = 0; i < this._saveFileListCloud.Count; i++)
            {
                if (this._saveFileListCloud[i].fileInfo.FullName == fileInfo.FullName)
                {
                    return this._saveFileListCloud[i];
                }
            }
        }
        return null;
    }

    public List<GameSaveData> GetGameSaveDatas()
    {
        string dataPath = GameConst.GameSaveDataPath;

        string fileName = "file://" + Path.Combine(dataPath, "fileList").Replace('/'
               , Path.DirectorySeparatorChar);

        List<GameSaveData> gameData = new List<GameSaveData>();

        if (!File.Exists(Path.Combine(dataPath, "fileList").Replace('/'
               , Path.DirectorySeparatorChar)))
            return gameData;

        WWW www = new WWW(fileName);
        while (!www.isDone)
        {

        }

        MemoryStream fStream = null;
        fStream = new MemoryStream(www.bytes);

        try
        {
            BinaryFormatter binFormat = new BinaryFormatter();//创建二进制序列化器
            gameData = (List<GameSaveData>)binFormat.Deserialize(fStream);//反序列化对象
        }
        catch (SerializationException e)
        {
            Console.WriteLine("Failed to deserialize. Reason: " + e.Message);
            throw;
        }
        finally
        {
            fStream.Close();
        }

        gameData.Sort((x, y) => y.lastModifyDate.CompareTo(x.lastModifyDate));

        return gameData;
    }

    public void ClearRecentlyFile()
    {
        _mostRecentlyManuallySavedOrLoadedFile = null;
    }

    public string FileNameFilter(string fileName)
    {
        string s = fileName;

        s = s.Replace(":", "");
        s = s.Replace("*", "");
        s = s.Replace("\\", "");
        s = s.Replace("/", "");
        s = s.Replace("\"", "");
        s = s.Replace("<", "");
        s = s.Replace(">", "");
        s = s.Replace("|", "");
        s = s.Replace("?", "");

        return s;
    }

    /*
  
   
   
    private string GetNextAutoSaveName(string inDisplayName)
    {
        string b = SaveFileInfo.DisplayNameToSaveName(inDisplayName);
        string text = SaveFileInfo.TrimAutoSaves(inDisplayName);
        int settingInt = App.instance.preferencesManager.GetSettingInt(Preference.pName.Game_NumberRollingAutosaves, false);
        global::Debug.Assert(settingInt >= 0);
        global::Debug.Assert(settingInt <= 5);
        bool[] array = new bool[6];
        int i = 0;
        int num = -1;
        int num2 = -1;
        global::Debug.Assert(this.mSaveFileList != null, "mSaveFileList != null");
        while (i < this.mSaveFileList.Count)
        {
            SaveFileInfo saveFileInfo = this.mSaveFileList[i];
            if (!saveFileInfo.isBroken)
            {
                if (saveFileInfo.FilenameNoAutoSave == b)
                {
                    if (saveFileInfo.AutoSaveVersion < array.Length)
                    {
                        array[saveFileInfo.AutoSaveVersion] = true;
                    }
                    if (num == -1)
                    {
                        num = i;
                    }
                }
                else
                {
                    if (num != -1)
                    {
                        break;
                    }
                }
            }
            i++;
        }
        if (!array[0])
        {
            return text;
        }
        if (num != -1)
        {
            num2 = i - num;
        }
        i = num + settingInt - 1;
        if (i < num + num2 - 1)
        {
            int autoSaveVersion = this.mSaveFileList[i].AutoSaveVersion;
            if (autoSaveVersion == 0)
            {
                if (settingInt > 1)
                {
                    autoSaveVersion = this.mSaveFileList[i - 1].AutoSaveVersion;
                }
                else
                {
                    autoSaveVersion = this.mSaveFileList[i + 1].AutoSaveVersion;
                }
            }
            return string.Format("{0} ({1})", text, autoSaveVersion);
        }
        for (i = 1; i < array.Length; i++)
        {
            if (!array[i])
            {
                return string.Format("{0} ({1})", text, i);
            }
        }
        return string.Format("{0} ({1})", text, 0);
    }
   
    public bool SavingWithSaveNameWouldOverwriteExistingSave(string name)
    {
        string fullPathFromSaveName = this.GetFullPathFromSaveName(name);
        return File.Exists(fullPathFromSaveName);
    }*/
}
