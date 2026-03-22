using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using LuaInterface;
using rail;

public class ModDataTeamMember : EMData
{
    public int id;
    public EMGameType game;
    public string firstName;
    public string lastName;
    public string nickName;
    public string customfigure;

    public EMNation nation;
    public string region;
    public string birth;
    public string position;
    public int potential;
    public float[] ability;
    public int skillLimit;
    public int[] heroID;
    public int[] heroLevel;
}


public class ModBase
{
    protected string _modFolder;
 
    public List<ModDataFileInfo> _modDataFiles = new List<ModDataFileInfo>();
    public List<ModImageFileInfo> _modImageFiles = new List<ModImageFileInfo>();
    public List<ModMapFileInfo> _modMapFiles = new List<ModMapFileInfo>();
    public List<ModLanguageFileInfo> _modLanguageFiles = new List<ModLanguageFileInfo>();
    public List<ModCareerFileInfo> _modCareerFiles = new List<ModCareerFileInfo>();

    protected List<ModFileInfo> _modFiles = new List<ModFileInfo>();
    public List<ModFileInfo> AllModFiles
    {
        get
        {
            return _modFiles;
        }
    }

    protected ulong _id;
    public ulong ID
    {
        set
        {
            _id = value;
        }

        get
        {
            return _id;
        }
    }

    protected string _name;
    public string Name
    {
        get
        {
            return _name;
        }
    }

    protected string _description;
    public string Description
    {
        get
        {
            return _description;
        }
    }
    

    protected bool _isActive;
    public bool IsActive
    {
        set
        {
            this._isActive = value;
            if(WeGameManager.Initialized)
                WeGameManager.Instance.ModManager.SetModActive(ID,value);
        }

        get
        {
            if (WeGameManager.Initialized)
               return WeGameManager.Instance.ModManager.IsModActive(ID);
            return this._isActive;
        }
    }

    protected List<string> _tags = new List<string>();
    public virtual List<string> Tags
    {
        get
        {
            return _tags;
        }
    }

    protected bool _isLoadAssets;
    public bool IsLoadAssets
    {
        get
        {
            return _isLoadAssets;
        }
    }

    ~ModBase()
    {
        Debug.Log(this.Name + "~ModBase");
        UnloadAssets();
    }

    /// <summary>
    /// 初始化MOD
    /// </summary>
    public virtual void Init()
    {
        //载入文件地址
        LoadModFolderInfo();
        _isLoadAssets = false;

    }

    public virtual void LoadAssets()
    {
        foreach(var file in _modFiles)
        {
            file.LoadAssets();
        }

        _isLoadAssets = true;
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    void UnloadAssets()
    {
        bool flag = false;
        for (int i = 0; i < this._modFiles.Count; i++)
        {
            if (this._modFiles[i].HasCachedAssets())
            {
                this._modFiles[i].UnloadAssets();
                flag = true;
            }
        }
        if (flag)
        {
            Resources.UnloadUnusedAssets();
        }
    }


    #region 载入文件
    protected virtual void LoadModFolderInfo()
    {
        _modDataFiles = new List<ModDataFileInfo>();
        _modImageFiles = new List<ModImageFileInfo>();
        _modMapFiles = new List<ModMapFileInfo>();
        _modLanguageFiles = new List<ModLanguageFileInfo>();
        _modCareerFiles = new List<ModCareerFileInfo>();
        _modFiles = new List<ModFileInfo>();
       

        DirectoryInfo directoryInfo = new DirectoryInfo(this._modFolder);
        try
        {
            DirectoryInfo[] directories = directoryInfo.GetDirectories();
            for (int i = 0; i < directories.Length;i++)
            {
                string name = directories[i].Name;
                switch(name)
                {
                    case "Data":
                        LoadDataFileInfo(directories[i]);
                        break;
                    case "Image":
                        LoadImageFileInfo(directories[i]);
                        break;
                    case "Map":
                        LoadMapFileInfo(directories[i]);
                        break;
                    case "Language":
                        LoadLanguageFileInfo(directories[i]);
                        break;
                    case "Career":
                        LoadCareerFileInfo(directories[i]);
                        break;

                    default:
                        Debug.Log("ModdingSystem::BasicMod - There is no support for folder \"" + directories[i].FullName + "\"", null);
                        break;
                }

            }
        }
        catch (DirectoryNotFoundException)
        {

        }
    }

    private void LoadDataFileInfo(DirectoryInfo inDirectory)
    {
        FileInfo[] files = inDirectory.GetFiles();
        for (int i = 0; i < files.Length; i++)
        {
            if (files[i].Extension == ".meta" || files[i].NameWithoutExtension().Contains("manifest") || !ModDataFileInfo.IsDataFile(files[i]))
                continue;

            ModDataFileInfo dataFile = new ModDataFileInfo();
            dataFile.FileInfo = files[i];
            this._modDataFiles.Add(dataFile);
            this._modFiles.Add(dataFile);
        }
    }

    private void LoadImageFileInfo(DirectoryInfo inDirectory)
    {
        FileInfo[] files = inDirectory.GetFiles();
        for (int i = 0; i < files.Length; i++)
        {
            if (files[i].Extension != ".meta" && !files[i].NameWithoutExtension().Contains("manifest") && ModImageFileInfo.IsDataFile(files[i]))
            {
                ModImageFileInfo modImageFileInfo = new ModImageFileInfo();
                modImageFileInfo.FileInfo = files[i];
                this._modImageFiles.Add(modImageFileInfo);
                this._modFiles.Add(modImageFileInfo);
            }
        }
    }

    private void LoadMapFileInfo(DirectoryInfo inDirectory)
    {
        FileInfo[] files = inDirectory.GetFiles();
        for (int i = 0; i < files.Length; i++)
        {
            if (files[i].Extension != ".meta" && !files[i].NameWithoutExtension().Contains("manifest") && ModMapFileInfo.IsDataFile(files[i]))
            {
                ModMapFileInfo modMapFileInfo = new ModMapFileInfo();
                modMapFileInfo.FileInfo = files[i];
                this._modMapFiles.Add(modMapFileInfo);
                this._modFiles.Add(modMapFileInfo);
            }
        }
    }

    private void LoadLanguageFileInfo(DirectoryInfo inDirectory)
    {
        FileInfo[] files = inDirectory.GetFiles();
        for (int i = 0; i < files.Length; i++)
        {
            if (files[i].Extension != ".meta" && !files[i].NameWithoutExtension().Contains("manifest") && ModLanguageFileInfo.IsDataFile(files[i]))
            {
                ModLanguageFileInfo modLanguageFileInfo = new ModLanguageFileInfo();
                modLanguageFileInfo.FileInfo = files[i];
                this._modLanguageFiles.Add(modLanguageFileInfo);
                this._modFiles.Add(modLanguageFileInfo);
            }
        }
    }

    private void LoadCareerFileInfo(DirectoryInfo inDirectory)
    {
        FileInfo[] files = inDirectory.GetFiles();
        for (int i = 0; i < files.Length; i++)
        {
            if (files[i].Extension != ".meta" && !files[i].NameWithoutExtension().Contains("manifest") && ModCareerFileInfo.IsDataFile(files[i]))
            {
                ModCareerFileInfo data = new ModCareerFileInfo();
                data.FileInfo = files[i];
                this._modCareerFiles.Add(data);
                this._modFiles.Add(data);
            }
        }
    }

    #endregion

    #region 解析数据
    public bool GetTeamAndMemberModData(NewGameData newGameData)
    {
        if (!IsLoadAssets)
            LoadAssets();

        for (int i = 0; i < this._modDataFiles.Count; i++)
        {
            if (_modDataFiles[i].FileInfo.Name == "leaguedata")
            {
                foreach (var data in _modDataFiles[i].cachedAssets)
                {
                    string baseName = data.Key.Substring(0, data.Key.LastIndexOf("."));

                    EMCompetition.SimpleCompetitionData simpleData = EMCompetition.GetCompetitionDataForMod(baseName);
                    if (null == newGameData || (newGameData.gameType == simpleData.game && newGameData.division == simpleData.division && newGameData.leagueLevel == simpleData.level))
                    {
                        EMCompetition competition = GameManager.Instance._game.GetCompetition(simpleData.level, simpleData.game, simpleData.division);
                        if (null != competition)
                        {
                            string inText = ((TextAsset)data.Value).text;
                            if (!string.IsNullOrEmpty(inText))
                            {
                                CfgCompetition cfgCompetition = competition.Const;
                                LuaManager.Instance.DoString(inText, data.Key);

                                string teamTableName = baseName + "_Team";
                                string memberTableName = baseName + "_TeamMember";

                                LuaTable teamTable = LuaManager.Instance.GetTable(teamTableName);
                                LuaTable memberTable = LuaManager.Instance.GetTable(memberTableName);

                                int index = 0;
                                for (int j = 0; j < cfgCompetition.fixedClubs.Length; j++)
                                {
                                    if (cfgCompetition.fixedClubs[i] != GameManager.Instance._game._playerClubId)
                                    {
                                        if (j < teamTable.Length)
                                        {
                                            EMClub club = GameManager.Instance._game.GetClub(cfgCompetition.fixedClubs[j]);
                                            EMTeam team = club.mainTeam;
                                            if (null != team)
                                            {
                                                index++;
                                                LuaTable teamDetialTable = teamTable[index] as LuaTable;
                                                club._data.name = teamDetialTable["name"].ToString();
                                                club._data.founded = teamDetialTable["founded"].ToString();
                                                club._data.nation = (EMNation)Enum.Parse(typeof(EMNation), teamDetialTable["nation"].ToString());
                                                club._data.region = teamDetialTable["region"].ToString();
                                                club._data.figure = teamDetialTable["figure"].ToString();
                                                double[] doubleArray = Array.ConvertAll<object, double>((teamDetialTable["playerids"] as LuaTable).ToArray(), s => Convert.ToDouble(s));
                                                int[] intArray = Array.ConvertAll<double, int>(doubleArray, s => Convert.ToInt32(s));
                                                for (int k = 0; k < intArray.Length; k++)
                                                {
                                                    if (k >= 10)
                                                        break;

                                                    LuaTable memberDetailTable = memberTable[intArray[k]] as LuaTable;
                                                    EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[k]);
                                                    member._data.SetName(memberDetailTable["firstName"].ToString(), memberDetailTable["lastName"].ToString(), memberDetailTable["nickName"].ToString());
                                                    member._data.birth = memberDetailTable["birth"].ToString();
                                                    member._data.nation = (EMNation)Enum.Parse(typeof(EMNation), memberDetailTable["nation"].ToString());
                                                    member._data.region = memberDetailTable["region"].ToString();
                                                    member._data.customfigure = memberDetailTable["customfigure"].ToString();

                                                  
                                                    if(memberDetailTable["ability"]!=null && memberDetailTable["ability"] is LuaTable)
                                                    {
                                                        double[] abilityArray = Array.ConvertAll<object, double>((memberDetailTable["ability"] as LuaTable).ToArray(), s => Convert.ToDouble(s));

                                                        for(int aindex=0; aindex < abilityArray.Length; aindex++)
                                                        {
                                                            if(aindex < member._data.abilityNew.Length)
                                                                member._data.abilityNew[aindex] = (float)abilityArray[aindex];
                                                        }
                                                    }
                                                    
                                                    if(memberDetailTable["potential"]!=null)
                                                    {
                                                        member._data.potential = (int)(double.Parse(memberDetailTable["potential"].ToString()) * member._data.abilityNew.Length);

                                                        EMRegenManager.PotentialClaimReset(GameManager.Instance._game. _regenManager._teamMemberTemplate[member._data.dataRandomId], ref member._data);
                                                    }
                                                    

                                                    if(memberDetailTable["skillLimit"]!=null)
                                                        member._data.skillLimit = (int)(double.Parse(memberDetailTable["skillLimit"].ToString()));


                                                    if(k>=5 && memberDetailTable["position"]!=null)
                                                    {
                                                        string position = memberDetailTable["position"].ToString();
                                                        member._data.position = new string[1] { position };
                                                    }
                             
                                                    if(simpleData.game== EMGameType.MOBA && memberDetailTable["heroID"]!=null && memberDetailTable["heroID"] is LuaTable)
                                                    {
                                                        double[] heroIDArray = Array.ConvertAll<object, double>((memberDetailTable["heroID"] as LuaTable).ToArray(), s => Convert.ToDouble(s));
                                                        double[] heroLevelArray = Array.ConvertAll<object, double>((memberDetailTable["heroLevel"] as LuaTable).ToArray(), s => Convert.ToDouble(s));

                                                        member.skills.Clear();

                                                        for (int heroIndex = 0;heroIndex < heroIDArray.Length; heroIndex++)
                                                        {
                                                            if (heroIndex >= heroLevelArray.Length)
                                                                break;

                                                            int skillLevel = (int)heroLevelArray[heroIndex];
                                                            int heroID = (int)heroIDArray[heroIndex];

                                                            LuaManager.CfgChampions champions = LuaManager.Instance._cfgGetHeroData(heroID);
                                                            if (champions == null)
                                                                continue;

                                                            EMCharacter character = (EMCharacter)Enum.Parse(typeof(EMCharacter), champions.role[0]);
                                                            System.Random random = new System.Random();
                                                            List<EMMobaSkillType> skillTypes = LuaManager.Instance.GetMobaMobaSkillTypeByHeroCharacter(character.ToString());
                                                            if (skillTypes.Count > 0)
                                                            {
                                                                EMMobaSkillType skillType = skillTypes[Utility.Random(random, 0, skillTypes.Count)];
                                                                List<int> skillEffects = LuaManager.Instance.GetAvaliableSkillEffectBySkillType(skillType);
                                                                member.AddSkill(skillType, skillLevel, skillEffects[Utility.Random(random, 0, skillEffects.Count)], heroID, character);
                                                            }
                                                        }
                                                    }

                                                }
                                                for(int k = intArray.Length; k < team._data.members.Count; k ++)
                                                {
                                                    EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[k]);
                                                    member._data.nation = club._data.nation;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        return false;
    }

    public bool GetCompetitionModData()
    {
        if (!IsLoadAssets)
            LoadAssets();

        for (int i = 0; i < this._modDataFiles.Count; i++)
        {
            if (_modDataFiles[i].FileInfo.Name == "leaguedata")
            {
                foreach (var data in _modDataFiles[i].cachedAssets)
                {
                    string inText = ((TextAsset)data.Value).text;
                    if (!string.IsNullOrEmpty(inText))
                    {
                        LuaManager.Instance.DoString(inText, data.Key);

                        string tableName = data.Key.Substring(0, data.Key.LastIndexOf("."));
                        LuaTable luaTable = LuaManager.Instance.GetTable(tableName);
                        EMCompetition.SimpleCompetitionData simpleData = EMCompetition.GetCompetitionDataForMod(tableName);
                        CfgCompetition cfg = LuaManager.Instance.GetCompetition(simpleData.level, simpleData.game, simpleData.division);
                        
                        if(null != cfg)
                        {
                            cfg.name = luaTable["name"].ToString();
                            cfg.icon = luaTable["icon"].ToString();
                            cfg.abbreviation = luaTable["abbreviation"].ToString();
                        }
                    }
                }
                break;
            }
        }
        return false;
    }

    public bool GetChampionModData()
    {
        if(!IsLoadAssets)
            LoadAssets();

        string inName = "CfgMobaChampions.lua";
        for (int i = 0; i < this._modDataFiles.Count; i++)
        {
            if (_modDataFiles[i].FileInfo.Name == "championdata")
            {
                string inText = "";
                TextAsset textAsset = _modDataFiles[i].GetAsset<TextAsset>(inName);
                if(textAsset!=null)
                    inText = textAsset.text;

                if (!string.IsNullOrEmpty(inText))
                {
                    LuaManager.Instance.DoString(inText, inName);

                    LuaTable luaTable = LuaManager.Instance.GetTable("CfgChampions");

                    LuaManager.Instance._champions = new Dictionary<int, LuaManager.CfgChampions>();
                    foreach (var v in luaTable.ToDictTable())
                    {
                        LuaTable valueTable = v.Value as LuaTable;

                        LuaManager.CfgChampions data = new LuaManager.CfgChampions();
                        data.LoadCfg(valueTable);

                        if(null != valueTable["positionLimit"])
                        {
                            LuaTable pos = valueTable["positionLimit"] as LuaTable;
                            data.positionLimit = new List<int>();
                            for (int j = 1; j <= pos.Length; j++)
                            {
                                data.positionLimit.Add((int)((EMGamePositionMoba)Enum.Parse(typeof(EMGamePositionMoba), pos[j].ToString())));
                            }
                        }

                        if (!LuaManager.Instance._champions.ContainsKey(data.id))
                            LuaManager.Instance._champions.Add(data.id, data);
                        else
                        {
                            GameManager.Instance.ShowModError("Champions", data.name + "-same ID");
                        }
                    }
                    luaTable.Dispose(true);

                    //BUFFER 的自定义
                    LuaTable CfgChampionBuffsLuaTable = LuaManager.Instance.GetTable("CfgChampionBuffs");
                    if (CfgChampionBuffsLuaTable != null)
                    {
                        LuaDictTable dic = CfgChampionBuffsLuaTable.ToDictTable();
                        foreach (var item in dic)
                        {
                            LuaManager.CfgChampionBuffs cfg = new LuaManager.CfgChampionBuffs();
                            cfg.LoadCfg(item.Value as LuaTable);

                            if (LuaManager.Instance._championBuffs.ContainsKey(cfg.id))
                                LuaManager.Instance._championBuffs[cfg.id] = cfg;
                            else LuaManager.Instance._championBuffs.Add(cfg.id, cfg);
                        }
                    }
                    CfgChampionBuffsLuaTable.Dispose(true);

                    foreach (var item in LuaManager.Instance._champions)
                    {
                        item.Value.DataCheck();
                    }

                    //英雄池占用 的自定义
                    LuaTable CfgMobaSkillCostLuaTable = LuaManager.Instance.GetTable("CfgMobaSkillCost");
                    if(CfgMobaSkillCostLuaTable!=null)
                    {
                        LuaManager.Instance._cfgMobaSkillCost = new Dictionary<int, LuaManager.CfgMobaSkillCost>();
                        LuaDictTable dic = CfgMobaSkillCostLuaTable.ToDictTable();
                        foreach (var item in dic)
                        {
                            LuaManager.CfgMobaSkillCost cfg = new LuaManager.CfgMobaSkillCost();
                            cfg.LoadCfg(item.Value as LuaTable);
                            LuaManager.Instance._cfgMobaSkillCost.Add(cfg.level, cfg);
                        }
                    }
                    CfgMobaSkillCostLuaTable.Dispose(true);

                    return true;
                }
                break;
            }
        }
        return false;
    }

    public bool GetCreateTeamModData(ref List<ClubData> clubData, ref List<List<ModDataTeamMember>> members, ref List<StaffData> modCoach, ref List<StaffData> modObserver, ref List<StaffData> modSecretary)
    {
        if (!IsLoadAssets)
            LoadAssets();

        string inName = "ManagerMode_CreateTeam.lua";
        for(int i=0;i< this._modDataFiles.Count;i++)
        {
            if (_modDataFiles[i].FileInfo.Name == "createteamdata")
            {
                string inText = "";
                TextAsset textAsset = _modDataFiles[i].GetAsset<TextAsset>(inName);
                if (textAsset != null)
                    inText = textAsset.text;

                if (!string.IsNullOrEmpty(inText))
                {
                    LuaManager.Instance.DoString(inText, inName);

                    clubData = new List<ClubData>();
                    members = new List<List<ModDataTeamMember>>();
                    modCoach = new List<StaffData>();
                    modObserver = new List<StaffData>();
                    modSecretary = new List<StaffData>();

                    Dictionary<int, ModDataTeamMember> memberData = new Dictionary<int, ModDataTeamMember>();
                    LuaDictTable dic = LuaManager.Instance.GetTable("ManagerMode_CreateTeam_TeamMemberInfo").ToDictTable();
                    foreach (var m in dic)
                    {
                        ModDataTeamMember data = new ModDataTeamMember();
                        data.LoadCfg(m.Value as LuaTable);
                        memberData.Add(data.id, data);
                    }

                    Dictionary<int, StaffData> coachData = new Dictionary<int, StaffData>();
                    dic = LuaManager.Instance.GetTable("ManagerMode_CreateTeam_CoachInfo").ToDictTable();
                    foreach (var c in dic)
                    {
                        StaffData data = new StaffData();
                        data.LoadCfg(c.Value as LuaTable);
                        coachData.Add(data.id, data);
                    }

                    Dictionary<int, StaffData> observerData = new Dictionary<int, StaffData>();
                    dic = LuaManager.Instance.GetTable("ManagerMode_CreateTeam_ObserverInfo").ToDictTable();
                    foreach (var c in dic)
                    {
                        StaffData data = new StaffData();
                        data.LoadCfg(c.Value as LuaTable);
                        observerData.Add(data.id, data);
                    }

                    Dictionary<int, StaffData> secretaryData = new Dictionary<int, StaffData>();
                    dic = LuaManager.Instance.GetTable("ManagerMode_CreateTeam_SecretaryInfo").ToDictTable();
                    foreach (var c in dic)
                    {
                        StaffData data = new StaffData();
                        data.LoadCfg(c.Value as LuaTable);
                        secretaryData.Add(data.id, data);
                    }

                    dic = LuaManager.Instance.GetTable("ManagerMode_CreateTeam_ClubInfo").ToDictTable();
                    foreach (var c in dic)
                    {
                        ClubData data = new ClubData();
                        data.LoadCfg(c.Value as LuaTable);
                        clubData.Add(data);

                        List<ModDataTeamMember> mem = new List<ModDataTeamMember>();
                        double[] doubleArray = Array.ConvertAll<object, double>(((c.Value as LuaTable)["players"] as LuaTable).ToArray(), s => Convert.ToDouble(s));
                        int[] players = Array.ConvertAll<double, int>(doubleArray, s => Convert.ToInt32(s));
                        for (int j = 0; j < players.Length; j++)
                        {
                            if (j >= 10)
                                break;
                            mem.Add(memberData[players[j]]);
                        }
                        members.Add(mem);

                        modCoach.Add(coachData[int.Parse((c.Value as LuaTable)["coach"].ToString())]);
                        modObserver.Add(observerData[int.Parse((c.Value as LuaTable)["observer"].ToString())]);
                        modSecretary.Add(secretaryData[int.Parse((c.Value as LuaTable)["secretary"].ToString())]);
                    }
                    return true;
                }
                break;
            }
        }

        return false;
    }

    public Texture GetTextureImage(ModImageFileInfo.ImageType inImageType, string inImageName, string inAssetBundleName)
    {
        if (!IsLoadAssets)
            LoadAssets();

        Texture result = null;
        for (int i = 0; i < this._modImageFiles.Count; i++)
        {
            if (this._modImageFiles[i].mImageType == inImageType)
            {
                //switch (inImageType)
                //{
                //    case ModImageFileInfo.ImageType.MemberLogos:
                //    case ModImageFileInfo.ImageType.TeamLogos:
                //    case ModImageFileInfo.ImageType.SponsorLogos:
                //        {
                            string inTextureName3 = inImageName;
                            Texture texture6 = this._modImageFiles[i].GetAsset<Texture>(inTextureName3);
                            if (texture6 != null)
                            {
                                result = texture6;
                                break;
                            }
               //             break;
               //         }
               // }
            }
        }
        return result;
    }

    public FileInfo GetMapLuaFile(ModMapFileInfo.MapType mapType)
    {
        if (!IsLoadAssets)
            LoadAssets();

        FileInfo result = null;
        for (int i = 0; i < this._modMapFiles.Count; i++)
        {
            if (this._modMapFiles[i].mMapType == mapType)
            {
                result = this._modMapFiles[i].FileInfo;
                break;
            }
        }
        return result;
    }

 
    public FileInfo GetLanguageFile(string name)
    {
        if (!IsLoadAssets)
            LoadAssets();

        FileInfo result = null;
        for (int i = 0; i < this._modLanguageFiles.Count; i++)
        {
            if (this._modLanguageFiles[i].FileInfo.Name == name)
            {
                result = this._modLanguageFiles[i].FileInfo;
                break;
            }
        }
        return result;
    }

    public List<FileInfo> GetAllLanguageFile()
    {
        if (!IsLoadAssets)
            LoadAssets();

        List<FileInfo> result = new List<FileInfo>();
        for (int i = 0; i < this._modLanguageFiles.Count; i++)
        {
            result.Add(this._modLanguageFiles[i].FileInfo);
        }
        return result;
    }

    public List<ModFileInfo> GetCarrerFiles()
    {
        if (!IsLoadAssets)
            LoadAssets();

        List<ModFileInfo> result = new List<ModFileInfo>();
        for (int i = 0; i < this._modCareerFiles.Count; i++)
        {
            result.Add(this._modCareerFiles[i]);
        }
        return result;
    }

    #endregion
}

