using UnityEngine;
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.RegularExpressions;
using LuaInterface;
using System.Threading;

[Serializable]
public class MobaGameRecordFileInfo
{
    public string fileName;
    public string filePath;
    public string fileSize;
    public DateTime createDate;
    public VersionNumber recordFileVersion;

    [NonSerialized]
    private FileInfo _fileInfo;
    public FileInfo fileInfo
    {
        get
        {
            return this._fileInfo;
        }
        set
        {
            this._fileInfo = value;
        }
    }

    public MobaGameRecordFileInfo(string filename, string filepath, long streamLength, DateTime date)
    {
        fileName = filename;
        filePath = filepath;
        createDate = date;
        fileSize = (streamLength / 1024 / 1024f).ToString("F2") + "MB";
        recordFileVersion = MobaGameRecord._version;
    }
}

[Serializable]
public class MobaGameRecord
{
    public static string SaveLocationLocal
    {
        get { return Path.Combine(Application.persistentDataPath, "GameRecordData"); }
    }

    public static readonly string _fileExtensionWithDot = ".record";
    public static readonly VersionNumber _version = new VersionNumber
    {
        major = 1,
        minor = 0,
        patch = 0,
        preReleaseVersion = string.Empty,
        buildMetadata = "1292.20161101.1305"
    };

    public const int _saveSizeLimit = 268435456;
    public const int _saveFileSignature = 1932684653;
    public static readonly int _saveFileVersion = 04;
    public const int _maxSaveCount = 100;

    public string _versionStr;
    public int _simSeed;
    public DateTime _time;
    public EMTeam _team1;
    public EMTeam _team2;
    public EMClub _club1;
    public EMClub _club2;
    public int _leagueID;

    public int _matchIndex;
    public int _matchTickCount;

    public EMTeamMember[] _teamMember1;
    public EMTeamMember[] _teamMember2;

    public List<LuaManager.CfgChampions> _teamHero1, _teamHero2;

    public Dictionary<int, int[]> _team1TacticSettings;
    //public Dictionary<int, int[]> _team2TacticSettings; //AI不会变 所以不记录了

    public List<MobaTaskChunk> _dynamicMobaTaskChunk1;
    public List<MobaTaskChunk> _dynamicMobaTaskChunk2;

    public List<int> _eventChoice; //事件选择

    public string _saveName;

    public MobaGameRecord()
    {

    }

    public MobaGameRecord(MobaCoreGame game)
    {
        _versionStr = _version.ToString();
        _simSeed = game._seed;
        _time = DateTime.Now;
        _team1 = game._teams[0]._team;
        _team2 = game._teams[1]._team;
        _club1 = _team1.GetClub();
        _club2 = _team2.GetClub();
        _saveName = _time.ToString("yyyy_MM_dd_HH_mm_ss") + "_" + _simSeed.ToString();

        _eventChoice = new List<int>();
        for (int i = 0; i < MobaGame.Instance.EventController._eventChoice.Count; i++)
        {
            _eventChoice.Add(MobaGame.Instance.EventController._eventChoice[i]);
        }

        EMCompetition cp = _team1.GetCurrentLeague();
        if(cp!=null)
            _leagueID = cp.competitionId;

        _matchIndex = game._matchBOIndex;
        _matchTickCount = game._tickCount;
        _team1TacticSettings = game._team1TacticSettings;

        _teamMember1 = new EMTeamMember[5];
        _teamMember2 = new EMTeamMember[5];
        for (int i = 0; i < 5; i++)
        {
            _teamMember1[i] = game._teams[0]._players[i]._teamMember;
            _teamMember2[i] = game._teams[1]._players[i]._teamMember;
        }

        _teamHero1 = new List<LuaManager.CfgChampions>();
        for (int i = 0; i < 5; i++)
        {
            _teamHero1.Add(game._teams[0]._players[i]._mobaPlayerChampion._champion);
        }

        _teamHero2 = new List<LuaManager.CfgChampions>();
        for (int i = 0; i < 5; i++)
        {
            _teamHero2.Add(game._teams[1]._players[i]._mobaPlayerChampion._champion);
        }
    }

    private string GetPathFromSaveName(string inSaveName)
    {
        string text = SaveSystem.SanitiseFileNameCharacters(inSaveName);
        text = "Moba_" + text;

        if (_team2._club==null)
            return text + "_test" + MobaGameRecord._fileExtensionWithDot;

        return text + "_" + _team2._club._data.name + MobaGameRecord._fileExtensionWithDot;
    }

    private string GetFullPathFromSaveName(string filePath)
    {
        return Path.Combine(MobaGameRecord.SaveLocationLocal, filePath);
    }

    private void SaveData(string fileName,string filePath)
    {
        try
        {
            MemoryStream memoryStreamGame = new MemoryStream();
            BinaryFormatter binFormatGame = new BinaryFormatter();
            binFormatGame.Serialize(memoryStreamGame, this);

            MobaGameRecordFileInfo saveInfo = new MobaGameRecordFileInfo(fileName,filePath, memoryStreamGame.Length, DateTime.Now);
            MemoryStream memoryStreamSaveInfo = new MemoryStream();
            BinaryFormatter binFormatSaveInfo = new BinaryFormatter();
            binFormatSaveInfo.Serialize(memoryStreamSaveInfo, saveInfo);

            FileInfo fileInfo = new FileInfo(filePath);
            using (FileStream fileStream = File.Create(fileInfo.FullName))
            {
                using (BinaryWriter binaryWriter = new BinaryWriter(fileStream))
                {
                    binaryWriter.Write(MobaGameRecord._saveFileSignature);
                    binaryWriter.Write(MobaGameRecord._saveFileVersion);
                    binaryWriter.Write((int)memoryStreamSaveInfo.Length);
                    binaryWriter.Write((int)memoryStreamGame.Length);

                    byte[] buff1 = memoryStreamSaveInfo.ToArray();
                    fileStream.Write(buff1, 0, buff1.Length);

                    byte[] buff2 = memoryStreamGame.ToArray();
                    fileStream.Write(buff2, 0, buff2.Length);
                }
            }
            memoryStreamGame.Close();

#if !UNITY_EDITOR
            string[] files = Directory.GetFiles(SaveLocationLocal);
            Array.Reverse(files);
            while(files.Length > _maxSaveCount)
            {
                File.Delete(files[files.Length - 1].Replace('/', Path.DirectorySeparatorChar));
                Array.Resize(ref files, files.Length - 1);
            }
#endif
        }
        catch (Exception ex)
        {

        }
    }

    public static void LoadData(MobaGameRecordFileInfo saveFile, ref MobaGameRecord targetRecord)
    {
        try
        {
            using (FileStream fileStream = File.Open(saveFile.fileInfo.FullName, FileMode.Open))
            {
                using (BinaryReader binaryReader = new BinaryReader(fileStream))
                {
                    int num = binaryReader.ReadInt32();
                    if (num != MobaGameRecord._saveFileSignature)
                    {
                        throw new SaveException("Save file is not a valid save file for this game");
                    }
                    int num2 = binaryReader.ReadInt32();
                    if (num2 < MobaGameRecord._saveFileVersion)
                    {
                        throw new SaveException("Save file is an old format, and no upgrade path exists - must be from an old unsupported development version");
                    }
                    if (num2 > MobaGameRecord._saveFileVersion)
                    {
                        throw new SaveException("Save file version is newer than the game version! It's either corrupt, or the game executable is out of date");
                    }
                    int num3 = binaryReader.ReadInt32();
                    int num4 = binaryReader.ReadInt32();
                    if (num4 > MobaGameRecord._saveSizeLimit)
                    {
                        throw new SaveException("Save file game data size is apparently way too big - file has either been tampered with or become corrupt");
                    }

                    byte[] inputGameInfo = binaryReader.ReadBytes(num3);
                    byte[] inputGame = binaryReader.ReadBytes(num4);

                    MemoryStream memoryStream = new MemoryStream();
                    memoryStream.Write(inputGameInfo, 0, inputGameInfo.Length);
                    memoryStream.Flush();
                    memoryStream.Position = 0;

                    BinaryFormatter binFormatSaveInfo = new BinaryFormatter();
                    MobaGameRecordFileInfo saveInfo = (MobaGameRecordFileInfo)binFormatSaveInfo.Deserialize(memoryStream);

                    memoryStream.Close();

                    /*if (!saveInfo.recordFileVersion.ToString().Equals(MobaGameRecord._version.ToString())) //版本不对 不再加载
                    {

                    }
                    else*/
                    {
                        MemoryStream memorySaveStream = new MemoryStream();
                        memorySaveStream.Write(inputGame, 0, inputGame.Length);
                        memorySaveStream.Flush();
                        memorySaveStream.Position = 0;

                        BinaryFormatter binFormatSaveGame = new BinaryFormatter();
                        targetRecord = (MobaGameRecord)binFormatSaveGame.Deserialize(memorySaveStream);

                        memorySaveStream.Close();
                    }
                }
            }
        }
        catch (Exception exception)
        {
        }
    }

    public string Save()
    {
        string fileName = SaveSystem.SanitiseFileNameCharacters(_saveName);
        string filePath = GetPathFromSaveName(fileName);
        string fullFilePath = GetFullPathFromSaveName(filePath);

        if (!Directory.Exists(SaveLocationLocal))
            Extension.RecursivelyCreateDirectory(SaveLocationLocal);

        //Thread thread = new Thread(delegate ()
        //{
            SaveData(filePath, fullFilePath);
        //});
        //thread.Start();

        return filePath;
    }

    public static MobaGameRecordFileInfo GetLocalRecordFileInfo(string file)
    {
        string filePath = Path.Combine(MobaGameRecord.SaveLocationLocal, file);
        MobaGameRecordFileInfo record = null;
        FileInfo fileInfo = new FileInfo(filePath);
        try
        {
            using (FileStream fileStream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                using (BinaryReader binaryReader = new BinaryReader(fileStream))
                {
                    int num = binaryReader.ReadInt32();
                    if (num != MobaGameRecord._saveFileSignature)
                    {
                        throw new SaveException("Save file is not a valid save file for this game");
                    }
                    int num2 = binaryReader.ReadInt32();
                    if (num2 < MobaGameRecord._saveFileVersion)
                    {
                        throw new SaveException("Save file is an old format, and no upgrade path exists - must be from an old unsupported development version");
                    }
                    if (num2 > MobaGameRecord._saveFileVersion)
                    {
                        throw new SaveException("Save file version is newer than the game version! It's either corrupt, or the game executable is out of date");
                    }
                    int num3 = binaryReader.ReadInt32();
                    int num4 = binaryReader.ReadInt32();

                    if (num3 > MobaGameRecord._saveSizeLimit)
                    {
                        throw new SaveException("Save file header size is apparently way too big - file has either been tampered with or become corrupt");
                    }

                    byte[] input = binaryReader.ReadBytes(num3);

                    MemoryStream memoryStream = new MemoryStream();
                    memoryStream.Write(input, 0, input.Length);
                    memoryStream.Flush();
                    memoryStream.Position = 0;

                    BinaryFormatter binFormatSaveInfo = new BinaryFormatter();
                    MobaGameRecordFileInfo saveFileInfo = (MobaGameRecordFileInfo)binFormatSaveInfo.Deserialize(memoryStream);
                    memoryStream.Close();

                    saveFileInfo.fileInfo = fileInfo;
                    record = saveFileInfo;
                }
            }
        }
        catch (Exception ex)
        {
            Utility.LogError(ex.Message);
        }

        return record;
    }

    public static List<MobaGameRecordFileInfo> GetLocalRecordFileInfos()
    {
        string path = MobaGameRecord.SaveLocationLocal;
        List<MobaGameRecordFileInfo> target = new List<MobaGameRecordFileInfo>();
        string[] files = Directory.GetFiles(path);
        for (int i = 0; i < files.Length; i++)
        {
            if (files[i].EndsWith(MobaGameRecord._fileExtensionWithDot))
            {
                FileInfo fileInfo = new FileInfo(files[i]);
                try
                {
                    using (FileStream fileStream = File.Open(files[i], FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        using (BinaryReader binaryReader = new BinaryReader(fileStream))
                        {
                            int num = binaryReader.ReadInt32();
                            if (num != MobaGameRecord._saveFileSignature)
                            {
                                throw new SaveException("Save file is not a valid save file for this game");
                            }
                            int num2 = binaryReader.ReadInt32();
                            if (num2 < MobaGameRecord._saveFileVersion)
                            {
                                throw new SaveException("Save file is an old format, and no upgrade path exists - must be from an old unsupported development version");
                            }
                            if (num2 > MobaGameRecord._saveFileVersion)
                            {
                                throw new SaveException("Save file version is newer than the game version! It's either corrupt, or the game executable is out of date");
                            }
                            int num3 = binaryReader.ReadInt32();
                            int num4 = binaryReader.ReadInt32();

                            if (num3 > MobaGameRecord._saveSizeLimit)
                            {
                                throw new SaveException("Save file header size is apparently way too big - file has either been tampered with or become corrupt");
                            }

                            byte[] input = binaryReader.ReadBytes(num3);

                            MemoryStream memoryStream = new MemoryStream();
                            memoryStream.Write(input, 0, input.Length);
                            memoryStream.Flush();
                            memoryStream.Position = 0;

                            BinaryFormatter binFormatSaveInfo = new BinaryFormatter();
                            MobaGameRecordFileInfo saveFileInfo = (MobaGameRecordFileInfo)binFormatSaveInfo.Deserialize(memoryStream);
                            memoryStream.Close();

                            saveFileInfo.fileInfo = fileInfo;
                            target.Add(saveFileInfo);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Utility.LogError(ex.Message);
                }
            }
        }
        return target;
    }

    //Only For Main Game (UI)
    private static void LoadRecord(string fileName, bool onlyStat)
    {
        MobaGameRecordFileInfo _recordFileInfo = GetLocalRecordFileInfo(fileName);

        if (null != _recordFileInfo)
        {
            MobaGameRecord mobaRecord = new MobaGameRecord();
            MobaGameRecord.LoadData(_recordFileInfo, ref mobaRecord);

            EMMatch match = new EMMatch();
            match._cupGameType = EMGameType.MOBA;
            GameManager.Instance._game.CurrentMatch = match;

            UIManager.Instance.Command(UIOperation.Show, UIModelName.LoadingMatch, UIManager.CanvasType.top, match, mobaRecord, onlyStat);
            UIManager.Instance._eventSystem.gameObject.SetActive(false);
            return;
        }

        UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"", "word.connotfindmatch", UIDialogBtnStat.ok, null);
    }

    //Only For Main Game (UI)
    public static void LoadRecordStat(string fileName)
    {
        LoadRecord(fileName, true);
    }

    //Only For Main Game (UI)
    public static void LoadRecordVideo(string fileName)
    {
        //fileName = "Moba_2018_08_01_14_16_19_1344260922_Mad Dog.record";
        LoadRecord(fileName, false);
    }
}
 