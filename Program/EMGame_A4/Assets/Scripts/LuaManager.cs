using System;
using System.IO;
using UnityEngine;
using System.Collections.Generic;
using LuaInterface;
using XL.Game.Language;
using System.Linq;

public class LuaManager : SingletonSpawningMonoBehaviour<LuaManager>
{
    LuaState _luaState;

    protected override void Awake()
    {
        base.Awake();

        _luaState = new LuaState();
        _luaState.Start();

        LoadGlobalParamCfg();
        LoadClubCfg();
        LoadNationCfg();
        LoadKeyPlayerCfg();
        LoadMediaCfg();
        LoadFPSTacticCfg();
        LoadFacilityCfg();
        LoadTrainingCfg();
        LoadPeripheralProductCfg();
        LoadSponsorCfg();
        LoadMediaPublicityCfg();
        LoadTransferSettingCfg();
        LoadMentalPhysicalCfg();
        LoadStyleCfg();
        LoadCompetitionCfg();
        LoadClubIconCfg();
        LoadFansAddCfg();
        LoadTeamMemberAbilityAgingCfg();
        LoadTeamMemberClaim();
        LoadTipCfg();
        LoadTutorialCfg();
        LoadHeroCfg();
        LoadWeaponCfg();
        LoadEventCfg();
        LoadStaffCfg();
        LoadFPSKnowledgesAndSkills();
        LoadCustomPlayerCfg();

        //ModChampionDistributionManager.LoadAssetBundle(Resources.Load<ModChampionDistributionManager>("Config/ModChampionDistributionManager"));
        //ModChampionObstacleManager.LoadAssetBundle(Resources.Load<ModChampionObstacleManager>("Config/ModChampionObstacleManager"));
        //ModTalentManager.LoadAssetBundle(Resources.Load<ModTalentManager>("Config/ModTalentManager"));
        //ModTalentSkillManager.LoadAssetBundle(Resources.Load<ModTalentSkillManager>("Config/ModTalentSkillManager"));
        //ModChampionBuffManager.LoadAssetBundle(Resources.Load<ModChampionBuffManager>("Config/ModChampionBuffManager"));
    }

    #region Test
    public void TestTeammemberClaim()
    {
        foreach(var c in _cfgTeamMemberClaim)
        {
            c.Value.GetDesc();
        }
    }

    public void TestTeammemberTample()
    {
        LuaDictTable table = GetTable("CfgTeamMemberRandom").ToDictTable();
        Dictionary<int, TeamMemberRandomTemplate> memberTamples = new Dictionary<int, TeamMemberRandomTemplate>();
        foreach (var item in table)
        {
            TeamMemberRandomTemplate member = new TeamMemberRandomTemplate();
            member.LoadCfg(item.Value as LuaTable);
            memberTamples.Add(member.id, member);

            //模板的战队要求数据验证
            foreach (var teamClaim in member.teamClaim)
            {
                int[] teamClaims = GetTeamMemberTeamClaim(teamClaim);
                if(null == teamClaims)
                {
                    Debug.LogError("模板的战队要求数据验证 Cann't find team claim! Member Tample ID : " + member.id + " Team Claim ID : " + teamClaim);
                }
                else
                {
                    foreach (var claim in teamClaims)
                    {
                        if(null == GetTeamMemberClaim(claim))
                        {
                            Debug.LogError("模板的战队要求数据验证 Cann't find claim! Member Tample ID : " + member.id + " Claim ID : " + claim);
                        }
                    }
                }
            }

            //位置对应技巧验证(MOBA)
            if(member.id > 2000000 && member.id < 2999999)
            {
                if (member.position.Length != member.initialSkillPool.Length)
                    Debug.LogError("位置对应技巧验证 Doesn't match! Member Tample ID : " + member.id);
                else
                {
                    for (int j = 0; j < member.position.Length; j++)
                    {
                        LuaManager.CfgMobaInitialHeroPool heroPool = LuaManager.Instance.GetCfgMobaInitialHeroPool(member.initialSkillPool[j]);
                        if (null == heroPool)
                            Debug.LogError("位置对应技巧验证 找不到对应英雄池! Member Tample ID : " + member.id + " index : " + j);
                        else
                        {
                            foreach (var c in heroPool.skillPool)
                            {
                                LuaManager.CfgMobaInitialHeroSkillPool cfg = LuaManager.Instance.GetCfgMobaInitialHeroSkillPool(c);
                                if (null == cfg)
                                    Debug.LogError("位置对应技巧验证 找不到技巧池! Member Tample ID : " + member.id + " pool : " + c);
                                else
                                {
                                    foreach (var skill in cfg.skill)
                                    {
                                        string[] param = skill.Split('_');
                                        EMMobaUnderstandType type = (EMMobaUnderstandType)Enum.Parse(typeof(EMMobaUnderstandType), param[0]);
                                        EMCharacter character = (EMCharacter)Enum.Parse(typeof(EMCharacter), param[1]);
                                        List<EMMobaSkillType> skillTypes = LuaManager.Instance.GetMobaMobaSkillTypeByHeroCharacter(param[1]);
                                        if (skillTypes.Count <= 0)
                                        {
                                            Debug.LogError("位置对应技巧验证 技巧异常! Member Tample ID : " + member.id + " skill : " + skill);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        //分析师搜寻选手池验证
        foreach (var item in _cfgFreeMemberSeekPool)
        {
            foreach(var member in item.memberPool)
            {
                if(!memberTamples.ContainsKey(member))
                {
                    Debug.LogError("分析师搜寻选手池验证 Cann't find seeked member! Member Tample ID : " + member + " Free Seek Pool ID : " + item.id);
                }
            }
        }

        //随机选手模板验证
        int i = 0;
        foreach (var item in _cfgPlayerMemberRandom)
        {
            foreach (var mem in item.Value.members)
            {
                foreach (var m in mem)
                {
                    i++;
                    if (!memberTamples.ContainsKey(m))
                    {
                        Debug.LogError("随机选手模板验证 Cann't find seeked member! Member Tample ID : " + m + " Pool ID : " + item.Value.id);
                    }
                }
            }

            foreach (var m in item.Value.bench)
            {
                i++;
                if (!memberTamples.ContainsKey(m))
                {
                    Debug.LogError("随机选手模板验证 Cann't find random member! Bench Member Tample ID : " + m + " Pool ID : " + item.Value.id);
                }
            }
        }
        Debug.Log("Rendom Member " + i);
    }

    //随机职员模板验证
    public void TestPlayerRandom()
    {
        LuaDictTable staff = GetTable("CfgStaffRandom").ToDictTable();

        Dictionary<int, EMRegenManager.StaffRandomTemplate> st = new Dictionary<int, EMRegenManager.StaffRandomTemplate>();
        foreach (var s in staff)
        {
            LuaTable table = (LuaTable)s.Value;
            int id = Convert.ToInt32(table["id"]);

            EMRegenManager.StaffRandomTemplate tm = new EMRegenManager.StaffRandomTemplate();
            tm.LoadCfg(table);
            st.Add(id, tm);
        }

        int i = 0;
        foreach (var item in _cfgPlayerStaffRandom)
        {
            foreach (var coach in item.Value.coach)
            {
                i++;
                if(!st.ContainsKey(coach))
                    Debug.LogError("随机选手模板验证 Cann't find random coach! Coach Tample ID : " + coach + " Pool ID : " + item.Value.id);
            }

            foreach (var observer in item.Value.coach)
            {
                i++;
                if (!st.ContainsKey(observer))
                    Debug.LogError("随机选手模板验证 Cann't find random observer! Observer Tample ID : " + observer + " Pool ID : " + item.Value.id);
            }
        }
        Debug.Log("Rendom Staff " + i);
    }

    public void TestTrainingData()
    {
        foreach (var item in _trainingData)
        {
            if(item.Value.mainFocus.Length > item.Value.effects.Length)
            {
                Debug.LogError("错误的训练数据，项目与效果数量不匹配 id：" + item.Key);
            }
        }
    }

    #endregion

    public void DoFile(string filelua)
    {
        _luaState.DoFile(filelua);
    }

    public void DoString(string chunk,string chunkName = "LuaState.DoString")
    {
        _luaState.DoString(chunk,chunkName);
    }

    public LuaTable GetTable(string table)
    {
        return _luaState.GetTable(table);
    }

    protected override void OnApplicationQuit()
    {
        base.OnApplicationQuit();

        _luaState.Dispose();
        _luaState = null;
    }

    #region Localization
    public LuaTable _localization;
    public List<CfgLanguage> _languages;
    public class CfgLanguage : EMData
    {
        public string id;
        public string name;
        public int enable;
        public bool isMod;
    }

    public void InitLocalization()
    {
        LuaTable table = LuaManager.Instance.GetTable("CfgLocalization_ExportDefine");
        if (table == null)
        {
            LuaManager.Instance.DoFile("CfgLocalization_ExportDefine.lua");
            table = LuaManager.Instance.GetTable("CfgLocalization_ExportDefine");
        }

        _languages = new List<CfgLanguage>();
        for (int i=1;i<= table.Length;i++)
        {
            LuaTable valueTable = table[i] as LuaTable;
            CfgLanguage data = new CfgLanguage();
            data.LoadCfg(valueTable);
            if(data.enable == 1)
                _languages.Add(data);
        }

        if(SteamManager.Initialized)
        {
            List<FileInfo> allLanguageFile  = SteamManager.Instance.ModManager.ModLoader.GetAllLanguageFile();
            foreach(var item in allLanguageFile)
            {
                if(item.Name.Contains(".po"))
                {
                    string name = item.Name.Substring(0, item.Name.LastIndexOf(".po"));
                    CfgLanguage cfg = new CfgLanguage();
                    cfg.id = name;
                    cfg.name = "MOD_" + name;
                    cfg.enable = 1;
                    cfg.isMod = true;
                    _languages.Add(cfg);
                }
            }
        }
        else if (WeGameManager.Initialized)
        {
            List<FileInfo> allLanguageFile = WeGameManager.Instance.ModManager.ModLoader.GetAllLanguageFile();
            foreach (var item in allLanguageFile)
            {
                if (item.Name.Contains(".po"))
                {
                    string name = item.Name.Substring(0, item.Name.LastIndexOf(".po"));
                    CfgLanguage cfg = new CfgLanguage();
                    cfg.id = name;
                    cfg.name = "MOD_" + name;
                    cfg.enable = 1;
                    cfg.isMod = true;
                    _languages.Add(cfg);
                }
            }
        }

        table.Dispose(true);
    }

    public void LoadLanguage(int languageIndex)
    {
        if (languageIndex < _languages.Count)
        {
            CfgLanguage cfg = _languages[languageIndex];

            LanguageManager.Instance.LoadLanuage(cfg.id);

            if(!cfg.isMod)
            {
                _localization = LuaManager.Instance.GetTable("CfgLocalization_" + cfg.id);
                if (_localization == null)
                {
                    LuaManager.Instance.DoFile("CfgLocalization_" + cfg.id + ".lua");
                    _localization = LuaManager.Instance.GetTable("CfgLocalization_" + cfg.id);
                }
            }
        }
    }
 
    public string GetLocalizaitonStr(string keyStr,int languageIndex)
    {
        string text = "";
        if (_localization != null && languageIndex< _languages.Count)
        {
            LuaTable word = _localization[keyStr] as LuaTable;
            CfgLanguage cfg = _languages[languageIndex];
            string key = cfg.id;
            if (word != null && word[key] != null)
                text = word[key].ToString();

            if (text == "")
            {
                string defaultkey = "default";
                if (word != null && word[defaultkey] != null)
                    text = word[defaultkey].ToString();
            }
        }

        if (string.IsNullOrEmpty(text))
            text = keyStr;
#if UNITY_EDITOR
        else Utility.LogError("GetLocalizaitonStr Error: " + keyStr);
#endif

        return text;
    }

    #endregion

    #region GlobalParam
    protected List<long> _initialFinance;
    protected List<int> _initialCredit;
    protected List<int> _initImpression;
    protected List<long> _initbreakup;
    private List<int> _initClubPool;
    private List<int> _friendlyMatchOpponentClubPool;
    protected List<float> _trainingRecoveLevel;
    protected List<float> _endorsementLevel;
    protected float _positionDebuffer;
    private int _seekCostTime, _investigateCostTime;
    private List<int> _initialObserverPoolFPS, _initialObserverPoolMOBA;
    private List<int> _initialCoachPoolFPS, _initialCoachPoolMOBA;
    private List<int> _initialTrainingPlanFPS, _initialTrainingPlanMOBA;
    private List<int> _initialTeamBuilding;
    private List<int> _heroUnderstandingResearchTime;
    private List<int> _heroUnderstandingResearchConsume;

    private float _AIPlayerCurrentUnderstandingMin, _AIPlayerCurrentUnderstandingMax, _AIPlayerPotentialUnderstandingMin, _AIPlayerPotentialUnderstandingMax;
    private float _currentUnderstandPlayerByMatchMin, _currentUnderstandPlayerByMatchMax, _potentialUnderstandPlayerByMatchMin, _potentialUnderstandPlayerByMatchMax;

    private int _baseEnduranceRecover;

    private float _memberFixedPotentialAdd;
    private float _ratingMagnificationMOBA, _ratingMagnificationFPS;

    private float _memberStartAppearRate, _memberBenchAppearRate;
    public float memberStartApearRate { get { return _memberStartAppearRate; } }
    public float memberBenchAppearRate { get { return _memberBenchAppearRate; } }

    private List<float> _mobaBackBaseHpPercentByAttitude;

    void LoadGlobalParamCfg()
    {
        DoFile("CfgGlobalParam.lua");
        LuaTable table = GetTable("CfgCommon");

        _initClubPool = new List<int>();
        LuaTable clubPool = (table["playerInitClubPool"] as LuaTable)["value"] as LuaTable;
        for (int i = 0; i < clubPool.Length; i++)
        {
            _initClubPool.Add(Convert.ToInt32(clubPool[i + 1].ToString()));
        }

        _friendlyMatchOpponentClubPool = new List<int>();
        clubPool = (table["friendlyMatchOpponentClubPool"] as LuaTable)["value"] as LuaTable;
        for (int i = 0; i < clubPool.Length; i++)
        {
            _friendlyMatchOpponentClubPool.Add(Convert.ToInt32(clubPool[i + 1].ToString()));
        }

        _initialFinance = new List<long>();
        _initialFinance.Add(Convert.ToInt64(((LuaTable)table["playerInitFinancePoor"])["value"]));
        _initialFinance.Add(Convert.ToInt64(((LuaTable)table["playerInitFinanceNormal"])["value"]));
        _initialFinance.Add(Convert.ToInt64(((LuaTable)table["playerInitFinanceRich"])["value"]));

        _initialCredit = new List<int>();
        _initialCredit.Add(Convert.ToInt32(((LuaTable)table["playerInitFinanceCreditPoor"])["value"]));
        _initialCredit.Add(Convert.ToInt32(((LuaTable)table["playerInitFinanceCreditNormal"])["value"]));
        _initialCredit.Add(Convert.ToInt32(((LuaTable)table["playerInitFinanceCreditRich"])["value"]));

        _initImpression = new List<int>();
        LuaTable impressionTable = (table["initImpression"] as LuaTable)["value"] as LuaTable;
        for (int i = 0; i < impressionTable.Length; i++)
        {
            _initImpression.Add(Convert.ToInt32(impressionTable[i + 1].ToString()));
        }

        _initbreakup = new List<long>();
        LuaTable breakUpTable = (table["breakup"] as LuaTable)["value"] as LuaTable;
        for (int i = 0; i < breakUpTable.Length; i++)
        {
            _initbreakup.Add(Convert.ToInt32(breakUpTable[i + 1].ToString()));
        }

        _trainingRecoveLevel = new List<float>();
        LuaTable trainingRecoveLevelTable = (table["trainingRecoveLevel"] as LuaTable)["value"] as LuaTable;
        for (int i = 0; i < trainingRecoveLevelTable.Length; i++)
        {
            _trainingRecoveLevel.Add((float)Convert.ToDouble(trainingRecoveLevelTable[i + 1].ToString()));
        }

        _endorsementLevel = new List<float>();
        LuaTable endorsementLevelTable = (table["endorsementLevel"] as LuaTable)["value"] as LuaTable;
        for (int i = 0; i < endorsementLevelTable.Length; i++)
        {
            _endorsementLevel.Add((float)Convert.ToDouble(endorsementLevelTable[i + 1].ToString()));
        }

        _positionDebuffer = (float)Convert.ToDouble(((LuaTable)table["positionDebuffer"])["value"]);
        _seekCostTime = Convert.ToInt32(((LuaTable)table["seekCostTime"])["value"].ToString());
        _investigateCostTime = Convert.ToInt32(((LuaTable)table["investigateCostTime"])["value"].ToString());

        _initialCoachPoolFPS = new List<int>();
        _initialCoachPoolMOBA = new List<int>();
        LuaTable coachPool = (table["initialCoachPoolFPS"] as LuaTable)["value"] as LuaTable;
        for (int i = 0; i < coachPool.Length; i++)
        {
            _initialCoachPoolFPS.Add(Convert.ToInt32(coachPool[i + 1].ToString()));
        }
        coachPool = (table["initialCoachPoolMOBA"] as LuaTable)["value"] as LuaTable;
        for (int i = 0; i < coachPool.Length; i++)
        {
            _initialCoachPoolMOBA.Add(Convert.ToInt32(coachPool[i + 1].ToString()));
        }

        _initialObserverPoolFPS = new List<int>();
        _initialObserverPoolMOBA = new List<int>();
        LuaTable observerPool = (table["initialObserverPoolFPS"] as LuaTable)["value"] as LuaTable;
        for (int i = 0; i < observerPool.Length; i++)
        {
            _initialObserverPoolFPS.Add(Convert.ToInt32(observerPool[i + 1].ToString()));
        }
        observerPool = (table["initialObserverPoolMOBA"] as LuaTable)["value"] as LuaTable;
        for (int i = 0; i < observerPool.Length; i++)
        {
            _initialObserverPoolMOBA.Add(Convert.ToInt32(observerPool[i + 1].ToString()));
        }

        _initialTrainingPlanFPS = new List<int>();
        _initialTrainingPlanMOBA = new List<int>();
        LuaTable training = (table["initialTrainingPlanFPS"] as LuaTable)["value"] as LuaTable;
        for (int i = 0; i < training.Length; i++)
        {
            _initialTrainingPlanFPS.Add(Convert.ToInt32(training[i + 1].ToString()));
        }
        training = (table["initialTrainingPlanMOBA"] as LuaTable)["value"] as LuaTable;
        for (int i = 0; i < training.Length; i++)
        {
            _initialTrainingPlanMOBA.Add(Convert.ToInt32(training[i + 1].ToString()));
        }

        _initialTeamBuilding = new List<int>();
        LuaTable teamBuilding = (table["initialTeamBuilding"] as LuaTable)["value"] as LuaTable;
        for (int i = 0; i < teamBuilding.Length; i++)
        {
            _initialTeamBuilding.Add(Convert.ToInt32(teamBuilding[i + 1].ToString()));
        }

        LuaTable understanting = (table["AIPlayerCurrentUnderstanting"] as LuaTable)["value"] as LuaTable;
        _AIPlayerCurrentUnderstandingMin = float.Parse(understanting[1].ToString());
        _AIPlayerCurrentUnderstandingMax = float.Parse(understanting[2].ToString());
        understanting = (table["currentUnderstandPlayerByMatch"] as LuaTable)["value"] as LuaTable;
        _currentUnderstandPlayerByMatchMin = float.Parse(understanting[1].ToString());
        _currentUnderstandPlayerByMatchMax = float.Parse(understanting[2].ToString());
        understanting = (table["AIPlayerPotentialUnderstanting"] as LuaTable)["value"] as LuaTable;
        _AIPlayerPotentialUnderstandingMin = float.Parse(understanting[1].ToString());
        _AIPlayerPotentialUnderstandingMax = float.Parse(understanting[2].ToString());
        understanting = (table["potentialUnderstandPlayerByMatch"] as LuaTable)["value"] as LuaTable;
        _potentialUnderstandPlayerByMatchMin = float.Parse(understanting[1].ToString());
        _potentialUnderstandPlayerByMatchMax = float.Parse(understanting[2].ToString());

        _baseEnduranceRecover = int.Parse((table["baseEnduranceRecover"] as LuaTable)["value"].ToString());

        _memberFixedPotentialAdd = float.Parse((table["memberFixedPotentialAdd"] as LuaTable)["value"].ToString());
        _ratingMagnificationMOBA = float.Parse((table["ratingMagnificationMOBA"] as LuaTable)["value"].ToString());
        _ratingMagnificationFPS = float.Parse((table["ratingMagnificationFPS"] as LuaTable)["value"].ToString());

        _memberStartAppearRate = float.Parse((table["memberStartAppearRate"] as LuaTable)["value"].ToString());
        _memberBenchAppearRate = float.Parse((table["memberBenchAppearRate"] as LuaTable)["value"].ToString());

        _heroUnderstandingResearchConsume = new List<int>();
        LuaTable heroUnderstandResearch = (table["heroUnderstandingResearchConsume"] as LuaTable)["value"] as LuaTable;
        for (int i = 0; i < heroUnderstandResearch.Length; i++)
        {
            _heroUnderstandingResearchConsume.Add(Convert.ToInt32(heroUnderstandResearch[i + 1].ToString()));
        }

        _heroUnderstandingResearchTime = new List<int>();
        heroUnderstandResearch = (table["heroUnderstandingResearchTime"] as LuaTable)["value"] as LuaTable;
        for (int i = 0; i < heroUnderstandResearch.Length; i++)
        {
            _heroUnderstandingResearchTime.Add(Convert.ToInt32(heroUnderstandResearch[i + 1].ToString()));
        }

        _mobaBackBaseHpPercentByAttitude = new List<float>();
        heroUnderstandResearch = (table["mobaBackBaseHpPercentByAttitude"] as LuaTable)["value"] as LuaTable;
        for (int i = 0; i < heroUnderstandResearch.Length; i++)
        {
            _mobaBackBaseHpPercentByAttitude.Add(float.Parse(heroUnderstandResearch[i + 1].ToString()));
        }
    }

    public List<int> GetInitialClubPool()
    {
        return _initClubPool;
    }

    public List<int> GetFriendlyMatchOpponentClubPool()
    {
        return _friendlyMatchOpponentClubPool;
    }

    public float GetPositionDebuffer()
    {
        return _positionDebuffer;
    }

    public long GetInitialFinance(int financeLevel)
    {
        return _initialFinance[financeLevel];
    }

    public int GetInitialFinanceCredit(int financeLevel)
    {
        return _initialCredit[financeLevel];
    }

    public List<int> GetInitImpression()
    {
        return _initImpression;
    }

    public List<long> GetBreakUpNum()
    {
        return _initbreakup;
    }

    public float GetTrainingRecoveLevel(int financeLevel)
    {
        return _trainingRecoveLevel[financeLevel];
    }

    public float GetEndorsementLevel(int financeLevel)
    {
        return _endorsementLevel[financeLevel];
    }

    public int GetSeekCostTime()
    {
        return _seekCostTime;
    }

    public int GetInvestigateCostTime()
    {
        return _investigateCostTime;
    }

    public int GetInitialObserver(EMGameType game)
    {  
        if (game == EMGameType.FPS)
        {
            if (_initialObserverPoolFPS.Count > 0)
                return _initialObserverPoolFPS[Utility.Random(GameManager.Instance._random, 0, _initialObserverPoolFPS.Count)];
            else
                return -1;
        }
        else //MOBA
        {
            if (_initialObserverPoolMOBA.Count > 0)
                return _initialObserverPoolMOBA[Utility.Random(GameManager.Instance._random, 0, _initialObserverPoolMOBA.Count)];
            else
                return -1;
        }  
    }

    public int GetInitialCoach(EMGameType game)
    {
        if (game == EMGameType.FPS)
        {
            if (_initialCoachPoolFPS.Count > 0)
                return _initialCoachPoolFPS[Utility.Random(GameManager.Instance._random, 0, _initialCoachPoolFPS.Count)];
            else
                return -1;
        }
        else //MOBA
        {
            if (_initialCoachPoolMOBA.Count > 0)
                return _initialCoachPoolMOBA[Utility.Random(GameManager.Instance._random, 0, _initialCoachPoolMOBA.Count)];
            else
                return -1;
        }
    }

    public List<int> GetInitialTrainingPlan(EMGameType game)
    {
        if (game == EMGameType.FPS)
            return _initialTrainingPlanFPS;
        else
            return _initialTrainingPlanMOBA;
    }

    public List<int> GetInitialTeamBuilding()
    {
        return _initialTeamBuilding;
    }

    //AI选手默认当前了解程度
    public float GetAIPlayerCurrentUnderstanting()
    {
        return Utility.Random(GameManager.Instance._random, _AIPlayerCurrentUnderstandingMin, _AIPlayerCurrentUnderstandingMax);
    }

    //通过比赛对AI选手的增加当前了解程度
    public float GetCurrentUnderstandPlayerByMatch()
    {
        return Utility.Random(GameManager.Instance._random, _currentUnderstandPlayerByMatchMin, _currentUnderstandPlayerByMatchMax);
    }

    //AI选手默认潜力了解程度
    public float GetAIPlayerPotentialUnderstanting()
    {
        return Utility.Random(GameManager.Instance._random, _AIPlayerPotentialUnderstandingMin, _AIPlayerPotentialUnderstandingMax);
    }

    //通过比赛对AI选手的增加潜力了解程度
    public float GetPotentialUnderstandPlayerByMatch()
    {
        return Utility.Random(GameManager.Instance._random, _potentialUnderstandPlayerByMatchMin, _potentialUnderstandPlayerByMatchMax);
    }

    public int GetBaseEnduranceRecover()
    {
        return _baseEnduranceRecover;
    }

    public float GetMemberFixedPotentialAdd()
    {
        return _memberFixedPotentialAdd;
    }

    public float GetRatingMagnification(EMGameType game)
    {
        if (game == EMGameType.FPS)
            return _ratingMagnificationFPS;
        else
            return _ratingMagnificationMOBA;
    }

    /// <summary>
    /// 英雄理解合成消耗数量
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    public int GetHeroUnderstandConsume(int level)
    {
        for (int i = 0; i < _heroUnderstandingResearchConsume.Count; i++)
        {
            if(level - 1 == i)
            {
                return _heroUnderstandingResearchConsume[i];
            }
        }
        return 30;
    }

    /// <summary>
    /// 英雄理解合成时间
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    public int GetHeroUnderstandTime(int level)
    {
        for (int i = 0; i < _heroUnderstandingResearchTime.Count; i++)
        {
            if (level - 1 == i)
            {
                return _heroUnderstandingResearchTime[i];
            }
        }
        return 7;
    }

    /// <summary>
    /// moba对线回城血量（0保守，1普通，2激进）
    /// </summary>
    /// <param name="attitude"></param>
    /// <returns></returns>
    public float GetMobaBackBaseHpPercentByAttitude(int attitude)
    {
        if (attitude < _mobaBackBaseHpPercentByAttitude.Count)
            return _mobaBackBaseHpPercentByAttitude[attitude];

        return 0.6f;
    }

    #endregion

    #region ClubIcon
    public int _clubIconShapeCount;
    public int _clubIconTextureCount;
    public int _clubIconLogoCount;
    public List<Color> _clubIconColors;

    void LoadClubIconCfg()
    {
        LuaManager.Instance.DoFile("CfgClubIcon.lua");
        LuaTable cfgClubIcon = LuaManager.Instance.GetTable("CfgClubIcon");

        _clubIconShapeCount = (int)(double)cfgClubIcon["shapeCount"];
        _clubIconTextureCount = (int)(double)cfgClubIcon["textureCount"]; ;
        _clubIconLogoCount = (int)(double)cfgClubIcon["logoCount"];

        //收集颜色
        _clubIconColors = new List<Color>();
        LuaTable color = cfgClubIcon["color"] as LuaTable;
        for (int i = 0; i < color.Length; i++)
        {
            string c = color[i + 1].ToString();
            float r = Convert.ToInt32(c.Substring(0, 2), 16);
            float g = Convert.ToInt32(c.Substring(2, 2), 16);
            float b = Convert.ToInt32(c.Substring(4, 2), 16);
            _clubIconColors.Add(new Color(r / 255, g / 255, b / 255));
        }
    }
    #endregion

    #region Competition

    //每场比赛 队员的消耗
    public class CfgMatchConsume : EMData
    {
        public int competitionId;
        public float[] mentalConsumePerMatch;
        public float[] bodyConsumePerMatch;
    }

    //每场比赛收入
    public class CfgMatchRevenue : EMData
    {
        public int competitionId;
        public int revenueWin;
        public int revenueLose;
    }

    public class CfgCompetitionResult : EMData
    {
        public string ID;
        public string[] Descripetion;
    }

    public class CfgMatchAISimParam : EMData
    {
        public int id;
        public string param;
        public int[] value;
    }

    [Serializable]
    public class CfgCup : EMData
    {
        public int id;
        public string name;
        public string icon;
        public string abbreviation;
        public EMGameType game;
        public EMCupType type;
        public int[] cycle;
        public List<int[]> phase;
        public string[] phaseName;
        public int date;
        public string description;
        public string qulifier;
        public string descriptionRule;
        public int bonus;
        public float[] bonusRate;
        public float bonusLevel;
        public float challengeLevel;
        public float fansLevel;
        public int[] sponsor;
    }

    [Serializable]
    public class CfgCupPhase : EMData
    {
        public int id;
        public string[] teams;
        public int forceEntry;
        public string replace;
        public string[] replaceTeams;
        public EMCupCompetitionType type;
        public EMCupCompetitionSystem[] system;
        public int teamCount;
        public int promotionCount;
        public int rounds;
        public int randomBye;
        public int[] roundDay;
        public string groupName;
    }

    public class CfgCupScore : EMData
    {
        public EMCupType cupLevel;
        public int score16;
        public int score8;
        public int score4;
        public int score2;
        public int score1;
    }

    public class CfgEmailContent : EMData
    {
        public int id;
        public string name;
        public EmailType emailType;
        public int contentID;
        public EMEmailCupConditionEnum condition;
        public string[] dialog;
    }

    public class CfgEmailMediaContent : EMData
    {
        public EmailType emailType;
        public string[] contents;
    }

    public Dictionary<int, CfgCompetition> _cfgEMSeason;
    public Dictionary<string, CfgCompetitionResult> _cfgCompetitionoResult;

    public List<int> _cfgSeasonStartDay, _cfgSeasonEndDay;

    protected List<CfgMatchConsume> _matchConsumeData;
    protected List<CfgMatchRevenue> _matchRevenue;

    //public List<CfgMatchAISimParam> _cfgMatchAISimParam;

    public List<CfgCup> _cfgCup;
    protected Dictionary<int,CfgCupPhase> _cfgCupPhase;
    protected List<CfgCupScore> _cfgCupScore;
    protected Dictionary<int, CfgEmailContent> _cfgEmailContent;
    protected Dictionary<EmailType, CfgEmailMediaContent> _cfgEmailMediaContent;

    void LoadCompetitionCfg()
    {
        LuaManager.Instance.DoFile("CfgCompetition.lua");
        LuaDictTable competitions = LuaManager.Instance.GetTable("CfgCompetition").ToDictTable();
        _cfgEMSeason = new Dictionary<int, CfgCompetition>();
        foreach (var competition in competitions)
        {
            LuaTable competitionTable = (LuaTable)competition.Value;
            int key = Convert.ToInt32(competitionTable["id"]);

            CfgCompetition cp = new CfgCompetition();
            cp.LoadCfg(competitionTable);
            _cfgEMSeason.Add(key, cp);

            if (null == _cfgSeasonStartDay || _cfgSeasonStartDay.Count == 0)
            {
                LuaArrayTable start = ((LuaTable)competitionTable["startDay"]).ToArrayTable();
                _cfgSeasonStartDay = new List<int>();
                foreach (var item in start)
                {
                    _cfgSeasonStartDay.Add(Convert.ToInt32(item));
                }

                LuaArrayTable end = ((LuaTable)competitionTable["endDay"]).ToArrayTable();
                _cfgSeasonEndDay = new List<int>();
                foreach (var item in end)
                {
                    _cfgSeasonEndDay.Add(Convert.ToInt32(item));
                }
            }
        }

        LuaDictTable luaTable = LuaManager.Instance.GetTable("CfgCompetitionResult").ToDictTable();
        _cfgCompetitionoResult = new Dictionary<string, CfgCompetitionResult>();
        foreach (var competitionR in luaTable)
        {
            LuaTable competitionTable = (LuaTable)competitionR.Value;
            string key = competitionTable["ID"].ToString();

            CfgCompetitionResult cp = new CfgCompetitionResult();
            cp.LoadCfg(competitionTable);
            _cfgCompetitionoResult.Add(key, cp);
        }

        _matchConsumeData = new List<CfgMatchConsume>();
        LuaDictTable dicTable = LuaManager.Instance.GetTable("CfgMatchConsume").ToDictTable();
        foreach (var t in dicTable)
        {
            LuaTable valueTable = t.Value as LuaTable;
            CfgMatchConsume data = new CfgMatchConsume();
            data.LoadCfg(valueTable);
            _matchConsumeData.Add(data);
        }

        _matchRevenue = new List<CfgMatchRevenue>();
        dicTable = LuaManager.Instance.GetTable("CfgMatchRevenue").ToDictTable();
        foreach (var t in dicTable)
        {
            LuaTable valueTable = t.Value as LuaTable;
            CfgMatchRevenue data = new CfgMatchRevenue();
            data.LoadCfg(valueTable);
            _matchRevenue.Add(data);
        }

        //_cfgMatchAISimParam = new List<CfgMatchAISimParam>();
        //LuaTable table = GetTable("CfgMatchAISimParam");
        //for (int i = 1; i <= table.Length; i++)
        //{
        //    CfgMatchAISimParam param = new CfgMatchAISimParam();
        //    param.LoadCfg((LuaTable)table[i]);
        //    _cfgMatchAISimParam.Add(param);
        //}

        _cfgCup = new List<CfgCup>();
        dicTable = GetTable("CfgCup").ToDictTable();
        foreach (var t in dicTable)
        {
            LuaTable valueTable = t.Value as LuaTable;
            CfgCup cup = new CfgCup();
            cup.LoadCfg(valueTable);
            cup.phase = new List<int[]>();
            LuaTable phase = valueTable["phase"] as LuaTable;
            object[] phases = phase.ToArray();
            for (int i = 0; i < phases.Length; i++)
            {
                object[] array = (phases[i] as LuaTable).ToArray();
                int[] p = new int[array.Length];
                for (int j = 0; j < array.Length; j++)
                {
                    p[j] = (int)((double)array[j]);
                }
                cup.phase.Add(p);
            }
            _cfgCup.Add(cup);
        }

        _cfgCupPhase = new Dictionary<int, CfgCupPhase>();
        dicTable = GetTable("CfgCupPhase").ToDictTable();
        foreach (var t in dicTable)
        {
            LuaTable valueTable = t.Value as LuaTable;
            CfgCupPhase cup = new CfgCupPhase();
            cup.LoadCfg(valueTable);

            object[] array = (valueTable["system"] as LuaTable).ToArray();
            cup.system = new EMCupCompetitionSystem[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                cup.system[i] = (EMCupCompetitionSystem)Enum.Parse(typeof(EMCupCompetitionSystem), array[i].ToString());
            }

            _cfgCupPhase.Add(cup.id, cup);
        }

        _cfgCupScore = new List<CfgCupScore>();
        luaTable = GetTable("CfgCupScore").ToDictTable();
        foreach (var v in luaTable)
        {
            LuaTable valueTable = v.Value as LuaTable;
            CfgCupScore cfg = new CfgCupScore();
            cfg.LoadCfg(valueTable);
            _cfgCupScore.Add(cfg);
        }

        luaTable = LuaManager.Instance.GetTable("CfgEmailContent").ToDictTable();
        _cfgEmailContent = new Dictionary<int, CfgEmailContent>();
        foreach (var v in luaTable)
        {
            LuaTable valueTable = v.Value as LuaTable;
            int id = Convert.ToInt32(valueTable["id"].ToString());

            CfgEmailContent data = new CfgEmailContent();
            data.LoadCfg(valueTable);
            _cfgEmailContent.Add(id, data);
        }

        luaTable = LuaManager.Instance.GetTable("CfgEmailMediaContent").ToDictTable();
        _cfgEmailMediaContent = new Dictionary<EmailType, CfgEmailMediaContent>();
        foreach (var v in luaTable)
        {
            LuaTable valueTable = v.Value as LuaTable;
            EmailType id = (EmailType)Enum.Parse(typeof(EmailType) ,valueTable["emailType"].ToString());

            CfgEmailMediaContent data = new CfgEmailMediaContent();
            data.LoadCfg(valueTable);
            _cfgEmailMediaContent.Add(id, data);
        }
    }

    public int GetCupScore(EMCupType cupType, int rank)
    {
        foreach (var item in _cfgCupScore)
        {
            if (item.cupLevel == cupType)
            {
                if (rank == 1)
                {
                    return item.score1;
                }
                else if (rank <= 2)
                {
                    return item.score2;
                }
                else if (rank <= 4)
                {
                    return item.score4;
                }
                else if (rank <= 8)
                {
                    return item.score8;
                }
                else if (rank <= 16)
                {
                    return item.score16;
                }
                break;
            }
        }
        return 0;
    }

    public void ReloadCompetitionConfig()
    {
        LuaManager.Instance.DoFile("CfgCompetition.lua");
        LuaDictTable competitions = LuaManager.Instance.GetTable("CfgCompetition").ToDictTable();
        _cfgEMSeason = new Dictionary<int, CfgCompetition>();
        foreach (var competition in competitions)
        {
            LuaTable competitionTable = (LuaTable)competition.Value;
            int key = Convert.ToInt32(competitionTable["id"]);

            CfgCompetition cp = new CfgCompetition();
            cp.LoadCfg(competitionTable);
            _cfgEMSeason.Add(key, cp);

            if (null == _cfgSeasonStartDay || _cfgSeasonStartDay.Count == 0)
            {
                LuaArrayTable start = ((LuaTable)competitionTable["startDay"]).ToArrayTable();
                _cfgSeasonStartDay = new List<int>();
                foreach (var item in start)
                {
                    _cfgSeasonStartDay.Add(Convert.ToInt32(item));
                }

                LuaArrayTable end = ((LuaTable)competitionTable["endDay"]).ToArrayTable();
                _cfgSeasonEndDay = new List<int>();
                foreach (var item in end)
                {
                    _cfgSeasonEndDay.Add(Convert.ToInt32(item));
                }
            }
        }
    }

    public List<string> GetEmailMediaContent(EmailType type, int index,EMCup cup)
    {
        List<CfgEmailContent> content = new List<CfgEmailContent>();
        foreach (var item in _cfgEmailContent)
        {
            if (item.Value.emailType == type && item.Value.contentID == index)
            {
                content.Add(item.Value);
            }
        }

        List<string> useContent = new List<string>();
        for (int i = 0; i < content.Count; i++)
        {
            switch (content[i].condition)
            {
                case EMEmailCupConditionEnum.None:
                    for (int j = 0; j < content[i].dialog.Length; j++)
                    {
                        useContent.Add(content[i].dialog[j]);
                    }
                    return useContent;
                case EMEmailCupConditionEnum.IsWorldCup://世界级杯赛
                    if (cup.Const.type == EMCupType.WORLD)
                    {
                        for (int j = 0; j < content[i].dialog.Length; j++)
                        {
                            useContent.Add(content[i].dialog[j]);
                        }
                        return useContent;
                    }
                    break;

                case EMEmailCupConditionEnum.IsICCup://洲际级杯赛
                    if (cup.Const.type == EMCupType.IC)
                    {
                        for (int j = 0; j < content[i].dialog.Length; j++)
                        {
                            useContent.Add(content[i].dialog[j]);
                        }
                        return useContent;
                    }
                    break;
                case EMEmailCupConditionEnum.IsAERACup://地区级杯赛
                    if (cup.Const.type == EMCupType.AREA)
                    {
                        for (int j = 0; j < content[i].dialog.Length; j++)
                        {
                            useContent.Add(content[i].dialog[j]);
                        }
                        return useContent;
                    }
                    break;
                case EMEmailCupConditionEnum.IsMINICup://迷你级杯赛
                    if (cup.Const.type == EMCupType.MINI)
                    {
                        for (int j = 0; j < content[i].dialog.Length; j++)
                        {
                            useContent.Add(content[i].dialog[j]);
                        }
                        return useContent;
                    }
                    break;
                case EMEmailCupConditionEnum.IsFristInCup://第一次参加该杯赛
                    if (cup.PlayerHistory._recentRank == null || cup.PlayerHistory._recentRank._time.Year == GameManager.Instance._game.CurrentDate.Year)
                    {
                        for (int j = 0; j < content[i].dialog.Length; j++)
                        {
                            useContent.Add(content[i].dialog[j]);
                        }
                        return useContent;
                    }
                    break;
                case EMEmailCupConditionEnum.IsNotFristInCup://非第一次参加该杯赛
                    if (cup.PlayerHistory._recentRank != null && cup.PlayerHistory._recentRank._time.Year != GameManager.Instance._game.CurrentDate.Year)
                    {
                        for (int j = 0; j < content[i].dialog.Length; j++)
                        {
                            useContent.Add(content[i].dialog[j]);
                        }
                        return useContent;
                    }
                    break;
                case EMEmailCupConditionEnum.HasHighLeagueLevelEnemyTeam://参数队伍里有联赛等级高于玩家
                    {
                        if (HasHighLeagueLevelEnemyTeam(cup))
                        {
                            for (int j = 0; j < content[i].dialog.Length; j++)
                            {
                                useContent.Add(content[i].dialog[j]);
                            }
                            return useContent;
                        }
                    }
                    break;
                case EMEmailCupConditionEnum.HasHighLeaguePositionEnemyTeam://参数队里有队伍联赛排名高于玩家
                    {
                        if (!HasHighLeaguePositionEnemyTeam(cup))
                        {
                            for (int j = 0; j < content[i].dialog.Length; j++)
                            {
                                useContent.Add(content[i].dialog[j]);
                            }
                            return useContent;
                        }
                    }
                    break;
                case EMEmailCupConditionEnum.NoHighLeaguePositionEnemyTeam://参数队里有队伍联赛排名都不高于玩家
                    {
                        if (HasHighLeaguePositionEnemyTeam(cup))
                        {
                            for (int j = 0; j < content[i].dialog.Length; j++)
                            {
                                useContent.Add(content[i].dialog[j]);
                            }
                            return useContent;
                        }
                    }
                    break;
                case EMEmailCupConditionEnum.NotWorldCup_NotChampion://非世界级杯赛，成绩非冠军
                    {
                        if (NotWorldCup_NotChampion(cup))
                        {
                            for (int j = 0; j < content[i].dialog.Length; j++)
                            {
                                useContent.Add(content[i].dialog[j]);
                            }
                            return useContent;
                        }
                    }
                    break;
                case EMEmailCupConditionEnum.NotWorldCup_IsChampion://非世界级杯赛，成绩是冠军
                    {
                        if (NotWorldCup_IsChampion(cup))
                        {
                            for (int j = 0; j < content[i].dialog.Length; j++)
                            {
                                useContent.Add(content[i].dialog[j]);
                            }
                            return useContent;
                        }
                    }
                    break;
                case EMEmailCupConditionEnum.IsWorldCup_IsChampion://世界级杯赛，成绩是冠军
                    {
                        if (IsWorldCup_IsChampion(cup))
                        {
                            for (int j = 0; j < content[i].dialog.Length; j++)
                            {
                                useContent.Add(content[i].dialog[j]);
                            }
                            return useContent;
                        }
                    }
                    break;
                case EMEmailCupConditionEnum.IsWorldCup_ReusltGood://世界级杯赛，成绩处于上游的1/2
                    {
                        if (IsWorldCup_ReusltGood(cup))
                        {
                            for (int j = 0; j < content[i].dialog.Length; j++)
                            {
                                useContent.Add(content[i].dialog[j]);
                            }
                            return useContent;
                        }
                    }
                    break;
                case EMEmailCupConditionEnum.IsWorldCup_ReusltBad://世界级杯赛，成绩处于下游的1/2
                    {
                        if (IsWorldCup_ReusltBad(cup))
                        {
                            for (int j = 0; j < content[i].dialog.Length; j++)
                            {
                                useContent.Add(content[i].dialog[j]);
                            }
                            return useContent;
                        }
                    }
                    break;
                case EMEmailCupConditionEnum.NotFristInCup_ReusltWorseThenLast://非第一次参赛，成绩不如上一次
                    {
                        if (NotFristInCup_ReusltWorseThenLast(cup))
                        {
                            for (int j = 0; j < content[i].dialog.Length; j++)
                            {
                                useContent.Add(content[i].dialog[j]);
                            }
                            return useContent;
                        }
                    }
                    break;
                case EMEmailCupConditionEnum.NotFristInCup_ReusltBetterThenLast://非第一次参赛，成绩比上一次好
                    {
                        if (NotFristInCup_ReusltBetterThenLast(cup))
                        {
                            for (int j = 0; j < content[i].dialog.Length; j++)
                            {
                                useContent.Add(content[i].dialog[j]);
                            }
                            return useContent;
                        }
                    }
                    break;
                case EMEmailCupConditionEnum.NotFristInCup_ReusltEqualLast://非第一次参赛，成绩和上一次一样
                    {
                        if (NotFristInCup_ReusltEqualLast(cup))
                        {
                            for (int j = 0; j < content[i].dialog.Length; j++)
                            {
                                useContent.Add(content[i].dialog[j]);
                            }
                            return useContent;
                        }
                    }
                    break;
                case EMEmailCupConditionEnum.NotFristInCup_IsChampion://非第一次参赛，成绩是冠军
                    {
                        if (NotFristInCup_IsChampion(cup))
                        {
                            for (int j = 0; j < content[i].dialog.Length; j++)
                            {
                                useContent.Add(content[i].dialog[j]);
                            }
                            return useContent;
                        }
                    }
                    break;
                case EMEmailCupConditionEnum.ReusltIsChampion://本次是冠军
                    {
                        if (cup.GetCupTeamRanks()[0] == GameManager.Instance._game.GetPlayerTeam()._data.id)
                        {
                            for (int j = 0; j < content[i].dialog.Length; j++)
                            {
                                useContent.Add(content[i].dialog[j]);
                            }
                            return useContent;
                        }
                    }
                    break;
                case EMEmailCupConditionEnum.ReusltNotChampion://本次不是冠军
                    {
                        if (cup.GetCupTeamRanks()[0] != GameManager.Instance._game.GetPlayerTeam()._data.id)
                        {
                            for (int j = 0; j < content[i].dialog.Length; j++)
                            {
                                useContent.Add(content[i].dialog[j]);
                            }
                            return useContent;
                        }
                    }
                    break;
                case EMEmailCupConditionEnum.IsAllLowLeagueLevelEnemyTeam:
                    {
                        if (IsAllLowLeagueLevelEnemyTeam(cup))
                        {
                            for (int j = 0; j < content[i].dialog.Length; j++)
                            {
                                useContent.Add(content[i].dialog[j]);
                            }
                            return useContent;
                        }
                    }
                    break;
            }
        }
        Utility.LogError("could`t find this email condition");
        return null;
    }

    #region    /// //判断杯赛各条件
    /// <summary>
    /// //判断杯赛各条件
    /// </summary>
    public bool HasHighLeagueLevelEnemyTeam(EMCup cup)//参数队伍里所有队伍的联赛等级都低于玩家
    {
        int myTeamLevel = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level;
        foreach (var item in cup.phases[0]._group)
        {
            foreach (var a in item._team)
            {
                EMTeam team = GameManager.Instance._game.GetTeam(a._teamId);
                if (team.GetCurrentLeague().Const.level > myTeamLevel)
                    return true;
            }
        }
        return false;
    }

    public bool HasHighLeaguePositionEnemyTeam(EMCup cup)
    {
        int myTeamLevel = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level;
        int myRank = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeagueRank();
        foreach (var item in cup.phases[0]._group)
        {
            foreach (var a in item._team)
            {
                EMTeam team = GameManager.Instance._game.GetTeam(a._teamId);
                if (team.GetCurrentLeague().Const.level == myTeamLevel)
                {
                    if(team.GetCurrentLeagueRank() > myRank)
                        return true;
                }
                    
            }
        }
        return false;
    }

    public bool NotWorldCup_NotChampion(EMCup cup)
    {
        int myId = GameManager.Instance._game.GetPlayerTeam()._data.id;
        if (cup.Const.type != EMCupType.WORLD)
        {
            if(cup.GetCupTeamRanks()[0] != myId)
                return true;
        }
        return false;
    }

    public bool NotWorldCup_IsChampion(EMCup cup)
    {
        int myId = GameManager.Instance._game.GetPlayerTeam()._data.id;
        if (cup.Const.type != EMCupType.WORLD)
        {
            if (cup.GetCupTeamRanks()[0] == myId)
                return true;
        }
        return false;
    }

    public bool IsWorldCup_IsChampion(EMCup cup)
    {
        int myId = GameManager.Instance._game.GetPlayerTeam()._data.id;
        if (cup.Const.type == EMCupType.WORLD)
        {
            if (cup.GetCupTeamRanks()[0] == myId)
                return true;
        }
        return false;
    }

    public bool IsWorldCup_ReusltGood(EMCup cup)
    {
        int myId = GameManager.Instance._game.GetPlayerTeam()._data.id;
        if (cup.Const.type == EMCupType.WORLD)
        {
            for (int i = 0; i < cup.GetCupTeamRanks().Count/2; i++)
            {
                if (cup.GetCupTeamRanks()[i] == myId)
                    return true;
            }
        }
        return false;
    }

    public bool IsWorldCup_ReusltBad(EMCup cup)
    {
        int myId = GameManager.Instance._game.GetPlayerTeam()._data.id;
        if (cup.Const.type == EMCupType.WORLD)
        {
            for (int i = cup.GetCupTeamRanks().Count/2; i < cup.GetCupTeamRanks().Count; i++)
            {
                if (cup.GetCupTeamRanks()[i] == myId)
                    return true;
            }
        }
        return false;
    }

    public bool NotFristInCup_ReusltWorseThenLast(EMCup cup)
    {
        int myRank = 0;
        int myId = GameManager.Instance._game.GetPlayerTeam()._data.id;
        if (cup.PlayerHistory._recentRank != null)
        {
            for (int i = 0; i < cup.GetCupTeamRanks().Count; i++)
            {
                if (cup.GetCupTeamRanks()[i] == myId)
                {
                    myRank = i + 1;
                    break;
                }
            }
            if (myRank > cup.PlayerHistory._recentRank._rank)
                return true;
        }
        return false;
    }

    public bool NotFristInCup_ReusltBetterThenLast(EMCup cup)
    {
        int myRank = 0;
        int myId = GameManager.Instance._game.GetPlayerTeam()._data.id;
        if (cup.PlayerHistory._recentRank != null)
        {
            for (int i = 0; i < cup.GetCupTeamRanks().Count; i++)
            {
                if (cup.GetCupTeamRanks()[i] == myId)
                {
                    myRank = i + 1;
                    break;
                }
            }
            if (myRank < cup.PlayerHistory._recentRank._rank)
                return true;
        }
        return false;
    }

    public bool NotFristInCup_ReusltEqualLast(EMCup cup)
    {
        int myId = GameManager.Instance._game.GetPlayerTeam()._data.id;
        if (cup.PlayerHistory._recentRank != null)
        {
            if (cup.PlayerHistory._recentRank._rank > cup.GetCupTeamRanks().Count)
                return false;
            if (cup.GetCupTeamRanks()[cup.PlayerHistory._recentRank._rank - 1] == myId)
                return true;
        }
        return false;
    }

    public bool NotFristInCup_IsChampion(EMCup cup)
    {
        int myId = GameManager.Instance._game.GetPlayerTeam()._data.id;
        if (cup.PlayerHistory._recentRank != null)
        {
            if (cup.GetCupTeamRanks()[0] == myId)
                return true;
        }
        return false;
    }
    public bool IsAllLowLeagueLevelEnemyTeam(EMCup cup)
    {
        int myTeamLevel = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level;
        foreach (var item in cup.phases[0]._group)
        {
            foreach (var a in item._team)
            {
                EMTeam team = GameManager.Instance._game.GetTeam(a._teamId);
                if (team.GetCurrentLeague().Const.level > myTeamLevel)
                    return false;
            }
        }
        return true;
    }
    #endregion

    public List<string> GetEmailMediaSpeak(EmailType type, int count, System.Random random)
    {
        if (count > _cfgEmailMediaContent[type].contents.Length)
        {
            Debug.LogError("media count more than table sheet");
            return null;
        }
        List<int> myIndexes = new List<int>();
        int j = 0;
        
        while (j < count)
        {
            int index = Utility.Random(random, 0, _cfgEmailMediaContent[type].contents.Length);
            if (!myIndexes.Contains(index))
            {
                myIndexes.Add(index);
                j++;
            }
            
        }
        List<string> myContent = new List<string>();
        for (int i = 0; i < count; i++)
        {
            myContent.Add(_cfgEmailMediaContent[type].contents[myIndexes[i]]);
        }
        return myContent;
    }

    public float GetRankBounes(int _leagueID,int rank)
    {
        foreach (var item in _cfgEMSeason)
        {
            if (item.Key == _leagueID)
            {
                EMSeason _season = GameManager.Instance._game.GetSeason(item.Key);
                if (rank < item.Value.bonusRate.Length)
                {
                   return item.Value.bonus * item.Value.bonusRate[rank];

                }
            }
        }
        return 0;
    }

    public CfgCompetition GetCompetition(int level, EMGameType game, EMDivision division)
    {
        foreach (var item in _cfgEMSeason)
        {
            if(item.Value.level == level && item.Value.game == game && item.Value.division == division)
            {
                return item.Value;
            }
        }
        return null;
    }

    //public EMMatch.WinType type;
    //public string[] GetThisGameDesc(EMMatch thisMatch)
    //{
    //    if (thisMatch.Team1.IsPlayerTeam())
    //    {
    //        if (thisMatch.Result.scroe[0] > thisMatch.Result.scroe[1])
    //        {
    //            type = thisMatch.Result.winType;
    //        }
    //        else
    //        {
    //            switch (thisMatch.Result.winType)
    //            {
    //                case EMMatch.WinType.winBig:
    //                    type = EMMatch.WinType.loseBig;
    //                    break;
    //                case EMMatch.WinType.win:
    //                    type = EMMatch.WinType.lose;
    //                    break;
    //                case EMMatch.WinType.winSmall:
    //                    type = EMMatch.WinType.loseSmall;
    //                    break;
    //            }
    //        }
    //    }
    //    else
    //    {
    //        if (thisMatch.Result.scroe[0] < thisMatch.Result.scroe[1])
    //        {
    //            type = thisMatch.Result.winType;
    //        }
    //        else
    //        {
    //            switch (thisMatch.Result.winType)
    //            {
    //                case EMMatch.WinType.winBig:
    //                    type = EMMatch.WinType.loseBig;
    //                    break;
    //                case EMMatch.WinType.win:
    //                    type = EMMatch.WinType.lose;
    //                    break;
    //                case EMMatch.WinType.winSmall:
    //                    type = EMMatch.WinType.loseSmall;
    //                    break;
    //            }
    //        }
    //    }
    //    foreach (var v in _cfgCompetitionoResult)
    //    {
    //        if (v.Key == type.ToString())
    //            return v.Value.Descripetion;
    //    }
    //    return null;
    //}

    public string GetwinBigDesc(EMMatch match, EMMatch.WinType type)
    {
        if (match.Team1._data.game == EMGameType.MOBA)
        {
            foreach (var v in _cfgCompetitionoResult)
            {
                if (v.Key == type.ToString())
                    return v.Value.Descripetion[0];
            }
        }
        else
        {
            foreach (var v in _cfgCompetitionoResult)
            {
                if (v.Key == type.ToString())
                    return v.Value.Descripetion[1];
            }
        }
        return null;
    }

    public CfgMatchConsume GetMatchConsume(int cpLevel)
    {
        for (int i = 0; i < _matchConsumeData.Count; i++)
        {
            if (_matchConsumeData[i].competitionId == cpLevel)
            {
                return _matchConsumeData[i];
            }
        }

        return null;
    }

    public CfgMatchRevenue GetMatchRevenue(int cpLevel)
    {
        for (int i = 0; i < _matchRevenue.Count; i++)
        {
            if (_matchRevenue[i].competitionId == cpLevel)
            {
                return _matchRevenue[i];
            }
        }
        return null;
    }

    public CfgCup GetCup(int id)
    {
        foreach (var c in _cfgCup)
        {
            if (c.id == id)
                return c;
        }

        Utility.LogError("Connot find cup " + id + " !!!");
        return null;
    }

    public List<CfgCup> GetCupsForMonth(DateTime date)
    {
        List<CfgCup> result = new List<CfgCup>();

        int start = date.DayOfYear;
        int end = 0;
        for (int i = 1; i <= date.Month; i++)
        {
            end += DateTime.DaysInMonth(date.Year, i);
        }

        foreach (var cup in _cfgCup)
        {
            if(cup.date >= start && cup.date <= end)
            {
                int year = date.Year - cup.cycle[0];
                if(year == 0 || year % cup.cycle[1] == 0) //满足杯赛举办周期
                    result.Add(cup);
            }
        }

        return result;
    }

    public CfgCupPhase GetCupPhase(int phaseID)
    {
        if(!_cfgCupPhase.ContainsKey(phaseID))
        {
            Utility.LogError(phaseID + " phase doesn't exsit !!!");
            return null;
        }

        return _cfgCupPhase[phaseID];
    }

    public bool IsCupHasThirdRank(int cupId)
    {
        CfgCup cup = GetCup(cupId);
        return GetCupPhase(cup.phase[cup.phase.Count - 1][0]).type != EMCupCompetitionType.KnockOut;
    }

    public int GetCupTotalTeamCount(int cupId)
    {
        int count = 0;
        CfgCup cup = GetCup(cupId);
        foreach (var g in cup.phase[0])
        {
            CfgCupPhase phase = GetCupPhase(g);
            count += phase.teamCount;
        }

        return count;
    }

    #endregion

    #region Club Level

    public class ClubLevelData : EMData
    {
        public int level;
        public float value;
    }

    public class CfgCommunication : EMData
    {
        public int id;
        public string stringID;
        //public int[] baseInfo;
        //public int[] claim;
        //public int[] relationAdd;
        //public int[] relationReduce;
        public int[] initialRelation;
        //public string[] goodAtTraining;
        //public string[] badAtTraining;
        public string money;
        public string exp;
        public string skill;
    }

    public class CfgCommunicationMoney : EMData
    {
        public int id;
        public string stringID;
        public int[] moneyAdd;
        public float interestWeight;
        public float noInterestWeight;
    }

    public class CfgCommunicationExp : EMData
    {
        public int id;
        public string stringID;
        public float[] expAdd1;
        public float[] expAdd2;
        public float[] expAdd3;
        public float[] expAdd4;
        public float[] expAdd5;

        public int expLevel1;
        public int expLevel2;
        public int expLevel3;
        public int expLevel4;
        public int expLevel5;

        public float interestWeight;
        public float noInterestWeight;

        public List<float[]> expAdd;
        public List<int> expLevel;
        public override void InitData()
        {
            expAdd = new List<float[]>();
            expAdd.Add(expAdd1);
            expAdd.Add(expAdd2);
            expAdd.Add(expAdd3);
            expAdd.Add(expAdd4);
            expAdd.Add(expAdd5);
            expLevel = new List<int>();
            expLevel.Add(expLevel1);
            expLevel.Add(expLevel2);
            expLevel.Add(expLevel3);
            expLevel.Add(expLevel4);
            expLevel.Add(expLevel5);
        }
    }

    public class CfgCommunicationSkill : EMData
    {
        public class CfgCommunicationSkillItem
        {
            public List<EMMobaUnderstandType> type;
            public List<string> param;
            public List<int> num;
            public List<int> level;
            public List<float> weight;

            public CfgCommunicationSkillItem()
            {
                type = new List<EMMobaUnderstandType>();
                param = new List<string>();
            }
        }

        public int id;
        public string stringID;
        public string[] skill1;
        public string[] skill2;
        public string[] skill3;
        public string[] skill4;
        public string[] skill5;

        public float interestWeight;
        public float noInterestWeight;

        public List<List<CfgCommunicationSkillItem>> skillItems;
        public override void InitData()
        {
            skillItems = new List<List<CfgCommunicationSkillItem>>();
            skillItems.Add(Analysis(skill1));
            skillItems.Add(Analysis(skill2));
            skillItems.Add(Analysis(skill3));
            skillItems.Add(Analysis(skill4));
            skillItems.Add(Analysis(skill5));
        }

        private List<CfgCommunicationSkillItem> Analysis(string[] skill)
        {
            List<CfgCommunicationSkillItem> reslut = new List<CfgCommunicationSkillItem>();

            for (int i = 0; i < skill.Length; i++)
            {
                if (string.IsNullOrEmpty(skill[i]))
                    continue;
                CfgCommunicationSkillItem item = new CfgCommunicationSkillItem();
                string[] detail = skill[i].Split(',');
                foreach (var part in detail)
                {
                    if (part.Contains("Num"))
                    {
                        string[] number = part.Split('_');
                        if (number.Length < 3)
                            Utility.LogError("CfgCommunicationSkill Num Error !!  ID : " + id);
                        else
                        {
                            item.num = new List<int>();
                            item.num.Add(int.Parse(number[1]));
                            item.num.Add(int.Parse(number[2]));
                        }
                    }
                    else if (part.Contains("Level"))
                    {
                        string[] level = part.Split('_');
                        item.level = new List<int>();
                        for(int j = 1; j < level.Length; j ++)
                        { 
                            item.level.Add(int.Parse(level[j]));
                        }
                    }
                    else if (part.Contains("Weight"))
                    {
                        string[] weight = part.Split('_');
                        item.weight = new List<float>();
                        for (int j = 1; j < weight.Length; j++)
                        {
                            item.weight.Add(float.Parse(weight[j]));
                        }
                    }
                    else
                    {
                        string[] type = part.Split('_');
                        object obj = Enum.Parse(typeof(EMMobaUnderstandType), type[0]);
                        if (null == obj)
                            Utility.LogError("CfgCommunicationSkill Unresolved Key Words " + type[0] + " !    ID : " + id);
                        else
                        {
                            item.type.Add((EMMobaUnderstandType)obj);
                            item.param.Add(type.Length > 1 ? type[1] : "");
                        }
                    }
                }
                reslut.Add(item);
            }

            return reslut;
        }
    }

    public class CfgCommunicationInfo : EMData
    {
        public int id;
        public string type;
        public float ratio;
        public string desc;
    }

    public class CfgCommunicationValue : EMData
    {
        public int id;
        public int money;
        public int exp;
        public int hero;
        public int cupScore;
        public int credit;

        public int level5hero;
        public int level4hero;
        public int level3hero;
        public int level2hero;
        public int level1hero;
        public int otherSkill;

        public List<int> heroSkill;

        public override void InitData()
        {
            heroSkill = new List<int>();
            heroSkill.Add(level1hero);
            heroSkill.Add(level2hero);
            heroSkill.Add(level3hero);
            heroSkill.Add(level4hero);
            heroSkill.Add(level5hero);
        }
    }

    public class CfgCommunicationTrain : EMData
    {
        public int id;
        public int trainDay;
        public int enduranceCost;
    }

    public class CfgCommunicationTrainHeroOutput : EMData
    {
        public int id;
        public int noFocusMin;
        public int noFocusMax;
        public int focusMin;
        public int focusMax;
    }

    public class CfgCommunicationTrainExpOutput : EMData
    {
        public int id;
        public int noFocusMin;
        public int noFocusMax;
        public int focusMin;
        public int focusMax;
    }

    public class CfgCommunicationLimitStar : EMData
    {
        public int leagueId;
        public float limitStar;
    }

    public List<ClubLevelData> _clubLevel;

    private Dictionary<string, CfgCommunication> _cfgCommunication;
    private Dictionary<string, CfgCommunicationMoney> _cfgCommunicationMoney;
    private Dictionary<string, CfgCommunicationExp> _cfgCommunicationExp;
    private Dictionary<string, CfgCommunicationSkill> _cfgCommunicationSkill;
    private Dictionary<int, CfgCommunicationInfo> _cfgCommunicationInfo;
    private Dictionary<int, CfgCommunicationValue> _cfgCommunicationValue;

    public List<CfgCommunicationTrain> _cfgCommunicationTrain;

    private Dictionary<int, CfgCommunicationTrainHeroOutput> _cfgCommunicationTrainHero;
    private Dictionary<int, CfgCommunicationTrainExpOutput> _cfgCommunicationTrainExp;

    private List<CfgCommunicationLimitStar> _cfgCommunicationLimitStar;

    public int tradeTimesLimitPerWeek { get; private set; }
    public float interestedInfluenceBuyingIn { get; private set; }
    public float interestedInfluenceSellingOut { get; private set; }
    public float uninterestedInfluenceBuyingIn { get; private set; }
    public float uninterestedInfluenceSellingOut { get; private set; }
    public float commonInfluenceBuyingIn { get; private set; }
    public float commonInfluenceSellingOut { get; private set; }
    public float criticalRelationValueOfCooperation { get; private set; }
    public float criticalRelationValueOfOppositional { get; private set; }
    public float maxRelationValueOfCooperation { get; private set; }
    public float minRelationValueOfOppositional { get; private set; }
    public float relationValueReduceByTradingWithOp { get; private set; }
    public float relationValueReduceByRefusingRequest { get; private set; }
    public float relationValueAddByTrading { get; private set; }
    public float relationValueAddByAcceptingRequest { get; private set; }
    public int initResourceWeeks { get; private set; }
    public int maxResourceWeeks { get; private set; }

    void LoadClubCfg()
    {
        LuaManager.Instance.DoFile("CfgClubLevel.lua");
        LuaManager.Instance.DoFile("CfgCommunication.lua");

        LuaTable CfgClubLevel = LuaManager.Instance.GetTable("CfgClubLevel");
        _clubLevel = new List<ClubLevelData>();

        for (int l = 1; l <= CfgClubLevel.Length; l++)
        {
            LuaTable levelTable = (LuaTable)CfgClubLevel[l];
            ClubLevelData data = new ClubLevelData();
            data.LoadCfg(levelTable);
            _clubLevel.Add(data);
        }

        LuaDictTable dic = GetTable("CfgCommunication").ToDictTable();
        _cfgCommunication = new Dictionary<string, CfgCommunication>();
        foreach (var item in dic)
        {
            CfgCommunication cfg = new CfgCommunication();
            cfg.LoadCfg(item.Value as LuaTable);
            _cfgCommunication.Add(cfg.stringID, cfg);
        }

        dic = GetTable("CfgCommunicationMoney").ToDictTable();
        _cfgCommunicationMoney = new Dictionary<string, CfgCommunicationMoney>();
        foreach (var item in dic)
        {
            CfgCommunicationMoney cfg = new CfgCommunicationMoney();
            cfg.LoadCfg(item.Value as LuaTable);
            _cfgCommunicationMoney.Add(cfg.stringID, cfg);
        }

        dic = GetTable("CfgCommunicationExp").ToDictTable();
        _cfgCommunicationExp = new Dictionary<string, CfgCommunicationExp>();
        foreach (var item in dic)
        {
            CfgCommunicationExp cfg = new CfgCommunicationExp();
            cfg.LoadCfg(item.Value as LuaTable);
            _cfgCommunicationExp.Add(cfg.stringID, cfg);
        }

        dic = GetTable("CfgCommunicationSkill").ToDictTable();
        _cfgCommunicationSkill = new Dictionary<string, CfgCommunicationSkill>();
        foreach (var item in dic)
        {
            CfgCommunicationSkill cfg = new CfgCommunicationSkill();
            cfg.LoadCfg(item.Value as LuaTable);
            _cfgCommunicationSkill.Add(cfg.stringID, cfg);
        }

        dic = GetTable("CfgCommunicationInfo").ToDictTable();
        _cfgCommunicationInfo = new Dictionary<int, CfgCommunicationInfo>();
        foreach (var item in dic)
        {
            CfgCommunicationInfo cfg = new CfgCommunicationInfo();
            cfg.LoadCfg(item.Value as LuaTable);
            _cfgCommunicationInfo.Add(cfg.id, cfg);
        }

        dic = GetTable("CfgCommunicationValue").ToDictTable();
        _cfgCommunicationValue = new Dictionary<int, CfgCommunicationValue>();
        foreach (var item in dic)
        {
            CfgCommunicationValue cfg = new CfgCommunicationValue();
            cfg.LoadCfg(item.Value as LuaTable);
            _cfgCommunicationValue.Add(cfg.id, cfg);
        }

        _cfgCommunicationTrain = new List<CfgCommunicationTrain>();
        LuaTable table = GetTable("CfgCommunicationTrain");
        for (int l = 1; l <= table.Length; l++)
        {
            LuaTable t = (LuaTable)table[l];
            CfgCommunicationTrain data = new CfgCommunicationTrain();
            data.LoadCfg(t);
            _cfgCommunicationTrain.Add(data);
        }

        _cfgCommunicationTrainHero = new Dictionary<int, CfgCommunicationTrainHeroOutput>();
        dic = GetTable("CfgCommunicationTrainHeroOutput").ToDictTable();
        foreach (var item in dic)
        {
            CfgCommunicationTrainHeroOutput cfg = new CfgCommunicationTrainHeroOutput();
            cfg.LoadCfg(item.Value as LuaTable);
            _cfgCommunicationTrainHero.Add(cfg.id, cfg);
        }

        _cfgCommunicationTrainExp = new Dictionary<int, CfgCommunicationTrainExpOutput>();
        dic = GetTable("CfgCommunicationTrainExpOutput").ToDictTable();
        foreach (var item in dic)
        {
            CfgCommunicationTrainExpOutput cfg = new CfgCommunicationTrainExpOutput();
            cfg.LoadCfg(item.Value as LuaTable);
            _cfgCommunicationTrainExp.Add(cfg.id, cfg);
        }

        _cfgCommunicationLimitStar = new List<CfgCommunicationLimitStar>();
        table = GetTable("CfgCommunicationLimitStar");
        for (int l = 1; l <= table.Length; l++)
        {
            LuaTable t = (LuaTable)table[l];
            CfgCommunicationLimitStar data = new CfgCommunicationLimitStar();
            data.LoadCfg(t);
            _cfgCommunicationLimitStar.Add(data);
        }

        tradeTimesLimitPerWeek = int.Parse((GetTable("CfgCommunicationCommon")["tradeTimesLimitPerWeek"] as LuaTable)["value"].ToString());
        interestedInfluenceBuyingIn = float.Parse((GetTable("CfgCommunicationCommon")["interestedInfluenceBuyingIn"] as LuaTable)["value"].ToString());
        interestedInfluenceSellingOut = float.Parse((GetTable("CfgCommunicationCommon")["interestedInfluenceSellingOut"] as LuaTable)["value"].ToString());
        uninterestedInfluenceBuyingIn = float.Parse((GetTable("CfgCommunicationCommon")["uninterestedInfluenceBuyingIn"] as LuaTable)["value"].ToString());
        uninterestedInfluenceSellingOut = float.Parse((GetTable("CfgCommunicationCommon")["uninterestedInfluenceSellingOut"] as LuaTable)["value"].ToString());
        commonInfluenceBuyingIn = float.Parse((GetTable("CfgCommunicationCommon")["commonInfluenceBuyingIn"] as LuaTable)["value"].ToString());
        commonInfluenceSellingOut = float.Parse((GetTable("CfgCommunicationCommon")["commonInfluenceSellingOut"] as LuaTable)["value"].ToString());
        criticalRelationValueOfCooperation = float.Parse((GetTable("CfgCommunicationCommon")["criticalRelationValueOfCooperation"] as LuaTable)["value"].ToString());
        criticalRelationValueOfOppositional = float.Parse((GetTable("CfgCommunicationCommon")["criticalRelationValueOfOppositional"] as LuaTable)["value"].ToString());
        maxRelationValueOfCooperation = float.Parse((GetTable("CfgCommunicationCommon")["maxRelationValueOfCooperation"] as LuaTable)["value"].ToString());
        minRelationValueOfOppositional = float.Parse((GetTable("CfgCommunicationCommon")["minRelationValueOfOppositional"] as LuaTable)["value"].ToString());
        relationValueReduceByTradingWithOp = float.Parse((GetTable("CfgCommunicationCommon")["relationValueReduceByTradingWithOp"] as LuaTable)["value"].ToString());
        relationValueReduceByRefusingRequest = float.Parse((GetTable("CfgCommunicationCommon")["relationValueReduceByRefusingRequest"] as LuaTable)["value"].ToString());
        relationValueAddByTrading = float.Parse((GetTable("CfgCommunicationCommon")["relationValueAddByTrading"] as LuaTable)["value"].ToString());
        relationValueAddByAcceptingRequest = float.Parse((GetTable("CfgCommunicationCommon")["relationValueAddByAcceptingRequest"] as LuaTable)["value"].ToString());
        initResourceWeeks = int.Parse((GetTable("CfgCommunicationCommon")["initResourceWeeks"] as LuaTable)["value"].ToString());
        maxResourceWeeks = int.Parse((GetTable("CfgCommunicationCommon")["maxResourceWeeks"] as LuaTable)["value"].ToString());
    }

    public CfgCommunication GetCfgCommunication(string stringID)
    {
        CfgCommunication result = null;
        _cfgCommunication.TryGetValue(stringID, out result);
        return result;
    }

    public CfgCommunicationInfo GetCfgCommunicationInfo(int id)
    {
        CfgCommunicationInfo result = null;
        if(!_cfgCommunicationInfo.TryGetValue(id, out result))
        {
            Utility.LogError("Cannot find CfgCommunicationInfo id : " + id);
        }
        return result;
    }

    public CfgCommunicationMoney GetCfgCommunicationMoney(string stringID)
    {
        CfgCommunicationMoney result = null;
        if(!_cfgCommunicationMoney.TryGetValue(stringID, out result))
        {
            Utility.LogError("Connot find CfgCommunicationMoney : " + stringID);
        }
        return result;
    }

    public CfgCommunicationExp GetCfgCommunicationExp(string stringID)
    {
        CfgCommunicationExp result = null;
        if (!_cfgCommunicationExp.TryGetValue(stringID, out result))
        {
            Utility.LogError("Connot find CfgCommunicationExp : " + stringID);
        }
        return result;
    }

    public CfgCommunicationSkill GetCfgCommunicationSkill(string stringID)
    {
        CfgCommunicationSkill result = null;
        if (!_cfgCommunicationSkill.TryGetValue(stringID, out result))
        {
            Utility.LogError("Connot find CfgCommunicationSkill : " + stringID);
        }
        return result;
    }

    public CfgCommunicationValue GetCfgCommunicationValue(int cpLevel)
    {
        CfgCommunicationValue result = null;
        if(!_cfgCommunicationValue.TryGetValue(cpLevel, out result))
        {
            Utility.LogError("Connot find CfgCommunicationValue : " + cpLevel);
        }
        return result;
    }

    public float GetCfgCommunicationLimitStar(int leagueLevel)
    {
        foreach (var item in _cfgCommunicationLimitStar)
        {
            if (item.leagueId == leagueLevel)
                return item.limitStar;
        }
        return 1;
    }

    public int GetCfgCommunicationTrainHeroOutput(int level, bool focus, System.Random random)
    {
        CfgCommunicationTrainHeroOutput cfg = null;
        if(_cfgCommunicationTrainHero.TryGetValue(level, out cfg))
        {
            if(focus)
            {
                return Utility.Random(random, cfg.focusMin, cfg.focusMax + 1);
            }
            else
            {
                return Utility.Random(random, cfg.noFocusMin, cfg.noFocusMax + 1);
            }
        }
        return 0;
    }

    public int GetCfgCommunicationTrainExpOutput(int level, bool focus, System.Random random)
    {
        CfgCommunicationTrainExpOutput cfg = null;
        if (_cfgCommunicationTrainExp.TryGetValue(level, out cfg))
        {
            if (focus)
            {
                return Utility.Random(random, cfg.focusMin, cfg.focusMax + 1);
            }
            else
            {
                return Utility.Random(random, cfg.noFocusMin, cfg.noFocusMax + 1);
            }
        }
        return 0;
    }

    #endregion

    #region Key Player

    public class CfgKeyPlayerData
    {
        public int type;
        public string description;
    }

    protected List<CfgKeyPlayerData> _cfgKeyPlayer;

    void LoadKeyPlayerCfg()
    {
        _cfgKeyPlayer = new List<CfgKeyPlayerData>();

        LuaManager.Instance.DoFile("CfgKeyPlayer.lua");
        LuaTable cfgKeyPlayer = LuaManager.Instance.GetTable("CfgKeyPlayer");

        LuaDictTable cfgKeyPlayerDic = cfgKeyPlayer.ToDictTable();
        foreach (var keyplayer in cfgKeyPlayerDic)
        {
            LuaTable keyplayerTable = (LuaTable)keyplayer.Value;

            CfgKeyPlayerData d = new CfgKeyPlayerData();
            d.type = Convert.ToInt32(keyplayerTable["type"]);
            d.description = keyplayerTable["description"].ToString();
            _cfgKeyPlayer.Add(d);
        }
    }

    public CfgKeyPlayerData GetKeyPlayerData(int randomSeed)
    {
        System.Random r = new System.Random(randomSeed);
        int index = r.Next(0, _cfgKeyPlayer.Count);
        return _cfgKeyPlayer[index];
    }

    #endregion

    #region Media
    public class CfgMediaPrediction
    {
        public int type;
        public string description;
    }

    protected List<string> _cfgMediaName;

    protected List<CfgMediaPrediction> _cfgMediaPrediction;

    void LoadMediaCfg()
    {
        _cfgMediaName = new List<string>();

        LuaManager.Instance.DoFile("CfgMedia.lua");
        LuaTable table = LuaManager.Instance.GetTable("CfgMedia");

        LuaDictTable tableDic = table.ToDictTable();
        foreach (var luaValue in tableDic)
        {
            LuaTable valueTable = (LuaTable)luaValue.Value;
            _cfgMediaName.Add(valueTable["name"].ToString());
        }

        _cfgMediaPrediction = new List<CfgMediaPrediction>();

        LuaTable predictionTable = LuaManager.Instance.GetTable("CfgMediaPrediction");

        LuaDictTable predictionTableDic = predictionTable.ToDictTable();
        foreach (var luaValue in predictionTableDic)
        {
            CfgMediaPrediction p = new CfgMediaPrediction();
            LuaTable valueTable = (LuaTable)luaValue.Value;
            p.type = Convert.ToInt32(valueTable["type"]);
            p.description = valueTable["description"].ToString();
            _cfgMediaPrediction.Add(p);
        }
    }

    public string GetMediaName(int randomSeed)
    {
        System.Random r = new System.Random(randomSeed);
        int index = r.Next(0, _cfgMediaName.Count);
        return _cfgMediaName[index];
    }

    public CfgMediaPrediction GetMediaPrediction(int type, int randomSeed)
    {
        System.Random r = new System.Random(randomSeed);
        List<CfgMediaPrediction> result = new List<CfgMediaPrediction>();
        for (int i = 0; i < _cfgMediaPrediction.Count; i++)
        {
            if(_cfgMediaPrediction[i].type == type)
            {
                result.Add(_cfgMediaPrediction[i]);
            }
        }
        int index = r.Next(0, result.Count);
        return result[index];
    }

    #endregion

    #region FPS Tactic
    public class CfgFPSTactic :EMData
    {
        public int id;
        public string name;
        public string description;
        public int tempo;
    }

    protected Dictionary<int, CfgFPSTactic> _cfgFPSTactic;

    void LoadFPSTacticCfg()
    {
        _cfgFPSTactic = new Dictionary<int, CfgFPSTactic>();
        LuaManager.Instance.DoFile("CfgFpsTactic.lua");
        LuaTable table = LuaManager.Instance.GetTable("CfgFpsTactic");
        LuaDictTable tableDic = table.ToDictTable();
        foreach (var luaValue in tableDic)
        {
            LuaTable valueTable = (LuaTable)luaValue.Value;
            CfgFPSTactic t = new CfgFPSTactic();
            t.LoadCfg(valueTable);
            _cfgFPSTactic.Add(t.id, t);
        }
    }

    public Dictionary<int, CfgFPSTactic> GetAllFPSTactic()
    {
        return _cfgFPSTactic;
    }

    public CfgFPSTactic GetFPSTactic(int tacticid)
    {
        return _cfgFPSTactic[tacticid];
    }

    #endregion

    #region Facility

    public class CfgFacilityData : EMData
    {
        public int level;
        public string[] room;
        public int[] roomLevel;
    }

    public class CfgRoomData : EMData
    {
        public string id;
        public int level;
        public int cost1;
        public int cost2;
        public int cost3;
        public string icon;
        public string name;
        public string description;
    }

    public class CfgRoomFuncData : EMData
    {
        public int level;
        public EMRoomAddType func;
        public float chance;
        public float value;
    }

    public List<CfgFacilityData> _cfgFacilityData;
    public Dictionary<int, Dictionary<int, CfgRoomData>> _cfgRoomData;
    public Dictionary<int, Dictionary<int, CfgRoomFuncData>> _cfgRoomFuncData;

    void LoadFacilityCfg()
    {
        _cfgFacilityData = new List<CfgFacilityData>();

        LuaManager.Instance.DoFile("CfgFacility.lua");

        //facility
        LuaTable CfgFacility = LuaManager.Instance.GetTable("CfgFacility");

        for (int l = 1; l <= CfgFacility.Length; l++)
        {
            LuaTable facilityTable = (LuaTable)CfgFacility[l];
            CfgFacilityData data = new CfgFacilityData();
            data.LoadCfg(facilityTable);
            _cfgFacilityData.Add(data);
        }

        //room
        _cfgRoomData = new Dictionary<int, Dictionary<int, CfgRoomData>>();

        LuaTable CfgFacilityRoom = LuaManager.Instance.GetTable("CfgFacilityRoom");

        for (int roomId = 0; roomId < Enum.GetNames(typeof(EMRoomType)).Length; roomId++)
        {
            string roomName = Enum.GetNames(typeof(EMRoomType))[roomId];
            if (null == CfgFacilityRoom[roomName]) continue;

            LuaTable roomTable = (LuaTable)CfgFacilityRoom[roomName];

            Dictionary<int, CfgRoomData> data = new Dictionary<int, CfgRoomData>();
            for (int roomLevel = 1; roomLevel <= roomTable.Length; roomLevel++)
            {
                LuaTable roomDataTable = (LuaTable)roomTable[roomLevel];
                CfgRoomData roomData = new CfgRoomData();
                roomData.LoadCfg(roomDataTable);
                data.Add(roomLevel, roomData);
            }

            _cfgRoomData.Add(roomId, data);
        }

        //room func
        _cfgRoomFuncData = new Dictionary<int, Dictionary<int, CfgRoomFuncData>>();
        ///CfgTrainingRoom
        LuaTable cfgTrainingRoom = LuaManager.Instance.GetTable("CfgTrainingRoom");
        Dictionary<int, CfgRoomFuncData> trainingRoom = new Dictionary<int, CfgRoomFuncData>();
        for(int i = 1; i <= cfgTrainingRoom.Length; i ++)
        {
            CfgRoomFuncData data = new CfgRoomFuncData();
            data.LoadCfg((LuaTable)cfgTrainingRoom[i]);
            trainingRoom.Add(i, data);
        }
        _cfgRoomFuncData.Add((int)EMRoomType.TrainingRoom, trainingRoom);

        ///CfgBedRoom
        LuaTable cfgBedRoom = LuaManager.Instance.GetTable("CfgBedRoom");
        Dictionary<int, CfgRoomFuncData> bedRoom = new Dictionary<int, CfgRoomFuncData>();
        for (int i = 1; i <= cfgBedRoom.Length; i++)
        {
            CfgRoomFuncData data = new CfgRoomFuncData();
            data.LoadCfg((LuaTable)cfgBedRoom[i]);
            bedRoom.Add(i, data);
        }
        _cfgRoomFuncData.Add((int)EMRoomType.BedRoom, bedRoom);

        ///CfgEntertainmentRoom
        LuaTable cfgEntertainmentRoom = LuaManager.Instance.GetTable("CfgEntertainmentRoom");
        Dictionary<int, CfgRoomFuncData> entertainmentRoom = new Dictionary<int, CfgRoomFuncData>();
        for (int i = 1; i <= cfgEntertainmentRoom.Length; i++)
        {
            CfgRoomFuncData data = new CfgRoomFuncData();
            data.LoadCfg((LuaTable)cfgEntertainmentRoom[i]);
            entertainmentRoom.Add(i, data);
        }
        _cfgRoomFuncData.Add((int)EMRoomType.EntertainmentRoom, entertainmentRoom);

        ///CfgPeripheralProducts
        LuaDictTable cfgPeripheralProducts = LuaManager.Instance.GetTable("CfgPeripheralProducts").ToDictTable();
        Dictionary<int, CfgRoomFuncData> peripheralProducts = new Dictionary<int, CfgRoomFuncData>();
        foreach (var p in cfgPeripheralProducts)
        {
            CfgRoomFuncData data = new CfgRoomFuncData();
            data.LoadCfg((LuaTable)p.Value);
            peripheralProducts.Add(Convert.ToInt32(p.Key.ToString()), data);
        }
        _cfgRoomFuncData.Add((int)EMRoomType.PeripheralProducts, peripheralProducts);


        ///CfgGym
        LuaTable cfgGym = LuaManager.Instance.GetTable("CfgGym");
        Dictionary<int, CfgRoomFuncData> gym = new Dictionary<int, CfgRoomFuncData>();
        for (int i = 1; i <= cfgGym.Length; i++)
        {
            CfgRoomFuncData data = new CfgRoomFuncData();
            data.LoadCfg((LuaTable)cfgGym[i]);
            gym.Add(i, data);
        }
        _cfgRoomFuncData.Add((int)EMRoomType.Gym, gym);

        ///CfgDiningRoom
        LuaTable cfgDiningRoom = LuaManager.Instance.GetTable("CfgDiningRoom");
        Dictionary<int, CfgRoomFuncData> diningRoom = new Dictionary<int, CfgRoomFuncData>();
        for (int i = 1; i <= cfgDiningRoom.Length; i++)
        {
            CfgRoomFuncData data = new CfgRoomFuncData();
            data.LoadCfg((LuaTable)cfgDiningRoom[i]);
            diningRoom.Add(i, data);
        }
        _cfgRoomFuncData.Add((int)EMRoomType.DiningRoom, diningRoom);

        ///CfgHealthCenter
        LuaTable cfgHealthCenter = LuaManager.Instance.GetTable("CfgHealthCenter");
        Dictionary<int, CfgRoomFuncData> healthCenter = new Dictionary<int, CfgRoomFuncData>();
        for (int i = 1; i <= cfgHealthCenter.Length; i++)
        {
            CfgRoomFuncData data = new CfgRoomFuncData();
            data.LoadCfg((LuaTable)cfgHealthCenter[i]);
            healthCenter.Add(i, data);
        }
        _cfgRoomFuncData.Add((int)EMRoomType.HealthCenter, healthCenter);
    }

    public bool GetRoomIsAvailable(int roomId)
    {
        for (int i = 0; i < _cfgFacilityData[GameManager.Instance._game._facilityLevel - 1].room.Length; i++)
        {
            if((int)Enum.Parse(typeof(EMRoomType), _cfgFacilityData[GameManager.Instance._game._facilityLevel - 1].room[i]) == roomId)
            {
                return true;
            }
        }

        return false;
    }

    public int GetLevelWhereRoomAvailable(int roomId)
    {
        int level = -1;
        for (int i = 0; i < _cfgFacilityData.Count; i++)
        {
            for(int j = 0; j < _cfgFacilityData[i].room.Length; j ++)
            {
                if((int)Enum.Parse(typeof(EMRoomType), _cfgFacilityData[i].room[j]) == roomId)
                {
                    level = i + 1;
                    return level;
                }
            }
        }

        return level;
    }

    public bool CanHomeLevelUp()
    {
        if (GameManager.Instance._debugMode)
            return true;

        if (GameManager.Instance._game._facilityLevel >= _cfgFacilityData.Count)
            return false;


        for (int i = 0; i < _cfgFacilityData[GameManager.Instance._game._facilityLevel - 1].room.Length; i++)
        {
            if (GameManager.Instance._game.GetRoomLevel((EMRoomType)Enum.Parse(typeof(EMRoomType), _cfgFacilityData[GameManager.Instance._game._facilityLevel - 1].room[i])) <= 0)
                return false;
        }



        return true;
    }

    public CfgRoomData GetFacilityRoomData(int roomId, int level)
    {
        return _cfgRoomData[roomId][level];
    }

    public CfgRoomFuncData GetFacilityRoomFuncData(int roomId, int level)
    {
        if (!_cfgRoomFuncData.ContainsKey(roomId) || !_cfgRoomFuncData[roomId].ContainsKey(level))
            return null;
        return _cfgRoomFuncData[roomId][level];
    }

    #endregion

    #region Nation Region Division

    public class CfgNationData
    {
        public EMNation nation;
        public string continent;

        public string continentName
        {
            get
            {
                return Language.Instance.GetText("STRINGS.CONFIG.CONTINENT." + continent.ToUpper());
            }
        }

        public string name
        {
            get
            {
                return Language.Instance.GetText("STRINGS.CONFIG.NATION." + nation.ToString().ToUpper());
            }
        }
        public string region;
        public EMDivision divisionMoba;
        public EMDivision divisionFps;
    }

    protected Dictionary<EMDivision, List<EMNation>> _divisionToNationFps;
    protected Dictionary<EMDivision, List<EMNation>> _divisionToNationMoba;
    protected Dictionary<EMNation, EMDivision> _nationToDivisionFps;
    protected Dictionary<EMNation, EMDivision> _nationToDivisionMoba;
    public Dictionary<EMNation, CfgNationData> _nationData;

    protected List<CfgNationData> _nationDataList;

    public List<EMNation> _nations
    {
        get
        {
            List<EMNation> nations = new List<EMNation>();
            _nationDataList.Sort((x, y) => x.name.CompareTo(y.name));

            for (int i = 0; i < _nationDataList.Count; i++)
            {
                if (_nationDataList[i].nation != EMNation.HKG && _nationDataList[i].nation != EMNation.TPE)
                    nations.Add(_nationDataList[i].nation);
            }

            return nations;
        }
    }

    public List<string> _continents;

    void LoadNationCfg()
    {
        LuaManager.Instance.DoFile("CfgNation.lua");

        LuaTable continent = LuaManager.Instance.GetTable("CfgContinent");
        _continents = new List<string>();
        for (int i = 0; i < continent.Length; i++)
        {
            _continents.Add((continent[i + 1] as LuaTable)["name"].ToString());
        }
        _continents.Sort();


        _divisionToNationFps = new Dictionary<EMDivision, List<EMNation>>();
        _divisionToNationMoba = new Dictionary<EMDivision, List<EMNation>>();
        _nationToDivisionFps = new Dictionary<EMNation, EMDivision>();
        _nationToDivisionMoba = new Dictionary<EMNation, EMDivision>();
        _nationData = new Dictionary<EMNation, CfgNationData>();
        _nationDataList = new List<CfgNationData>();

        LuaTable nationTable = LuaManager.Instance.GetTable("CfgNation");
        foreach (var v in nationTable.ToDictTable())
        {
            EMDivision fpsDivision = (EMDivision)Enum.Parse(typeof(EMDivision), (v.Value as LuaTable)["divisionFps"].ToString());
            EMDivision mobaDivision = (EMDivision)Enum.Parse(typeof(EMDivision), (v.Value as LuaTable)["divisionMoba"].ToString());
            EMNation nation = (EMNation)Enum.Parse(typeof(EMNation), (v.Value as LuaTable)["nation"].ToString());

            if (!_divisionToNationFps.ContainsKey(fpsDivision))
            {
                _divisionToNationFps.Add(fpsDivision, new List<EMNation>());
            }

            if (!_divisionToNationMoba.ContainsKey(mobaDivision))
            {
                _divisionToNationMoba.Add(mobaDivision, new List<EMNation>());
            }

            _divisionToNationFps[fpsDivision].Add(nation);
            _divisionToNationMoba[mobaDivision].Add(nation);

            _nationToDivisionFps.Add(nation, fpsDivision);
            _nationToDivisionMoba.Add(nation, mobaDivision);

            CfgNationData data = new CfgNationData();
            data.nation = nation;
            data.continent = (v.Value as LuaTable)["continent"].ToString();
            //data.name = (v.Value as LuaTable)["name"].ToString();
            data.divisionFps = fpsDivision;
            data.divisionMoba = mobaDivision;
            data.region = (v.Value as LuaTable)["region"].ToString();
            _nationData.Add(nation, data);
            _nationDataList.Add(data);
        }

        continent.Dispose(true);
    }

    public string[] GetRegions(EMNation nation)
    {
        string str = _nationData[nation].region;
        return str.Split(',');
    }

    public List<EMNation> GetNations(EMGameType gameTpye, EMDivision division)
    {
        if (gameTpye == EMGameType.FPS)
        {
            if(_divisionToNationFps.ContainsKey(division))
            return _divisionToNationFps[division];
        }
        else if (gameTpye == EMGameType.MOBA)
        {
            if (_divisionToNationMoba.ContainsKey(division))
            return _divisionToNationMoba[division];
        }

        Utility.LogError(gameTpye.ToString() + "no this division " + division.ToString());
        return null;
    }

    public EMDivision GetDivision(EMGameType gameType, EMNation nation)
    {
        if (gameType == EMGameType.FPS)
        {
            return _nationToDivisionFps[nation];
        }
        else
        {
            return _nationToDivisionMoba[nation];
        }
    }

    public CfgNationData GetNationData(EMNation nation)
    {
        return _nationData[nation];
    }

    public CfgNationData GetNationData(string nation)
    {
        EMNation n = (EMNation)Enum.Parse(typeof(EMNation), nation);
        if (_nationData.ContainsKey(n))
            return _nationData[n];

        Utility.LogError(nation + "is not exist.");
        return null;
    }

    public List<CfgNationData> GetContinentNations(string continent)
    {
        List<CfgNationData> nations = new List<CfgNationData>();
        for (int i = 0; i < _nationDataList.Count; i++)
        {
            if (_nationDataList[i].continent == continent)
            {
                if(_nationDataList[i].nation != EMNation.TPE && _nationDataList[i].nation != EMNation.HKG)
                    nations.Add(_nationDataList[i]);
            }
        }
        return nations.OrderBy(n => n.name).ToList() ;
    }

    public List<string> GetNationRegions(EMNation nationName)
    {
        string rStr = _nationData[nationName].region;
        string[] regionStrs = rStr.Split(',');
        List<string> rs = new List<string>();
        for (int i = 0; i < regionStrs.Length; i++)
        {
            rs.Add(regionStrs[i].Trim());
        }
        rs.Sort();
        return rs;
    }

    #endregion

    #region Training Plan

    public class CfgTrainingData : EMData
    {
        public int id;
        public string icon;
        public string name;
        public string name_position;
        public int name_level;
        public string name_type;
        public string name_buffer;

        public string description;
        public int[] mainFocus;
        public int[] minorFocus;
        public float a1;
        public float a2;
        public float a3;
        public float a4;
        public float a5;
        public float a6;
        public float a7;
        public float a8;
        public float a9;
        public float a10;
        public float a11;
        public float a12;
        public int enduranceCost;
        public int expCost;
        public int[] age;
        public float ageEffect;
        public string[] position;
        public int days;
        public float[] effects;
        public float[] factor;

        public string GetName()
        {
            string name = "";
            if(Enum.IsDefined(typeof(EMGamePositionFPS), name_position))
            {
                name += Language.Instance.GetText("STRINGS.CONFIG.POSITION_FPS." + name_position.ToUpper());
            }
            else if (Enum.IsDefined(typeof(EMGamePositionMoba), name_position))
            {
                name += Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + name_position.ToUpper());
            }

            string level = Language.Instance.GetText("STRINGS.CONFIG.TRAINING.LEVEL");
            name += string.Format(level, name_level.ToString());

            name += "-";
            name += Language.Instance.GetText("STRINGS.CONFIG.TRAINING.TYPE_" + name_type.ToUpper());

            if (name_buffer != "")
            {
                name += "(";
                name += Language.Instance.GetText("STRINGS.CONFIG.TRAINING.BUFFER_" + name_buffer.ToUpper());
                name += ")";
            }
            return name;
        }
    }

    public class CfgTrainingRecoverData : EMData
    {
        public int level;
        public float recoverBodyPerDay;
        public float recoverMentalPerDay;
    }

    public class CfgAITeamTraining : EMData
    {
        public int level;
        public int mobaTrain;
        public int fpsTrain;
    }

    public class CfgTopHighAbility : EMData
    {
        public int threeMax;
        public float num;
    }

    protected Dictionary<int, CfgTrainingData> _trainingData;
    protected List<CfgTrainingRecoverData> _trainingRecoverData;
    public List<int> _trainingCoefAge;
    public List<float> _trainingCoef;
    public List<CfgAITeamTraining> _trainingAIteamData;
    private Dictionary<int, CfgTopHighAbility> _topHighData;

    void LoadTrainingCfg()
    {
        LuaManager.Instance.DoFile("CfgTraining.lua"); 
        LuaTable trainings = LuaManager.Instance.GetTable("CfgTraining");

        _trainingData = new Dictionary<int, CfgTrainingData>();
        foreach (var v in trainings.ToDictTable())
        {
            LuaTable plan = v.Value as LuaTable;
            int id = Convert.ToInt32(plan["id"].ToString());

            CfgTrainingData data = new CfgTrainingData();
            data.LoadCfg(plan);
            data.factor = new float[5];
            data.factor[0] = data.a1;
            data.factor[1] = data.a2;
            data.factor[2] = data.a3;
            data.factor[3] = data.a4;
            data.factor[4] = data.a5;
            _trainingData.Add(id, data);
        }

        LuaTable table = LuaManager.Instance.GetTable("CfgTrainingRecover");
        _trainingRecoverData = new List<CfgTrainingRecoverData>();
        for (int i = 1; i <= table.Length; i++)
        {
            LuaTable recoverTable = table[i] as LuaTable;
            CfgTrainingRecoverData data = new CfgTrainingRecoverData();
            data.LoadCfg(recoverTable);
            _trainingRecoverData.Add(data);
        }

        LuaDictTable ageTable = LuaManager.Instance.GetTable("CfgTrainingAgeEffect").ToDictTable();
        _trainingCoefAge = new List<int>();
        _trainingCoef = new List<float>();
        foreach (var item in ageTable)
        {
            _trainingCoefAge.Add(Convert.ToInt32(item.Key));
            _trainingCoef.Add((float)Convert.ToDouble(((LuaTable)item.Value)["trainingEffect"]));
        }
        _trainingCoefAge.Sort((left, riget) => (left.CompareTo(riget)));
        _trainingCoef.Sort((left, riget) => (riget.CompareTo(left)));

        LuaTable AItable = LuaManager.Instance.GetTable("CfgAITeamTraining");
        _trainingAIteamData = new List<CfgAITeamTraining>();
        for (int i = 1; i <=AItable.Length; i++)
        {
            LuaTable recoverTable = AItable[i] as LuaTable;
            CfgAITeamTraining data = new CfgAITeamTraining();
            data.LoadCfg(recoverTable);
            _trainingAIteamData.Add(data);
        }

        LuaTable topTable = LuaManager.Instance.GetTable("CfgTopHighAbility");
        _topHighData = new Dictionary<int, CfgTopHighAbility>();
        foreach (var value in topTable.ToDictTable())
        {
            LuaTable plan = value.Value as LuaTable;
            int id = Convert.ToInt32(plan["threeMax"].ToString());

            CfgTopHighAbility data = new CfgTopHighAbility();
            data.LoadCfg(plan);
            _topHighData.Add(id, data);
        }
    }

    public CfgTrainingRecoverData GetTrainingRecoverData(int level)
    {
        return _trainingRecoverData[level-1];
    }
    public CfgAITeamTraining GetAITrainingPlan(int level)
    {
        level -= 1;
        if (level >= 0 && level < _trainingAIteamData.Count)
            return _trainingAIteamData[level];
        return null;
    }

    public List<CfgTrainingData> GetAllTrainingPlan(EMGameType gameType)
    {
        List<CfgTrainingData> p = new List<CfgTrainingData>();

        foreach (var plan in _trainingData)
        {
                if (gameType == EMGameType.FPS && plan.Value.id < 10000)
                    p.Add(plan.Value);
                else if (gameType == EMGameType.MOBA && plan.Value.id > 10000)
                    p.Add(plan.Value);
            }

        p.Sort((x, y) => x.id.CompareTo(y.id));

        return p;
    }

    public CfgTrainingData GetTrainingPlanData(int planId)
    {
        if(_trainingData.ContainsKey(planId))
            return _trainingData[planId];

        Utility.LogError("TrainingPlan no id: " + planId.ToString());
            return _trainingData[10011];
    }

    public Dictionary<int, CfgTopHighAbility> GetThreeTopAbility()
    {
        if (_topHighData.Count > 0)
        {
            return _topHighData;
        }
        return null;
    }

    #endregion

    #region Peripheral Product 周边产品代言

    public class CfgPeripheralProduct : EMData
    {
        public int id;
        public string icon;
        public string name;
        public int level;
        public int type;
        public int productType;
        public EMPeripheralCostType costType;
        public int claimID;
        public float costValue;
        public float costCredit;
        public int paybackId;
        public int paybackDay;
        public int paybackTimes;
        public int backMoney;
    }

    public class CfgPayback : EMData
    {
        public int id;
        public int[] value;
        public string name;
        public float sliderP;
    }

    public class CfgFollowerDislike : EMData
    {
        public int id;
        public float[] value;
        public string name;
        public float sliderP;
    }

    public class CfgPsychologicalConsumption : EMData
    {
        public int id;
        public float[] value;
        public string name;
        public float sliderP;
    }

    public class CfgContractWeight : EMData
    {
        public int ClubBuildLevel;
        public int[] PayBackLevel;
        public int[] ContractWeitht;
    }

    protected Dictionary<int, CfgPeripheralProduct> _peripheralProduct;
    protected Dictionary<int, CfgPayback> _payback;
    protected Dictionary<int, CfgFollowerDislike> _followerDislike;
    protected Dictionary<int, CfgPsychologicalConsumption> _psychologicalConsumption;

    public Dictionary<int, CfgPeripheralProduct> PeripheralProduct
    {
        get
        {
            return _peripheralProduct;
        }
    }

    void LoadPeripheralProductCfg()
    {
        LuaManager.Instance.DoFile("CfgPeripheralProduct.lua");

        LuaTable luaTable = LuaManager.Instance.GetTable("CfgPeripheralProduct");
        _peripheralProduct = new Dictionary<int, CfgPeripheralProduct>();
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;
            int id = Convert.ToInt32(valueTable["id"].ToString());

            CfgPeripheralProduct data = new CfgPeripheralProduct();
            data.LoadCfg(valueTable);
            _peripheralProduct.Add(id, data);
        }

        _payback = new Dictionary<int, CfgPayback>();
        luaTable = LuaManager.Instance.GetTable("CfgPayback");
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;
            int id = Convert.ToInt32(valueTable["id"].ToString());

            CfgPayback data = new CfgPayback();
            data.LoadCfg(valueTable);
            _payback.Add(id, data);
        }

        _followerDislike = new Dictionary<int, CfgFollowerDislike>();
        luaTable = LuaManager.Instance.GetTable("CfgFollowerDislike");
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;
            int id = Convert.ToInt32(valueTable["id"].ToString());

            CfgFollowerDislike data = new CfgFollowerDislike();
            data.LoadCfg(valueTable);
            _followerDislike.Add(id, data);
        }

        _psychologicalConsumption = new Dictionary<int, CfgPsychologicalConsumption>();
        luaTable = LuaManager.Instance.GetTable("CfgPsychologicalConsumption");
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;
            int id = Convert.ToInt32(valueTable["id"].ToString());

            CfgPsychologicalConsumption data = new CfgPsychologicalConsumption();
            data.LoadCfg(valueTable);
            _psychologicalConsumption.Add(id, data);
        }
    }

    //public void ClearCfgPeripheralProductMember()
    //{
    //    foreach(var item in _peripheralProduct)
    //    {
    //        item.Value.selectMember = 0;
    //    }
    //}

    public CfgPeripheralProduct GetPeripheralProduct(int id)
    {
        return _peripheralProduct[id];
    }

    //public List<CfgPeripheralProduct> GetPeripheralProductByRoomLevel(int level)
    //{
    //    List<CfgPeripheralProduct> result = new List<CfgPeripheralProduct>();

    //    foreach (var item in _peripheralProduct)
    //    {
    //        if (item.Value.peripheralRoomLevel <= level)
    //        {
    //            result.Add(item.Value);
    //        }
    //    }

    //    return result;
    //}

    public CfgPayback GetPayback(int id)
    {
        return _payback[id];
    }

    public string GetPaybackName(int value)
    {
        foreach (var p in _payback)
        {
            if (value >= p.Value.value[0] && value <= p.Value.value[p.Value.value.Length - 1])
            {
                return p.Value.name;
            }
        }

        return "CfgPeripheralProduct Error";
    }

    public float GetPaybacSlider(int value)
    {
        foreach (var p in _payback)
        {
            if (value >= p.Value.value[0] && value <= p.Value.value[p.Value.value.Length - 1])
            {
                return p.Value.sliderP;
            }
        }
        return 0;
    }

    public string GetFollowerDislikeName(float value)
    {
        foreach (var p in _followerDislike)
        {
            if (value >= p.Value.value[0] && value <= p.Value.value[p.Value.value.Length - 1])
            {
                return p.Value.name;
            }
        }

        return "CfgPeripheralProduct Error";
    }

    public float GetFollowerDislikeSlider(float value)
    {
        foreach (var p in _followerDislike)
        {
            if (value >= p.Value.value[0] && value <= p.Value.value[p.Value.value.Length - 1])
            {
                return p.Value.sliderP;
            }
        }
        return 0;
    }

    public string GetPsychologicalConsumptionName(float value)
    {
        foreach (var p in _psychologicalConsumption)
        {
            if (value >= p.Value.value[0] && value <= p.Value.value[p.Value.value.Length - 1])
            {
                return p.Value.name;
            }
        }

        return "CfgPeripheralProduct Error";
    }

    public float GetPsychologicalConsumptionSlider(float value)
    {
        foreach (var p in _psychologicalConsumption)
        {
            if (value >= p.Value.value[0] && value <= p.Value.value[p.Value.value.Length - 1])
            {
                return p.Value.sliderP;
            }
        }

        return 0;
    }

    #endregion

    #region Sponsor

    public class CfgSponsor : EMData
    {
        public int id;
        public string icon;
        public string name;
    }

    public class CfgSponsorContract : EMData
    {
        public int level;
        public int id;
        public float attractive;
        public int sponsorId;
        public int money;
        public int promotionBonus;
        public int seasonCount;
    }

    public class CfgSponsorContractWeight : EMData
    {
        public int competitionLevel;
        public int rankRange;
        public int[] contractLevel;
        public int[] contractWeight;
        public float attractive;
    }

    public class CfgCupSponser : EMData
    {
        public int id;
        public int sponsorId;
        public int level;
        public string icon;
        public string name;
        public EMCupType region;
        public int[] requirment;
        public int[] prize;
        public int time;
    }

    public class CfgCupIntergral : EMData
    {
        public int level;
        public int[] inter;
        public int num1;
        public int num2;
    }

    public class CfgCupSponsorScore : EMData
    {
        public EMCupType cupLevel;
        public int score16;
        public int score8;
        public int score4;
        public int score2;
        public int score1;
        public int mediacount;
        public int[] likearray;
        public int[] hatearray;
    }

    [HideInInspector]
    public float[] sponsorWeight;//玩家选择难度，贫穷，普通，富裕

    protected Dictionary<int, CfgSponsor> _sponsor;
    protected Dictionary<int, List<CfgSponsorContract>> _sponsorContract;
    protected Dictionary<int, List<CfgSponsorContractWeight>> _sponsorContractWeight;
    public Dictionary<int, CfgCupSponser> _cupSponser;
    public Dictionary<int, CfgCupIntergral> _cupIntergral;
    protected List<CfgCupSponsorScore> _cupSponsorScore;

    void LoadSponsorCfg()
    {
        LuaManager.Instance.DoFile("CfgSponsor.lua");

        LuaTable luaTable = LuaManager.Instance.GetTable("CfgSponsor");
        _sponsor = new Dictionary<int, CfgSponsor>();
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;
            int id = Convert.ToInt32(valueTable["id"].ToString());

            CfgSponsor data = new CfgSponsor();
            data.LoadCfg(valueTable);
            _sponsor.Add(id, data);
        }

        luaTable = LuaManager.Instance.GetTable("CfgSponsorWeight");
        sponsorWeight = new float[luaTable.Length];
        for (int i = 1; i <= luaTable.Length; i++)
        {
            LuaTable value = luaTable[i] as LuaTable;
            sponsorWeight[i - 1] = float.Parse(value["weight"].ToString());
        }

        _sponsorContract = new Dictionary<int, List<CfgSponsorContract>>();
        luaTable = LuaManager.Instance.GetTable("CfgSponsorContract");
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;

            List<CfgSponsorContract> contracts = new List<CfgSponsorContract>();
            _sponsorContract.Add(int.Parse(v.Key.ToString()), contracts);

            foreach (var value in valueTable.ToDictTable())
            {
                LuaTable contractTable = value.Value as LuaTable;
                CfgSponsorContract data = new CfgSponsorContract();
                data.LoadCfg(contractTable);
                contracts.Add(data);
            }
        }

        _sponsorContractWeight = new Dictionary<int, List<CfgSponsorContractWeight>>();
        luaTable = LuaManager.Instance.GetTable("CfgSponsorContractWeight");
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;

            List<CfgSponsorContractWeight> weights = new List<CfgSponsorContractWeight>();
            _sponsorContractWeight.Add(int.Parse(v.Key.ToString()), weights);

            foreach (var value in valueTable.ToDictTable())
            {
                LuaTable contractTable = value.Value as LuaTable;
                CfgSponsorContractWeight data = new CfgSponsorContractWeight();
                data.LoadCfg(contractTable);
                weights.Add(data);
            }
        }

        luaTable = LuaManager.Instance.GetTable("CfgCupSponser");
        _cupSponser = new Dictionary<int, CfgCupSponser>();
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;
            int id = Convert.ToInt32(valueTable["id"].ToString());

            CfgCupSponser data = new CfgCupSponser();
            data.LoadCfg(valueTable);
            _cupSponser.Add(id, data);
        }

        luaTable = LuaManager.Instance.GetTable("CfgCupSponsorScore");
        _cupSponsorScore = new List<CfgCupSponsorScore>();
        foreach (var v in luaTable.ToDictTable())
        {
            CfgCupSponsorScore cupScore = new CfgCupSponsorScore();
            cupScore.LoadCfg(v.Value as LuaTable);
            _cupSponsorScore.Add(cupScore);
        }

        luaTable = LuaManager.Instance.GetTable("CfgCupIntergral");
        _cupIntergral = new Dictionary<int, CfgCupIntergral>();
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;
            int id = Convert.ToInt32(valueTable["level"].ToString());

            CfgCupIntergral data = new CfgCupIntergral();
            data.LoadCfg(valueTable);
            _cupIntergral.Add(id, data);
        }
    }

    public CfgSponsorContract GetSponsorContract(int level, int id)
    {
        List<CfgSponsorContract> contracts = _sponsorContract[level];
        foreach (var c in contracts)
        {
            if (c.id == id)
                return c;
        }

        return null;
    }

    public List<CfgSponsorContract> GetSponsorContract(int level)
    {
        return _sponsorContract[level];
    }

    public CfgSponsor GetSponsor(int sponsorId)
    {
        return _sponsor[sponsorId];
    }

    //rankRange 1.前1/3 2.中1/3 3.后1/3
    public CfgSponsorContractWeight GetContractWeight(int competitionLevel, int rankRange)
    {
        return _sponsorContractWeight[competitionLevel][rankRange - 1];
    }

    public int GetCupSponsorScore(EMCupType cupType, int rank)
    {
        foreach (var item in _cupSponsorScore)
        {
            if(item.cupLevel == cupType)
            {
                if(rank < 1)
                {

                }
                else if(rank == 1)
                {
                    return item.score1;
                }
                else if(rank <= 2)
                {
                    return item.score2;
                }
                else if (rank <= 4)
                {
                    return item.score4;
                }
                else if (rank <= 8)
                {
                    return item.score8;
                }
                else if (rank <= 16)
                {
                    return item.score16;
                }
                break;
            }
        }
        return 0;
    }

    public CfgCupSponsorScore GetScoreMedia(EMCupType type)
    {
        foreach (var item in _cupSponsorScore)
        {
            if (item.cupLevel == type)
                return item;
        }
        return null;
    }

    #endregion

    #region Hero

    [Serializable]
    public class CfgChampions : EMData
    {
        public int id;
        public string name;
        public string image;
        public string simImage;
        public int initHP;
        public int addHPLevel;
        public int initATK;
        public int addATKLevel;
        public int[] keyLevels;
        public int[] keyLevelsBufferID;
        public int defenseAbility;
        public int offenseAbility;
        public int playDiffculty;
        public string[] role;
        public int[] roleAbility;
        public string[] strongTerm;
        public string goldNeed;
        public int[] partnerChampions;
        public int[] partnerChampionsBufferID;
        public int[] restraintChampions;
        public int[] restraintChampionsBufferID;
        public List<int> beDebuffChampions;

        public List<int> positionLimit;

        public bool IsPositionLimited
        {
            get
            {
                return null != positionLimit && positionLimit.Count > 0;
            }
        }

        public void DataCheck()
        {
            //if(SteamManager.Initialized)
            {
                if((null == keyLevelsBufferID && null != keyLevels) || (null != keyLevelsBufferID && null != keyLevels && keyLevelsBufferID.Length < keyLevels.Length))
                {
                    GameManager.Instance.ShowModError("Champions", name + "-keyLevelsBufferID");
                }
                else
                {
                    if (null != keyLevelsBufferID)
                    {
                        foreach (var id in keyLevelsBufferID)
                        {
                            if (!LuaManager.Instance._championBuffs.ContainsKey(id))
                            {
                                GameManager.Instance.ShowModError("Champions", name + "-keyLevelsBufferIDNotExist-" + id);
                            }
                        }
                    }
                }

                if (null == strongTerm)
                {
                    GameManager.Instance.ShowModError("Champions", name + "-strongTerm");
                }
                else
                {
                    for (int i = 0; i < this.strongTerm.Length; ++i)
                    {
                        LuaManager.CfgStrongPeriodData spData = LuaManager.Instance._cfgGetStrongPeriodData(this.strongTerm[i]);
                        if (null == spData)
                        {
                            GameManager.Instance.ShowModError("Champions", name + "-strongTerm :" + this.strongTerm[i] + " not existed!");
                            continue;
                        }
                    }
                }

                if ((null == roleAbility && null != role) || (null != roleAbility && null != role && roleAbility.Length < role.Length))
                {
                    GameManager.Instance.ShowModError("Champions", name + "-roleAbility");
                }

                if ((null == partnerChampionsBufferID && null != partnerChampions) || (null != partnerChampionsBufferID && null != partnerChampions && partnerChampionsBufferID.Length < partnerChampions.Length))
                {
                    GameManager.Instance.ShowModError("Champions", name + "-partnerChampionsBufferID");
                }
                else
                {
                    if (null != partnerChampionsBufferID)
                    {
                        foreach (var id in partnerChampionsBufferID)
                        {
                            if (!LuaManager.Instance._championBuffs.ContainsKey(id))
                            {
                                GameManager.Instance.ShowModError("Champions", name + "-partnerChampionsBufferIDNotExist-" + id);
                            }
                        }
                    }
                }

                if ((null == restraintChampionsBufferID && null != restraintChampions) || (null != restraintChampionsBufferID && null != restraintChampions && restraintChampionsBufferID.Length < restraintChampions.Length))
                {
                    GameManager.Instance.ShowModError("Champions", name + "-restraintChampionsBufferID");
                }
                else
                {
                    if (null != restraintChampionsBufferID)
                    {
                        foreach (var id in restraintChampionsBufferID)
                        {
                            if (!LuaManager.Instance._championBuffs.ContainsKey(id))
                            {
                                GameManager.Instance.ShowModError("Champions", name + "-restraintChampionsBufferIDNotExist-" + id);
                            }
                        }
                    }
                }

                if (null != partnerChampions)
                {
                    foreach (var item in partnerChampions)
                    {
                        if(!LuaManager.Instance._champions.ContainsKey(item))
                        {
                            GameManager.Instance.ShowModError("Champions", name + "-Cannot find partnerChampions-" + item);
                        }
                    }

                    for (int i = 0; i < partnerChampions.Length; i++)
                    {
                        for (int j = i+1; j < partnerChampions.Length; j++)
                        {
                            if(partnerChampions[j] == partnerChampions[i])
                            {
                                GameManager.Instance.ShowModError("Champions", name + "-Same key in partnerChampions");
                            }
                        }
                    }
                }

                if (null != restraintChampions)
                {
                    foreach (var item in restraintChampions)
                    {
                        if (!LuaManager.Instance._champions.ContainsKey(item))
                        {
                            GameManager.Instance.ShowModError("Champions", name + "-Cannot find restraintChampions-" + item);
                        }
                    }

                    for (int i = 0; i < restraintChampions.Length; i++)
                    {
                        for (int j = i + 1; j < restraintChampions.Length; j++)
                        {
                            if (restraintChampions[j] == restraintChampions[i])
                            {
                                GameManager.Instance.ShowModError("Champions", name + "-Same key in restraintChampions");
                            }
                        }
                    }
                }
            }
        }
    }

    public class CfgChampionBuffs : EMData
    {
        public int id;
        public float hpBuff;
        public float atkBuff;
    }

    public class CfgStrongPeriodData : EMData
    {
        public string id;
        public int startT;
        public int endT;
        public int buffID;
    }

    public class CfgEquipmentResData:EMData
    {
        public string goldNeed;
        public int goldHave;
        public int buffID;
    }

    public class CfgContentText : EMData
    {
        public string id;
        public string name;
        public string detail;
    }

    public class CfgMobaTactic : EMData
    {
        public int id;
        public string fileName;
        public int playerUse;
        public string localization;
    }

    public class CfgMobaCombatBuff : EMData
    {
        public EMCharacter character;
        public string[] growth;
    }

    public class CfgMobaSkill : EMData
    {
        public int id;
        public string stringID;
        public EMMobaSkillType skillType;
        public string name;
        public string desc;
        public string[] effect1;
        public string[] effect2;
        public string[] effect3;
        public string[] effect4;
        public string[] effect5;

        public Dictionary<int,List<MobaSkillEffect>> effects;
        public Dictionary<int, List<int>> param;

        public override void InitData()
        {
            effects = new Dictionary<int, List<MobaSkillEffect>>();
            param = new Dictionary<int, List<int>>();
            for (int i = 1; i <= 5; i++)
            {
                List<MobaSkillEffect> es = new List<MobaSkillEffect>();
 
                string[] effect = GetEffectStr(i);
                List<int> p = new List<int>();
                if (effect != null)
                {
                    es = MobaSkillEffect.InitEffects(id,effect);
                    foreach (var item in es)
                    {
                        foreach (var num in item.parameter)
                        {
                            float number = 0;
                            if (float.TryParse(num.ToString(), out number))
                            {
                                if (number < 1)
                                    p.Add((int)(number * 100));
                                else
                                    p.Add((int)number);
                            }
                        }
                    }
                }

                effects.Add(i, es);
                param.Add(i, p);
            }
        }

        string[] GetEffectStr(int level)
        {
            if (level < 1)
                level = 1;

            if (level > 5)
                level = 5;

            switch(level)
            {
                case 1:
                    return effect1;
                case 2:
                    return effect2;
                case 3:
                    return effect3;
                case 4:
                    return effect4;
                case 5:
                    return effect5;
            }

            return effect1;
        }

        public List<MobaSkillEffect> GetEffects(int starLevel)
        {
            if (starLevel < 1)
                starLevel = 1;

            if (starLevel > 5)
                starLevel = 5;

            return effects[starLevel];
        }
    }

    public class CfgMobaSkillRestrain : EMData
    {
        public EMMobaSkillType skillType;
        public EMMobaSkillType targetSkillType;
        public string[] effect;

        public List<MobaSkillEffect> restrainEffects;

        public override void InitData()
        {
            restrainEffects = new List<MobaSkillEffect>();
            if (effect != null)
            {
                restrainEffects = MobaSkillEffect.InitEffects(10000,effect);
            }
        }
    }

    public class CfgMobaSkillCost : EMData
    {
        public int level;
        public float common;
        public float specified;
    }

    public class CfgMobaSkillFormula : EMData
    {
        public int id;
        public string[] hero;
        public string[] skill;
        public string product;

        public List<EMCharacter> heroCharacter;
        public int skillValue;

        public override void InitData()
        {
            heroCharacter = new List<EMCharacter>();
            if (null != hero)
            {
                foreach (var item in hero)
                {
                    heroCharacter.Add((EMCharacter)Enum.Parse(typeof(EMCharacter), item));
                }
            }

            if (null != skill)
            {
                foreach (var item in skill)
                {
                    skillValue += (int)((EMMobaUnderstandType)Enum.Parse(typeof(EMMobaUnderstandType), item));
                }
            }
            else
                skill = new string[] { };
        }
    }

    public class CfgMobaSkillMatchingUnderstand : EMData
    {
        public EMCharacter character;
        public List<EMMobaUnderstandType> matchingUnderstand;
    }

    public class CfgMobaSkillMatchOutput : EMData
    {
        public float star;
        public int materialLevel;
        public int[] weight0;
        public int[] weight1;
        public int[] weight2;
        public int[] weight3;
        public int[] weight4;
        public int[] weight5;
        public float hero;
        public int[] heroNum;
        public float skill;
        public int[] skillNum;
        public float other;
        public int[] otherNum;

        public List<List<int>> weight
        {
            get
            {
                List<List<int>> result = new List<List<int>>();
                result.Add(new List<int>(weight0));
                result.Add(new List<int>(weight1));
                result.Add(new List<int>(weight2));
                result.Add(new List<int>(weight3));
                result.Add(new List<int>(weight4));
                result.Add(new List<int>(weight5));
                return result;
            }
        }
    }

    public class CfgMobaUnderstandMatchOutput : EMData
    {
        public int level;
        public int[] baseOutput;
        public int[] winAdd;
        public int[] winAddCommon;
        public int[] starAdd;
    }

    public class CfgMobaBattleOption : EMData
    {
        public int period;
        public MobaEventController.EventType type;
        public int side;
        public string[] option;
        public string[] effect;
    }

    public Dictionary<int, CfgChampions> _champions;
    public Dictionary<int, CfgChampionBuffs> _championBuffs;
    public Dictionary<string, CfgStrongPeriodData> _strongPeriodData;
    protected Dictionary<string, List<CfgEquipmentResData>> _equipmentResData;
    public Dictionary<string, CfgContentText> _contentTextData;
    public Dictionary<string, CfgMobaTactic> _cfgMobaTactic;

    private Dictionary<int, CfgMobaSkill> _cfgMobaSkill;
    public Dictionary<int, CfgMobaSkillCost> _cfgMobaSkillCost;
    private Dictionary<int, CfgMobaSkillFormula> _cfgMobaSkillFormula;
    private Dictionary<EMCharacter, CfgMobaSkillMatchingUnderstand> _cfgMobaSkillMatchingUnderstand;
    public Dictionary<EMMobaSkillType, Dictionary<EMMobaSkillType, CfgMobaSkillRestrain>> _cfgMobaSkillRestrain;
    private List<CfgMobaSkillMatchOutput> _cfgMobaSkillMatchOutput;
    private Dictionary<int, CfgMobaUnderstandMatchOutput> _cfgMobaUnderstandMatchOutput;

    public Dictionary<EMCharacter, CfgMobaCombatBuff> _cfgMobaCombatBuff;
    private List<CfgMobaBattleOption> _cfgMobaBattleOptions;

    public void LoadHeroCfg()
    {
        LuaManager.Instance.DoFile("CfgMOBASimChampions.lua");

        LuaTable luaTable = LuaManager.Instance.GetTable("CfgChampions");
        _champions = new Dictionary<int, CfgChampions>();
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;
            int id = Convert.ToInt32(valueTable["id"].ToString());

            CfgChampions data = new CfgChampions();
            data.LoadCfg(valueTable);
            _champions.Add(id, data);
        }
        luaTable.Dispose(true);

        luaTable = LuaManager.Instance.GetTable("CfgChampionBuffs");
        _championBuffs = new Dictionary<int, CfgChampionBuffs>();
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;
            int id = Convert.ToInt32(valueTable["id"].ToString());

            CfgChampionBuffs data = new CfgChampionBuffs();
            data.LoadCfg(valueTable);
            _championBuffs.Add(id, data);
        }
        luaTable.Dispose(true);

        luaTable = LuaManager.Instance.GetTable("CfgStrongPeriodData");
        _strongPeriodData = new Dictionary<string, CfgStrongPeriodData>();
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;
            string id = valueTable["id"].ToString();

            CfgStrongPeriodData data = new CfgStrongPeriodData();
            data.LoadCfg(valueTable);
            _strongPeriodData.Add(id, data);
        }

        _equipmentResData = new Dictionary<string, List<CfgEquipmentResData>>();
        luaTable = LuaManager.Instance.GetTable("CfgEquipmentResData");
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;

            List<CfgEquipmentResData> weights = new List<CfgEquipmentResData>();
            _equipmentResData.Add(v.Key.ToString(), weights);

            foreach (var value in valueTable.ToDictTable())
            {
                LuaTable contractTable = value.Value as LuaTable;
                CfgEquipmentResData data = new CfgEquipmentResData();
                data.LoadCfg(contractTable);
                weights.Add(data);
            }
        }

        luaTable = LuaManager.Instance.GetTable("CfgContentText");
        _contentTextData = new Dictionary<string, CfgContentText>();
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;
            string id = valueTable["id"].ToString();

            CfgContentText data = new CfgContentText();
            data.LoadCfg(valueTable);
            _contentTextData.Add(id, data);
        }

        AddBeRestraint();
        LoadMobaSkillRestrain();

        luaTable = GetTable("CfgMobaTactics");
        _cfgMobaTactic = new Dictionary<string, CfgMobaTactic>();
        for(int i = 1; i <= luaTable.Length; i ++)
        {
            LuaTable valuetable = luaTable[i] as LuaTable;
            string file = valuetable["fileName"].ToString();

            CfgMobaTactic data = new CfgMobaTactic();
            data.LoadCfg(valuetable);
            _cfgMobaTactic.Add(file, data);
        }

        _cfgMobaSkill = new Dictionary<int, CfgMobaSkill>();
        LuaDictTable dic = GetTable("CfgMobaSkill").ToDictTable();
        foreach (var item in dic)
        {
            CfgMobaSkill cfg = new CfgMobaSkill();
            cfg.LoadCfg(item.Value as LuaTable);
            _cfgMobaSkill.Add(cfg.id, cfg);
        }

        _cfgMobaSkillCost = new Dictionary<int, CfgMobaSkillCost>();
        luaTable = GetTable("CfgMobaSkillCost");
        dic = luaTable.ToDictTable();
        foreach (var item in dic)
        {
            CfgMobaSkillCost cfg = new CfgMobaSkillCost();
            cfg.LoadCfg(item.Value as LuaTable);
            _cfgMobaSkillCost.Add(cfg.level, cfg);
        }
        luaTable.Dispose(true);


        _cfgMobaSkillFormula = new Dictionary<int, CfgMobaSkillFormula>();
        dic = GetTable("CfgMobaSkillFormula").ToDictTable();
        foreach (var item in dic)
        {
            CfgMobaSkillFormula cfg = new CfgMobaSkillFormula();
            cfg.LoadCfg(item.Value as LuaTable);
            _cfgMobaSkillFormula.Add(cfg.id, cfg);
        }

        _cfgMobaSkillMatchingUnderstand = new Dictionary<EMCharacter, CfgMobaSkillMatchingUnderstand>();
        dic = GetTable("CfgMobaSkillMatchingUnderstand").ToDictTable();
        foreach (var item in dic)
        {
            CfgMobaSkillMatchingUnderstand cfg = new CfgMobaSkillMatchingUnderstand();
            cfg.LoadCfg(item.Value as LuaTable);
            cfg.matchingUnderstand = new List<EMMobaUnderstandType>();
            LuaTable matching = (item.Value as LuaTable)["matchingUnderstand"] as LuaTable;
            for (int i = 1; i <= matching.Length; i++)
            {
                try
                {
                    cfg.matchingUnderstand.Add((EMMobaUnderstandType)Enum.Parse(typeof(EMMobaUnderstandType), matching[i].ToString()));
                }
                catch (Exception e)
                {
                    continue;
                }
            }
            _cfgMobaSkillMatchingUnderstand.Add(cfg.character, cfg);
        }

        _cfgMobaSkillMatchOutput = new List<CfgMobaSkillMatchOutput>();
        luaTable = GetTable("CfgMobaSkillMatchOutput");
        for (int i = 1; i <= luaTable.Length; i++)
        {
            LuaTable valuetable = luaTable[i] as LuaTable;
            CfgMobaSkillMatchOutput data = new CfgMobaSkillMatchOutput();
            data.LoadCfg(valuetable);
            _cfgMobaSkillMatchOutput.Add(data);
        }

        _cfgMobaCombatBuff = new Dictionary<EMCharacter, CfgMobaCombatBuff>();
        dic = GetTable("CfgCharacterCombatBuff").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable valuetable = item.Value as LuaTable;
            CfgMobaCombatBuff data = new CfgMobaCombatBuff();
            data.LoadCfg(valuetable);
            _cfgMobaCombatBuff.Add(data.character, data);
        }

        _cfgMobaUnderstandMatchOutput = new Dictionary<int, CfgMobaUnderstandMatchOutput>();
        dic = GetTable("CfgMobaUnderstandMatchOutput").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable valuetable = item.Value as LuaTable;
            CfgMobaUnderstandMatchOutput data = new CfgMobaUnderstandMatchOutput();
            data.LoadCfg(valuetable);
            _cfgMobaUnderstandMatchOutput.Add(data.level, data);
        }

        _cfgMobaBattleOptions = new List<CfgMobaBattleOption>();
        dic = GetTable("CfgMobaBattleOption").ToDictTable();
        foreach (var item in dic)
        {
            CfgMobaBattleOption cfg = new CfgMobaBattleOption();
            cfg.LoadCfg(item.Value as LuaTable);
            _cfgMobaBattleOptions.Add(cfg);
        }
    }

    public void CheckChampionData()
    {
        foreach (var champ in _champions)
        {
            champ.Value.DataCheck();
        }
    }

    void LoadMobaSkillRestrain()
    {
        _cfgMobaSkillRestrain = new Dictionary<EMMobaSkillType, Dictionary<EMMobaSkillType, CfgMobaSkillRestrain>>();

        LuaTable luaTable = LuaManager.Instance.GetTable("CfgMobaSkillRestrain");
        foreach (var v in luaTable.ToDictTable())
        {
            EMMobaSkillType skill = (EMMobaSkillType)Enum.Parse(typeof(EMMobaSkillType), v.Key.ToString());

            Dictionary<EMMobaSkillType, CfgMobaSkillRestrain> res = new Dictionary<EMMobaSkillType, CfgMobaSkillRestrain>();

            LuaTable targetSkillTables = v.Value as LuaTable;
            foreach (var targetSkill in targetSkillTables.ToDictTable())
            {
                EMMobaSkillType targetSkillType = (EMMobaSkillType)Enum.Parse(typeof(EMMobaSkillType), targetSkill.Key.ToString());

                LuaTable targetSkillTable = targetSkill.Value as LuaTable;
                CfgMobaSkillRestrain data = new CfgMobaSkillRestrain();
                data.LoadCfg(targetSkillTable);
                res.Add(targetSkillType, data);
            }

            _cfgMobaSkillRestrain.Add(skill, res);


        }
    }

    public void AddBeRestraint()
    {
        foreach (var item in _champions)
        {
            CfgChampions Data = item.Value;
            if (Data.restraintChampions != null)
            {
                for (int i = 0; i < Data.restraintChampions.Length; i++)
                {
                    CfgChampions sideData = _cfgGetHeroData(Data.restraintChampions[i]);
                    if (sideData.beDebuffChampions == null)
                        sideData.beDebuffChampions = new List<int>();
                    sideData.beDebuffChampions.Add(item.Key);
                }
            }
            
        }
    }

    public CfgChampions _cfgGetHeroData(int id)
    {
        if (_champions.ContainsKey(id))
        {
            return _champions[id];
        }

        foreach (var item in _champions)
        {
            return item.Value;
        }

        return null;
    }

    public List<int> GetHeroByCharacter(EMCharacter character)
    {
        List<int> result = new List<int>();
        if (character == EMCharacter.NONE)
        {
            foreach (var item in _champions)
            {
                result.Add(item.Key);
            }
        }
        else
        {
            string str = character.ToString();
            foreach (var item in _champions)
            {
                foreach (var c in item.Value.role)
                {
                    if (c.Equals(str))
                    {
                        result.Add(item.Key);
                        break;
                    }
                }
            }
        }

        return result;
    }

    public List<int> GetHeroDistributionValue(int hero)
    {
        List<int> value = new List<int>();
        foreach (var item in Enum.GetValues(typeof(EMGameMobaWarChessPosition)))
        {
            value.Add(0);
        }

        CfgChampions cfgHero = _cfgGetHeroData(hero);
        for (int i = 0; i < cfgHero.role.Length; i++)
        {
            switch(cfgHero.role[i])
            {
                case "Assassin":
                    value[(int)EMGameMobaWarChessPosition.Strike] += cfgHero.roleAbility[i];
                    break;
                case "Fighters":
                    value[(int)EMGameMobaWarChessPosition.Disturb] += cfgHero.roleAbility[i];
                    break;
                case "Master":
                    value[(int)EMGameMobaWarChessPosition.Back] += cfgHero.roleAbility[i];
                    break;
                case "Shooter":
                    value[(int)EMGameMobaWarChessPosition.Back] += cfgHero.roleAbility[i];
                    break;
                case "Support":
                    value[(int)EMGameMobaWarChessPosition.Support] += cfgHero.roleAbility[i];
                    break;
                case "Tank":
                    value[(int)EMGameMobaWarChessPosition.Front] += cfgHero.roleAbility[i];
                    break;
            }
        }

        return value;
    }

    public CfgChampionBuffs _cfgGetHeroBuffsData(int id)
    {
        if (_championBuffs.ContainsKey(id))
        {
            return _championBuffs[id];
        }
        DebugManager.DebugError("CfgChampionBuffs null! id: " + id);
        return null;
    }

    public CfgStrongPeriodData _cfgGetStrongPeriodData(string id)
    {
        if (_strongPeriodData.ContainsKey(id))
        {
            return _strongPeriodData[id];
        }
        //DebugManager.DebugError("CfgStrongPeriodData null! id: " + id);
        return null;
    }

    public List<CfgEquipmentResData> _cfgGetEquipmentResDataList(string id)
    {
        if (_equipmentResData.ContainsKey(id))
        {
            return _equipmentResData[id];
        }

        DebugManager.DebugError("List<CfgEquipmentResData> null! id: " + id);
        return null;
    }

    public CfgEquipmentResData _cfgGetEquipmentResData(string id, int goldHave)
    {
        CfgEquipmentResData result = null;
        if (false == _equipmentResData.ContainsKey(id))
        {
            DebugManager.DebugError("List<CfgEquipmentResData> null! id: " + id);
            return null;
        }
        List<CfgEquipmentResData> list = _equipmentResData[id];
        list.Sort((x, y) => x.goldHave.CompareTo(y.goldHave));
        foreach (var c in list)
        {
            if (goldHave > c.goldHave)
            {
                result = c;
            }
            else
            {
                return result;
            }
        }

        return result;
    }

    public CfgMobaSkill GetCfgMobaSkill(int id)
    {
        CfgMobaSkill result = null;
        if(!_cfgMobaSkill.TryGetValue(id, out result))
        {
            //Utility.LogError("Cann't find CfgMobaSkill id : " + id);
        }
        return result;
    }

    public CfgMobaSkill GetCfgMobaSkill(string stringID)
    {
        CfgMobaSkill result = null;
        foreach (var item in _cfgMobaSkill)
        {
            if(item.Value.stringID.Equals(stringID))
            {
                result = item.Value;
                break;
            }
        }

        if(null == result)
            Utility.LogError("Cann't find CfgMobaSkill stringID : " + stringID);

        return result;
    }

    public float GetMobaSkillCost(int star, int hero)
    {
        CfgMobaSkillCost cost = null;
        if(_cfgMobaSkillCost.TryGetValue(star, out cost))
        {
            if(hero > 0)
            {
                return cost.specified;
            }
            else
            {
                return cost.common;
            }
        }

        Utility.LogError("Cann't find moba skill cost !!! skill star : " + star);
        return 0;
    }

    /// <summary>
    /// 根据英雄定位获取对应可用技巧
    /// </summary>
    /// <param name="character"></param>
    /// <returns></returns>
    public List<EMMobaSkillType> GetMobaSkillTypeByHeroCharacter(string character)
    {
        List<EMMobaSkillType> result = new List<EMMobaSkillType>();
        switch (character)
        {
            case "Assassin":
                result.Add(EMMobaSkillType.Dart);
                break;
            case "Master":
                result.Add(EMMobaSkillType.Dart);
                result.Add(EMMobaSkillType.RemotePoke);
                break;
            case "Fighters":
                result.Add(EMMobaSkillType.MeleeAttack);
                break;
            case "Shooter":
                result.Add(EMMobaSkillType.RemotePoke);
                break;
            case "Tank":
                result.Add(EMMobaSkillType.MeleeAttack);
                break;
            case "Support":
                result.Add(EMMobaSkillType.Protect);
                break;
        }

        return result;
    }

    /// <summary>
    /// 根据技巧类型获取对应英雄定位
    /// </summary>
    /// <param name="character"></param>
    /// <returns></returns>
    public List<EMCharacter> GetHeroCharacterBySkillType(EMMobaSkillType skillType)
    {
        List<EMCharacter> result = new List<EMCharacter>();

        switch(skillType)
        {
            case EMMobaSkillType.Dart:
                result.Add(EMCharacter.Assassin);
                result.Add(EMCharacter.Master);
                break;
            case EMMobaSkillType.MeleeAttack:
                result.Add(EMCharacter.Fighters);
                result.Add(EMCharacter.Tank);
                break;
            case EMMobaSkillType.Protect:
                result.Add(EMCharacter.Support);
                break;
            case EMMobaSkillType.RemotePoke:
                result.Add(EMCharacter.Shooter);
                result.Add(EMCharacter.Master);
                break;
            default:
                result.Add(EMCharacter.Assassin);
                result.Add(EMCharacter.Fighters);
                result.Add(EMCharacter.Master);
                result.Add(EMCharacter.Shooter);
                result.Add(EMCharacter.Support);
                result.Add(EMCharacter.Tank);
                break;
        }

        return result;
    }

    /// <summary>
    /// 根据英雄定位获取其对应的理解
    /// </summary>
    /// <param name="character"></param>
    /// <returns></returns>
    public List<EMMobaUnderstandType> GetMobaUnderstandTypeByHeroCharacter(string character)
    {
        List<EMMobaUnderstandType> result = new List<EMMobaUnderstandType>();

        switch(character)
        {
            case "Assassin":
                result.Add(EMMobaUnderstandType.MeleeBurst);
                break;
            case "Master":
                result.Add(EMMobaUnderstandType.MeleeBurst);
                result.Add(EMMobaUnderstandType.RemotePoke);
                break;
            case "Fighters":
                result.Add(EMMobaUnderstandType.MeleeContinuous);
                break;
            case "Shooter":
                result.Add(EMMobaUnderstandType.RemotePoke);
                break;
            case "Tank":
                result.Add(EMMobaUnderstandType.MeleeContinuous);
                break;
            case "Support":
                result.Add(EMMobaUnderstandType.Support);
                break;
        }

        return result;
    }

    public List<EMMobaUnderstandType> GetMobaUnderstandTypeOther()
    {
        List<EMMobaUnderstandType> result = new List<EMMobaUnderstandType>();

        result.Add(EMMobaUnderstandType.Creeps); //补兵
        result.Add(EMMobaUnderstandType.Harry); //干扰

        return result;
    }

    /// <summary>
    /// 根据英雄定位获取其对应的技巧类型
    /// </summary>
    /// <param name="character"></param>
    /// <returns></returns>
    public List<EMMobaSkillType> GetMobaMobaSkillTypeByHeroCharacter(string character)
    {
        List<EMMobaSkillType> result = new List<EMMobaSkillType>();

        switch (character)
        {
            case "Assassin":
                result.Add(EMMobaSkillType.Dart);
                break;
            case "Master":
                result.Add(EMMobaSkillType.Dart);
                result.Add(EMMobaSkillType.RemotePoke);
                break;
            case "Fighters":
                result.Add(EMMobaSkillType.MeleeAttack);
                break;
            case "Shooter":
                result.Add(EMMobaSkillType.RemotePoke);
                break;
            case "Tank":
                result.Add(EMMobaSkillType.MeleeAttack);
                break;
            case "Support":
                result.Add(EMMobaSkillType.Protect);
                break;
        }

        return result;
    }

    /// <summary>
    /// 获取指定技巧类型的全部技巧效果
    /// </summary>
    /// <param name="skillType"></param>
    /// <returns></returns>
    public List<int> GetAvaliableSkillEffectBySkillType(EMMobaSkillType skillType)
    {
        List<int> result = new List<int>();

        foreach (var item in _cfgMobaSkill)
        {
            if(item.Value.skillType == skillType)
            {
                result.Add(item.Key);
            }
        }

        return result;
    }

    /// <summary>
    /// 获得英雄技巧研究结果
    /// </summary>
    /// <returns>英雄技巧ID</returns>
    public int GetMobaSkillFormulaProduct(EMResearchManager.Research research)
    {
        int result = 0;
        int skillMatCount = 0, skillMatValue = 0;
        List<EMResearchManager.ResearchMaterial> heroMat = new List<EMResearchManager.ResearchMaterial>();
        foreach (var item in research.material)
        {
            if(item.id > 100)
            {
                heroMat.Add(item);
            }
            else
            {
                skillMatCount++;
                skillMatValue += item.id;
            }
        }

        if (heroMat.Count == 0)
        {
            Utility.LogError("Skill Formula Hero Material Error..");
            return 0;
        }

        List<EMCharacter> heroCharacter = new List<EMCharacter>();
        if (heroMat[0].id == (int)EMMobaUnderstandType.HeroCharacter)
            heroCharacter.Add((EMCharacter)Enum.Parse(typeof(EMCharacter), heroMat[0].param));
        else if(heroMat[0].id == (int)EMMobaUnderstandType.HeroSpecified)
        {
            CfgChampions cfgHero = _cfgGetHeroData(int.Parse(heroMat[0].param));
            foreach (var item in cfgHero.role)
            {
                heroCharacter.Add((EMCharacter)Enum.Parse(typeof(EMCharacter), item));
            }
        }

        List<CfgMobaSkillFormula> avaliableFormula = new List<CfgMobaSkillFormula>();
        List<CfgMobaSkillFormula> failFormula = new List<CfgMobaSkillFormula>();
        foreach (var item in _cfgMobaSkillFormula)
        {
            if(item.Key > 0) //0号默认为失败配方
            {
                bool heroAvaliable = false;

                //英雄满足
                foreach (var character in heroCharacter)
                {
                    if(item.Value.heroCharacter.Contains(character))
                    {
                        heroAvaliable = true;
                        break;
                    }
                }

                if (!heroAvaliable)
                    continue;

                //技巧满足
                if(skillMatCount == item.Value.skill.Length && skillMatValue == item.Value.skillValue)
                {
                    avaliableFormula.Add(item.Value);
                }
            }
            else
            {
                failFormula.Add(item.Value);
            }
        }

        if(avaliableFormula.Count > 0) //有满足的公式，从其中随机一个作为结果
        {
            CfgMobaSkillFormula cfg = avaliableFormula[Utility.Random(GameManager.Instance._random, 0, avaliableFormula.Count)];
            result = GetCfgMobaSkill(cfg.product).id;
        }
        else //没有的话，将从失败配方中随机一个作为结果
        {
            CfgMobaSkillFormula cfg = failFormula[Utility.Random(GameManager.Instance._random, 0, failFormula.Count)];
            result = GetCfgMobaSkill(cfg.product).id;
        }

        return result;
    }

    /// <summary>
    /// 判断理解是否和英雄定位冲突
    /// </summary>
    /// <returns></returns>
    public bool IsUnderstandingMatching(EMCharacter character, EMMobaUnderstandType understand)
    {
        List<EMMobaUnderstandType> avaliable = _cfgMobaSkillMatchingUnderstand[character].matchingUnderstand;
        if (avaliable.Contains(understand))
            return true;

        return false;
    }

    /// <summary>
    /// 获得指定定位的英雄列表
    /// </summary>
    /// <param name="heroCharacter"></param>
    /// <returns></returns>
    public List<int> GetTargetTypeHeroes(List<string> heroCharacter)
    {
        List<int> reslut = new List<int>();
        foreach (var hero in _champions)
        {
            bool allEnable = true;
            foreach (var character in heroCharacter)
            {
                bool enable = false;
                foreach (var idle in hero.Value.role)
                {
                    if(idle.Equals(character))
                    {
                        enable = true;
                        break;
                    }
                }
                if(!enable)
                {
                    allEnable = false;
                    break;
                }
            }

            if (allEnable)
                reslut.Add(hero.Key);
        }

        if (reslut.Count == 0)
        {
            string error = "There is no hero witch is ";
            foreach (var item in heroCharacter)
            {
                error += " " + item;
            }
            Debug.LogError(error);
        }

        return reslut;
    }

    /// <summary>
    /// 获取选手星级对应的比赛理解掉落信息
    /// </summary>
    /// <param name="memberStar"></param>
    /// <returns></returns>
    public CfgMobaSkillMatchOutput GetCfgMobaSkillMatchOutput(float memberStar)
    {
        for (int i = 0; i < _cfgMobaSkillMatchOutput.Count; i++)
        {
            if(memberStar >= _cfgMobaSkillMatchOutput[i].star)
            {
                return _cfgMobaSkillMatchOutput[i];
            }
        }
        return _cfgMobaSkillMatchOutput[_cfgMobaSkillMatchOutput.Count - 1];
    }

    /// <summary>
    /// 获取技巧等级所需的最小星级
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    public float GetMobaSkillLevelStarLimit(int level)
    {
        foreach (var item in _cfgMobaSkillMatchOutput)
        {
            if (item.materialLevel == level)
                return item.star;
        }
        return 0;
    }

    /// <summary>
    /// moba比赛产出英雄理解数量
    /// </summary>
    /// <param name="level"></param>
    /// <param name="star"></param>
    /// <param name="win"></param>
    /// <param name="random"></param>
    /// <returns></returns>
    public int GetMobaMatchHeroUnderstandOutput(int level, float star, bool win, System.Random random)
    {
        int count = 0;
        CfgMobaUnderstandMatchOutput cfg;
        if(_cfgMobaUnderstandMatchOutput.TryGetValue(level, out cfg))
        {
            //基础
            count += Utility.Random(random, cfg.baseOutput[0], cfg.baseOutput[1] + 1);

            //胜利增加
            if (win)
            {
                count += Utility.Random(random, cfg.winAdd[0], cfg.winAdd[1] + 1);
            }

            //大于对应星级0.5以上时增加
            if(star >= GetMobaSkillLevelStarLimit(level) + 0.5f)
            {
                count += Utility.Random(random, cfg.starAdd[0], cfg.starAdd[1] + 1);
            }
        }

        return count;
    }

    /// <summary>
    /// moba比赛产出通用理解数量
    /// </summary>
    /// <param name="level"></param>
    /// <param name="win"></param>
    /// <param name="random"></param>
    /// <returns></returns>
    public int GetMobaMatchCommonUnderstandOutput(int level, bool win, System.Random random)
    {
        int count = 0;
        if (win)
        {
            CfgMobaUnderstandMatchOutput cfg;
            if (_cfgMobaUnderstandMatchOutput.TryGetValue(level, out cfg))
            {
                //胜利时25%产出通用理解
                if (Utility.RandomValid(random, 0f, 1f, 0.25f))
                {
                    count += Utility.Random(random, cfg.winAddCommon[0], cfg.winAddCommon[1] + 1);
                }
            }
        }
        return count;
    }

    /// <summary>
    /// 获取moba战斗选项
    /// </summary>
    /// <returns></returns>
    public CfgMobaBattleOption GetMobaBattleOption(int periodIndex, MobaEventController.EventType type, bool isAttacker)
    {
        int side = isAttacker ? 1 : 0;
        foreach (var item in _cfgMobaBattleOptions)
        {
            if (item.period == periodIndex && item.type == type && side == item.side)
                return item;
        }

        return null;
    }

    #endregion

    #region FPS Konwlegde

    public class CfgPlayerFpsKnowledge : EMData
    {
        public int id;
        public string name;
        public EMFPSKnowlegde type;
        public string icon;
        public string desc;
    }

    public class CfgPlayerFpsSkill : EMData
    {
        public int id;
        public string name;
        public int level;
        public string[] needKnowlegdes;
        public string icon;
        public string desc;
        public string[] conditions;
        public string[] effects;
        public string target;

        public void GetNeedKnowlegdes(out List<string> knowledges, out List<int> counts)
        {
            knowledges = new List<string>();
            counts = new List<int>();

            if (needKnowlegdes == null)
                return;

            for (int i = 0; i < needKnowlegdes.Length; i++)
            {
                string[] strs = needKnowlegdes[i].Split(',');
                if(strs.Length!=2)
                {
                    continue;
                }

                int count = 0;
                if (!int.TryParse(strs[1], out count))
                {
                    continue;
                }

                knowledges.Add(strs[0]);
                counts.Add(count);
            }
        }
    }

    public class CfgFpsSkillCost : EMData
    {
        public int level;
        public float cost;
    }

    public class CfgMapKnowledgeLevelUp: EMData
    {
        public int level;
        public int costLevel;
        public int costCount;
        public int costDays;
    }

    public class CfgFpsKnowledgeMatchOutput : EMData
    {
        public int id;
        public float star;
        public int mapKnowledgeLevel;
        public int[] weight0;
        public int[] weight1;
        public int[] weight2;
        public int[] weight3;
        public int[] weight4;
        public int[] weight5;
        public float mapKnowledge;
        public int[] mapKnowledgeNum;
        public float skillKnowledge;
        public int[] skillKnowledgeNum;

        public List<List<int>> weight
        {
            get
            {
                List<List<int>> result = new List<List<int>>();
                result.Add(new List<int>(weight0));
                result.Add(new List<int>(weight1));
                result.Add(new List<int>(weight2));
                result.Add(new List<int>(weight3));
                result.Add(new List<int>(weight4));
                result.Add(new List<int>(weight5));
                return result;
            }
        }
    }

    public Dictionary<int, CfgPlayerFpsSkill> _allFPSSkills;

    public Dictionary<int, CfgPlayerFpsKnowledge> _allFPSKnowledge;

    public List<CfgFpsSkillCost> _fpsSkillCost;

    public Dictionary<int, CfgMapKnowledgeLevelUp> _mapKnowledgeLevelUp;

    public List<CfgFpsKnowledgeMatchOutput> _cfgPlayerFpsKnowledgeMatchOutput;

    void LoadFPSKnowledgesAndSkills()
    {
        LuaManager.Instance.DoFile("CfgFpsKnowledge.lua");

        LuaTable luaTable = LuaManager.Instance.GetTable("CfgPlayerFpsKnowledge");
        _allFPSKnowledge = new Dictionary<int, CfgPlayerFpsKnowledge>();
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;
            int id = Convert.ToInt32(valueTable["id"].ToString());

            CfgPlayerFpsKnowledge data = new CfgPlayerFpsKnowledge();
            data.LoadCfg(valueTable);

            if(data.type != EMFPSKnowlegde.NONE)
                _allFPSKnowledge.Add(id, data);
        }
        luaTable.Dispose(true);

        luaTable = LuaManager.Instance.GetTable("CfgPlayerFpsSkill");
        _allFPSSkills = new Dictionary<int, CfgPlayerFpsSkill>();
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;
            int id = Convert.ToInt32(valueTable["id"].ToString());

            CfgPlayerFpsSkill data = new CfgPlayerFpsSkill();
            data.LoadCfg(valueTable);
            _allFPSSkills.Add(id, data);
        }
        luaTable.Dispose(true);


        _cfgPlayerFpsKnowledgeMatchOutput = new List<CfgFpsKnowledgeMatchOutput>();
        luaTable = GetTable("CfgFpsKnowledgeMatchOutput");
        for (int i = 1; i <= luaTable.Length; i++)
        {
            LuaTable valuetable = luaTable[i] as LuaTable;
            CfgFpsKnowledgeMatchOutput data = new CfgFpsKnowledgeMatchOutput();
            data.LoadCfg(valuetable);
            _cfgPlayerFpsKnowledgeMatchOutput.Add(data);
        }
        luaTable.Dispose(true);


        _fpsSkillCost = new List<CfgFpsSkillCost>();
        luaTable = GetTable("CfgFpsSkillCost");
        for (int i = 1; i <= luaTable.Length; i++)
        {
            LuaTable valuetable = luaTable[i] as LuaTable;
            CfgFpsSkillCost data = new CfgFpsSkillCost();
            data.LoadCfg(valuetable);
            _fpsSkillCost.Add(data);
        }
        luaTable.Dispose(true);

        _mapKnowledgeLevelUp = new Dictionary<int, CfgMapKnowledgeLevelUp>();
        luaTable = GetTable("CfgMapKnowledgeLevelUp");
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;
            int id = Convert.ToInt32(valueTable["level"].ToString());

            CfgMapKnowledgeLevelUp data = new CfgMapKnowledgeLevelUp();
            data.LoadCfg(valueTable);
            _mapKnowledgeLevelUp.Add(id, data);
        }
        luaTable.Dispose(true);
    }

    public CfgPlayerFpsKnowledge GetFPSKnowlegde(string name)
    {
        foreach(var item in _allFPSKnowledge)
        {
            if (item.Value.name == name)
                return item.Value;
        }
        return null;
    }

    public CfgPlayerFpsKnowledge GetFPSKnowlegde(int ID)
    {
        if(_allFPSKnowledge.ContainsKey(ID))
        {
            return _allFPSKnowledge[ID];
        }
        return null;
    }

    public CfgPlayerFpsKnowledge GetFPSMapKnowlegde()
    {
        foreach ( var item in _allFPSKnowledge)
        {
            if (item.Value.type == EMFPSKnowlegde.MapKnowledge)
                return item.Value;
        }
        return null;
    }

    public CfgPlayerFpsSkill GetFPSSkill(int ID)
    {
        if (_allFPSSkills.ContainsKey(ID))
        {
            return _allFPSSkills[ID];
        }
        return null;
    }


    /// <summary>
    /// FPS技巧熟练度 深度的消耗
    /// </summary>
    /// <param name="star"></param>
    /// <param name="hero"></param>
    /// <returns></returns>
    public float GetFpsSkillCost(int skillLevel)
    {
        if (skillLevel < 0)
            return 0;

        if (skillLevel >= _fpsSkillCost.Count)
            return _fpsSkillCost[_fpsSkillCost.Count - 1].cost;

        return _fpsSkillCost[skillLevel].cost;
    }

    /// <summary>
    /// 获取选手星级对应的比赛理解掉落信息
    /// </summary>
    /// <param name="memberStar"></param>
    /// <returns></returns>
    public CfgFpsKnowledgeMatchOutput GetPlayerFpsKnowledgeMatchOutput(float memberStar)
    {
        for (int i = 0; i < _cfgPlayerFpsKnowledgeMatchOutput.Count; i++)
        {
            if (memberStar >= _cfgPlayerFpsKnowledgeMatchOutput[i].star)
            {
                return _cfgPlayerFpsKnowledgeMatchOutput[i];
            }
        }
        return _cfgPlayerFpsKnowledgeMatchOutput[_cfgPlayerFpsKnowledgeMatchOutput.Count - 1];
    }


    #endregion

    #region Media Publicity

    public class CfgImpressionLevel : EMData
    {
        public int impressionLevel;
        public int[] value;
        public string name;
        public int sponsorConut;
        public float bonusAdd;
        public float lowContractWeight;
        public float salaryAdd;
        public float transferAdd;
        public float followAdd;
        public int productAdd;
        public string[] effectDescArray;
    }

    public class CfgMediaPublicity : EMData
    {
        public int id;
        public string name;
        public string description;
        public int lockLevel;
        public int cost;
        public float[] userFactor;
        public int[] profit;
        public string icon;
    }

    //public class CfgMediaContent : EMData
    //{
    //    public int id;
    //    public string name;
    //}

    public class CfgMediaPublicityEffect : EMData
    {
        public int id;
        public int content;
        public int[] profitMin;
        public int[] profitMax;
        public int ClubBuildLevel;
    }

    public class CfgProfit : EMData
    {
        public int id;
        public int profitMin;
        public int profitMax;
        public string description;
    }

    public class CfgProfitDebuf : EMData
    {
        public int id;
        public float value;
    }


    public Dictionary<int, CfgImpressionLevel> _impressionLevel;
    public Dictionary<int, CfgMediaPublicity> _mediaPublicity;
    //public Dictionary<int, CfgMediaContent> _mediaContent;

    //public Dictionary<int, List<CfgMediaPublicityEffect>> _mediaEffect;
    public List<CfgProfit> _mediaProfit;
    public List<CfgProfitDebuf> _mediaPorfitDebuff;

    void LoadMediaPublicityCfg()
    {
        LuaManager.Instance.DoFile("CfgMediaPublicity.lua");

        LuaTable luaTable = LuaManager.Instance.GetTable("CfgImpressionLevel");
        _impressionLevel = new Dictionary<int, CfgImpressionLevel>();
        for (int i = 1; i <= luaTable.Length; i++)
        {
            LuaTable valueTable = luaTable[i] as LuaTable;
            int impressionLevel = Convert.ToInt32(valueTable["impressionLevel"].ToString());

            CfgImpressionLevel data = new CfgImpressionLevel();
            data.LoadCfg(valueTable);
            _impressionLevel.Add(impressionLevel, data);
        }

        luaTable = LuaManager.Instance.GetTable("CfgMediaPublicity");
        _mediaPublicity = new Dictionary<int, CfgMediaPublicity>();
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;
            int id = Convert.ToInt32(valueTable["id"].ToString());

            CfgMediaPublicity data = new CfgMediaPublicity();
            data.LoadCfg(valueTable);
            _mediaPublicity.Add(id, data);
        }

        //luaTable = LuaManager.Instance.GetTable("CfgMediaContent");
        //_mediaContent = new Dictionary<int, CfgMediaContent>();
        //foreach (var v in luaTable.ToDictTable())
        //{
        //    LuaTable valueTable = v.Value as LuaTable;
        //    int id = Convert.ToInt32(valueTable["id"].ToString());

        //    CfgMediaContent data = new CfgMediaContent();
        //    data.LoadCfg(valueTable);
        //    _mediaContent.Add(id, data);
        //}


        //luaTable = LuaManager.Instance.GetTable("CfgMediaPublicityEffect");
        //_mediaEffect = new Dictionary<int, List<CfgMediaPublicityEffect>>();
        //for (int mediaId = 1; mediaId <= luaTable.Length; mediaId++)
        //{
        //    LuaTable Mediatable = (LuaTable)luaTable[mediaId];
        //    List<CfgMediaPublicityEffect> data = new List<CfgMediaPublicityEffect>();

        //    foreach (var v in Mediatable.ToDictTable())
        //    {
        //        LuaTable valueTabel = v.Value as LuaTable;
        //        int contentId = Convert.ToInt32(valueTabel["content"].ToString());
        //        CfgMediaPublicityEffect mediaData = new CfgMediaPublicityEffect();
        //        mediaData.LoadCfg(valueTabel);
        //        data.Add(mediaData);
        //    }
        //    _mediaEffect.Add(mediaId, data);
        //}

        luaTable = LuaManager.Instance.GetTable("CfgProfitDebuf");
        _mediaPorfitDebuff = new List<CfgProfitDebuf>();
        for (int mediaId = 1; mediaId <= luaTable.Length; mediaId++)
        {
            LuaTable valueTable = luaTable[mediaId] as LuaTable;

            CfgProfitDebuf data = new CfgProfitDebuf();
            data.LoadCfg(valueTable);
            _mediaPorfitDebuff.Add(data);
        }

        luaTable = LuaManager.Instance.GetTable("CfgProfit");
        _mediaProfit = new List<CfgProfit>();
        for (int mediaId = 1; mediaId <= luaTable.Length; mediaId++)
        {
            LuaTable valueTable = luaTable[mediaId] as LuaTable;

            CfgProfit data = new CfgProfit();
            data.LoadCfg(valueTable);
            _mediaProfit.Add(data);
        }

    }

    public CfgMediaPublicity GetPubulicityData(int mediaID)
    {
        foreach (var item in _mediaPublicity)
        {
            if (item.Key == mediaID)
                return item.Value;
        }
        DebugManager.DebugError("CfgMediaPublicity null!");
        return null;
    }

    public CfgProfitDebuf GetDebuffData(int sameId)
    {
        for (int i = 0; i < _mediaPorfitDebuff.Count; i++)
        {
            if (_mediaPorfitDebuff[i].id == sameId)
                return _mediaPorfitDebuff[i];
        }
        DebugManager.DebugError("CfgProfitDebuf null!");
        return null;
    }

    public CfgImpressionLevel GetImpressionLevel(int level)
    {
        return _impressionLevel[level];
    }

    public string[] GetCurrentLevelDescripetion(int level)
    {
        return _impressionLevel[level].effectDescArray;
    }

    public CfgImpressionLevel GetImpressionLevelByValue(int value)
    {
        if (value > _impressionLevel[7].value[1])
            value = _impressionLevel[7].value[1];
        else if (value < _impressionLevel[1].value[0])
            value = _impressionLevel[1].value[0];

        for (int i = 1; i < _impressionLevel.Count + 1; i++)
        {
            if (value >= _impressionLevel[i].value[0] && value <= _impressionLevel[i].value[1])
            {
                return _impressionLevel[i];
            }
        }

        DebugManager.DebugError("GetImpressionLevel null!");
        return null;
    }

    public float GetAddFollowPer(int value)
    {
        float percent = GetImpressionLevelByValue(value).followAdd;
        return percent;
    }

    //public List<CfgMediaPublicityEffect> GetMediaPublicityEffect(int mediaId)
    //{
    //    if (_mediaEffect.ContainsKey(mediaId))
    //    {
    //        return _mediaEffect[mediaId];
    //    }
    //    return null;
    //}

    //public CfgMediaContent GetMediaContent(int contentId)
    //{
    //    if (_mediaContent.ContainsKey(contentId))
    //    {
    //        return _mediaContent[contentId];
    //    }
    //    return null;
    //}

    //public Dictionary<int, List<int>> GetMediaEffect(int facilityLevel)
    //{
    //    Dictionary<int, List<int>> mediaEffect = new Dictionary<int, List<int>>();

    //    foreach(var item in _mediaEffect)
    //    {
    //        List<int> contentid = new List<int>();
    //        for (int i=0;i< item.Value.Count;i++)
    //        {
    //            if ( item.Value[i].ClubBuildLevel <= facilityLevel)
    //            {
    //                contentid.Add(item.Value[i].content);
    //            }
    //        }
    //        if (contentid.Count > 0)
    //            mediaEffect.Add(item.Key, contentid);
    //    }
    //    return mediaEffect;
    //}


    //媒体ID，内容ID 返回具体的内容
    //public CfgMediaPublicityEffect GetMediaPublicityEffect(int mediaId, int contentID)
    //{
    //    if (_mediaEffect.ContainsKey(mediaId))
    //    {
    //        foreach (var v in _mediaEffect[mediaId])
    //        {
    //            if (v.content == contentID)
    //                return v;
    //        }
    //    }

    //    return null;
    //}

    public CfgProfit GetProfit(int effectNum)
    {
        foreach (var v in this._mediaProfit)
        {
            if (v.profitMin <= effectNum && effectNum <= v.profitMax)
            {
                return v;

            }
        }

        return null;
    }

    #endregion

    #region Transfer Setting

    public class CfgTransferSetting : EMData
    {
        public string id;
        public float[] value;
    }

    public class CfgPlayerValue : EMData
    {
        public int id;
        public int rank;
        public int value;
        public float TradeProbability;
        public float ListProbability;
        public float[] AssessmentParam;
    }

    public class CfgBuyNewA : EMData
    {
        public int id;
        public int maxAvgReduce;
        public float probability;
    }

    public class CfgMemberContractAttitude : EMData
    {
        public int id;
        public NegotiateContractResponseType responseType;
        public string[] conversation;
        public string icon;
    }

    public class CfgTransferCupPoints : EMData
    {
        public float star;
        public int paramB;
        public int paramA;
    }

    protected Dictionary<string, CfgTransferSetting> _transferSetting = new Dictionary<string, CfgTransferSetting>();
    public List<CfgPlayerValue> _cfgPlayerValue = new List<CfgPlayerValue>();
    public List<CfgBuyNewA> _cfgTransferBuyNew = new List<CfgBuyNewA>();

    private Dictionary<NegotiateContractResponseType, CfgMemberContractAttitude> _cfgMemberContractAttitude;

    private List<CfgTransferCupPoints> _cfgTransferCupPoints;

    public float _minTransferCompareValue { private set; get; }

    void LoadTransferSettingCfg()
    {
        LuaManager.Instance.DoFile("CfgTransferSetting.lua");

        _transferSetting = new Dictionary<string, CfgTransferSetting>();
        LuaTable luaTable = LuaManager.Instance.GetTable("CfgTransferSetting");
        foreach (var v in luaTable.ToDictTable())
        {
            LuaTable valueTable = v.Value as LuaTable;
            string id = valueTable["id"].ToString();

            CfgTransferSetting data = new CfgTransferSetting();
            data.LoadCfg(valueTable);
            _transferSetting.Add(id, data);
        }

        _cfgPlayerValue = new List<CfgPlayerValue>();
        luaTable = LuaManager.Instance.GetTable("CfgPlayerValue");
        for (int i = 1; i <= luaTable.Length; i++)
        {
            CfgPlayerValue data = new CfgPlayerValue();
            data.LoadCfg(luaTable[i] as LuaTable);
            _cfgPlayerValue.Add(data);
        }

        _cfgTransferBuyNew = new List<CfgBuyNewA>();
        luaTable = LuaManager.Instance.GetTable("CfgBuyNewA");
        for (int i = 1; i <= luaTable.Length; i++)
        {
            CfgBuyNewA data = new CfgBuyNewA();
            data.LoadCfg(luaTable[i] as LuaTable);
            _cfgTransferBuyNew.Add(data);
        }

        luaTable = LuaManager.Instance.GetTable("CfgBuyNewMisc");
        _minTransferCompareValue = float.Parse((luaTable["minCompareValue"] as LuaTable)["value"].ToString());

        _cfgMemberContractAttitude = new Dictionary<NegotiateContractResponseType, CfgMemberContractAttitude>();
        LuaDictTable dic = GetTable("CfgMemberContractAttitude").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable t = item.Value as LuaTable;
            CfgMemberContractAttitude cfg = new CfgMemberContractAttitude();
            cfg.LoadCfg(t);
            _cfgMemberContractAttitude.Add(cfg.responseType, cfg);
        }

        _cfgTransferCupPoints = new List<CfgTransferCupPoints>();
        dic = GetTable("CfgTransferCupPoints").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable t = item.Value as LuaTable;
            CfgTransferCupPoints cfg = new CfgTransferCupPoints();
            cfg.LoadCfg(t);
            _cfgTransferCupPoints.Add(cfg);
        }
        _cfgTransferCupPoints.Sort((y, x) => (x.star.CompareTo(y.star)));
    }

    public CfgTransferSetting GetTransferSetting(string id)
    {
        if (_transferSetting.ContainsKey(id))
            return _transferSetting[id];
        return null;
    }

    public string[] GetContractResponseAttitude(NegotiateContractResponseType responseType)
    {
        string[] result = new string[] { "", "" };
        CfgMemberContractAttitude cfg = null;
        if (_cfgMemberContractAttitude.TryGetValue(responseType, out cfg))
        {
            result[0] = cfg.conversation[Utility.Random(GameManager.Instance._random, 0, cfg.conversation.Length)];
            result[1] = cfg.icon;
        }
        return result;
    }

    /// <summary>
    /// 获取交易解锁时间
    /// </summary>
    /// <returns></returns>
    public int GetTransferUnlockTime()
    {
        return (int)_transferSetting["transferUnlockTime"].value[0];
    }


    /// <summary>
    /// AI挂牌价格和身价比例(区间)
    /// </summary>
    /// <returns></returns>
    public float[] GetAIListingPrice()
    {
        return _transferSetting["aiListingPrice"].value;
    }

    /// <summary>
    /// 挂牌价格和身价比例对应卖出概率(选项)
    /// </summary>
    /// <returns></returns>
    public float[] GetFactorLisingPricePercent()
    {
        return _transferSetting["factorLisingPricePercent"].value;
    }

    /// <summary>
    /// AI挂牌数量
    /// </summary>
    /// <returns></returns>
    public float[] GetAIListingAmount()
    {
        return _transferSetting["ailListingAmount"].value;
    }

    /// <summary>
    /// 选手杯赛积分价值
    /// </summary>
    /// <param name="star"></param>
    /// <returns></returns>
    public int GetPlayerCupPoints(float star)
    {
        int value = 0;

        //AI战队对选手的杯赛积分估价=（选手星级-标准）*a*10+b,最低为2
        for (int i = 0; i < _cfgTransferCupPoints.Count; i++)
        {
            if(star >= _cfgTransferCupPoints[i].star)
            {
                value = (int)((star - _cfgTransferCupPoints[i].star) * _cfgTransferCupPoints[i].paramA * 10 + _cfgTransferCupPoints[i].paramB);
                break;
            }
        }

        if (value < 2)
            value = 2;

        return value;
    }

    #endregion

    #region Player Status

    public class CfgInjure : EMData
    {
        public int id;
        public string name;
        public float trainingFactor;
        public float probability;
    }


    public class CfgMentalPhysical : EMData
    {
        public int id;
        public int[] range;
        public string name;
        public string[] advise;
        public string color;
        public int[] attributeFactor;
        public float injureFactor;

        public Color GetColor()
        {
            string[] colorValue = color.Split(',');
            Color c = new Color(float.Parse(colorValue[0]), float.Parse(colorValue[1]), float.Parse(colorValue[2]));
            return c;
        }

        public string GetAdvise(int memberId)
        {
            int index = memberId % advise.Length;
            return advise[index];
        }
    }

    protected List<CfgMentalPhysical> _enduranceCfgData;
    protected List<CfgMentalPhysical> _mentalCfgData;
    protected List<CfgMentalPhysical> _physicalCfgData;
    protected List<CfgInjure> _physicalInjureData;
    protected List<CfgInjure> _mentalInjureData;

    void LoadMentalPhysicalCfg()
    {
        LuaManager.Instance.DoFile("CfgTeamMemberStatus.lua");
        _mentalCfgData = new List<CfgMentalPhysical>();
        LuaTable luaTable = LuaManager.Instance.GetTable("CfgMental");

        for (int id = 1; id <= luaTable.Length; id++)
        {
            LuaTable valueTable = luaTable[id] as LuaTable;
            CfgMentalPhysical data = new CfgMentalPhysical();
            data.LoadCfg(valueTable);
            _mentalCfgData.Add(data);
        }

        _enduranceCfgData = new List<CfgMentalPhysical>();
        luaTable = LuaManager.Instance.GetTable("CfgEndurance");
        for (int id = 1; id <= luaTable.Length; id++)
        {
            LuaTable valueTable = luaTable[id] as LuaTable;
            CfgMentalPhysical data = new CfgMentalPhysical();
            data.LoadCfg(valueTable);
            _enduranceCfgData.Add(data);
        }

        _physicalCfgData = new List<CfgMentalPhysical>();
        luaTable = LuaManager.Instance.GetTable("CfgPhysical");
        for (int id = 1; id <= luaTable.Length; id++)
        {
            LuaTable valueTable = luaTable[id] as LuaTable;
            CfgMentalPhysical data = new CfgMentalPhysical();
            data.LoadCfg(valueTable);
            _physicalCfgData.Add(data);
        }

        _physicalInjureData = new List<CfgInjure>();
        luaTable = LuaManager.Instance.GetTable("CfgPhysicalInjure");
        for (int id = 1; id <= luaTable.Length; id++)
        {
            LuaTable valueTable = luaTable[id] as LuaTable;
            CfgInjure data = new CfgInjure();
            data.LoadCfg(valueTable);
            _physicalInjureData.Add(data);
        }

        _mentalInjureData = new List<CfgInjure>();
        luaTable = LuaManager.Instance.GetTable("CfgMentalInjure");
        for (int id = 1; id <= luaTable.Length; id++)
        {
            LuaTable valueTable = luaTable[id] as LuaTable;
            CfgInjure data = new CfgInjure();
            data.LoadCfg(valueTable);
            _mentalInjureData.Add(data);
        }

        luaTable.Dispose(true);
    }

    public CfgMentalPhysical GetEnduranceCfg(int endurance)
    {
        for (int id = 1; id <= _enduranceCfgData.Count; id++)
        {
            int min = _enduranceCfgData[id - 1].range[0];
            int max = _enduranceCfgData[id - 1].range[1];

            if (endurance < min)
                return _enduranceCfgData[id - 1];

            if (endurance >= min && endurance <= max)
                return _enduranceCfgData[id - 1];
        }

        return _enduranceCfgData[_enduranceCfgData.Count - 1];
    }

    public CfgMentalPhysical GetMentalCfg(float mentalValue)
    {
        for (int id = 1; id <= _mentalCfgData.Count; id++)
        {
            float min = (float)(_mentalCfgData[id - 1].range[0]);
            float max = (float)(_mentalCfgData[id - 1].range[1]);

            if (mentalValue < min)
                return _mentalCfgData[id - 1];

            if (mentalValue >= min && mentalValue <= max)
                return _mentalCfgData[id - 1];
        }

        return _mentalCfgData[_mentalCfgData.Count - 1];
    }

    public CfgMentalPhysical GetPhysicalCfg(float physicalValue)
    {
        for (int id = 1; id <= _physicalCfgData.Count; id++)
        {
            float min = (float)(_physicalCfgData[id - 1].range[0]);
            float max = (float)(_physicalCfgData[id - 1].range[1]);

            if (physicalValue < min)
                return _physicalCfgData[id - 1];

            if (physicalValue >= min && physicalValue <= max)
                return _physicalCfgData[id - 1];
        }

        return _physicalCfgData[_physicalCfgData.Count - 1];
    }



    public CfgInjure GetPhysicalInjure(int id)
    {
        return _physicalInjureData[id - 1];
    }

    public CfgInjure GetMentalInjure(int id)
    {
        return _mentalInjureData[id - 1];
    }

    public CfgInjure GetRandomPhysicalInjure()
    {
        float f = 0;
        foreach(var item in _physicalInjureData)
        {
           f += item.probability;
        }

        float r = UnityEngine.Random.Range(0, f);
        for(int i=0;i< _physicalInjureData.Count;i++)
        {
            if(r < _physicalInjureData[i].probability)
            {
                r -= _physicalInjureData[i].probability;
                return _physicalInjureData[i];
            }
        }

        return _physicalInjureData[UnityEngine.Random.Range(0, _physicalInjureData.Count)];
    }

    public CfgInjure GetRandomMentalInjure()
    {
        float f = 0;
        foreach (var item in _mentalInjureData)
        {
            f += item.probability;
        }

        float r = UnityEngine.Random.Range(0, f);
        for (int i = 0; i < _mentalInjureData.Count; i++)
        {
            if (r < _mentalInjureData[i].probability)
            {
                r -= _mentalInjureData[i].probability;
                return _mentalInjureData[i];
            }
        }

        return _mentalInjureData[UnityEngine.Random.Range(0, _mentalInjureData.Count)];
    }


    #endregion

    #region Style

    public class CfgPlayerStyle
    {
        public int id;
        public string description;
 
        public List<string> condition;
        public List<List<double>> conditionParameter;

        public List<string> act;
        public List<List<double>> actParameter;

        public string target;
        public List<double> targetParameter;

        public void Load(LuaTable styleTable)
        {
 
            //condition
            LuaTable conditionTable = styleTable["condition"] as LuaTable;
            condition = new List<string>();
            for (int i = 1; i <= conditionTable.Length; i++)
            {
                condition.Add(conditionTable[i].ToString());
            }

            conditionParameter = new List<List<double>>();
            LuaTable conditionParameterTable = styleTable["conditionParameter"] as LuaTable;
            for (int i = 1; i <= conditionParameterTable.Length; i++)
            {
                LuaTable pTable = conditionParameterTable[i] as LuaTable;
                List<double> ps = new List<double>();

                for (int j = 1; j <= pTable.Length; j++)
                {
                    double p = Convert.ToDouble(pTable[j]);
                    ps.Add(p);
                }
                conditionParameter.Add(ps);
            }

            //act
            LuaTable actTable = styleTable["act"] as LuaTable;
            act = new List<string>();
            for (int i = 1; i <= actTable.Length; i++)
            {
                act.Add(actTable[i].ToString());
            }

            actParameter = new List<List<double>>();
            LuaTable actParameterTable = styleTable["actParameter"] as LuaTable;
            for (int i = 1; i <= actParameterTable.Length; i++)
            {
                LuaTable pTable = actParameterTable[i] as LuaTable;
                List<double> ps = new List<double>();

                for (int j = 1; j <= pTable.Length; j++)
                {
                    double p = Convert.ToDouble(pTable[j]);
                    ps.Add(p);
                }
                actParameter.Add(ps);
            }

            //target
            target = styleTable["target"].ToString();

            targetParameter = new List<double>();
            LuaTable targetParameterTable = styleTable["targetParameter"] as LuaTable;
            for (int i = 1; i <= targetParameterTable.Length; i++)
            {
                double p = Convert.ToDouble(targetParameterTable[i]);
                targetParameter.Add(p);
            }
        }

        public string GetStyleHint()
        {
            string description = Language.Instance.GetText(this.description);

            //Condition Parameter
            List<object> parameter = new List<object>();
            for (int i = 0; i < this.conditionParameter.Count; i++)
            {
                List<double> ps = this.conditionParameter[i];
                for (int j = 0; j < ps.Count; j++)
                {
                    parameter.Add(ps[j]);
                }
            }

            //Act Parameter
            for (int i = 0; i < this.actParameter.Count; i++)
            {
                List<double> ps = this.actParameter[i];
                for (int j = 0; j < ps.Count; j++)
                {
                    parameter.Add(ps[j]);
                }
            }

            string str = string.Format(description, parameter.ToArray());
            return str;
        }

    }


    public Dictionary<string, CfgPlayerStyle> _mobaStyle, _csStyle;

    void LoadStyleCfg()
    {
        LuaManager.Instance.DoFile("CfgGameStyle.lua");

        LuaDictTable CfgMobaPlayerStyle = LuaManager.Instance.GetTable("CfgMobaPlayerStyle").ToDictTable();

        _mobaStyle = new Dictionary<string, CfgPlayerStyle>();
        foreach (var mobastyle in CfgMobaPlayerStyle)
        {
            CfgPlayerStyle style = new CfgPlayerStyle();
            style.Load(mobastyle.Value as LuaTable);
            _mobaStyle.Add(mobastyle.Key.ToString(), style);
        }

        LuaDictTable CfgCSPlayerStyle = LuaManager.Instance.GetTable("CfgCSPlayerStyle").ToDictTable();
        _csStyle = new Dictionary<string, CfgPlayerStyle>();
        foreach (var csstyle in CfgCSPlayerStyle)
        {

            CfgPlayerStyle style = new CfgPlayerStyle();
            style.Load(csstyle.Value as LuaTable);
            _csStyle.Add(csstyle.Key.ToString(), style);
        }
    }

    public CfgPlayerStyle GetPlayerStyleMOBA(string styleId)
    {
        if (_mobaStyle.ContainsKey(styleId))
            return _mobaStyle[styleId];
        return null;
    }

    public CfgPlayerStyle GetPlayerStyleFPS(string styleId)
    {
        if (_csStyle.ContainsKey(styleId))
            return _csStyle[styleId];
        return null;
    }



    #endregion

    #region FansAdd

    public class CfgFansAdd : EMData
    {
        public int leagueLevel;
        public int[] addFans;
        public int[] maxFans;
        public float[] addFansRange;
        public float[] reduceFansRange;

        public float[] GetAddFansByRatingRank(int rank)
        {
            if (rank == 0)
                return addFansRange;

            float[] result = new float[2];

            float num = (addFansRange[1] - addFansRange[0]) / 5;

            result[0] = addFansRange[0] + (5 - rank) * num;
            result[1] = result[0] + num;

            return result;
        }
    }

    public Dictionary<int, CfgFansAdd> _cfgFansAdd;

    void LoadFansAddCfg()
    {
        LuaManager.Instance.DoFile("CfgFansAdd.lua");
        _cfgFansAdd = new Dictionary<int, CfgFansAdd>();

        LuaTable luaTable = LuaManager.Instance.GetTable("CfgFansAdd");
        for (int id = 1; id <= luaTable.Length; id++)
        {
            LuaTable valueTable = luaTable[id] as LuaTable;
            CfgFansAdd data = new CfgFansAdd();
            data.LoadCfg(valueTable);
            _cfgFansAdd.Add(id, data);
        }
    }

    #endregion

    #region Player

    public class CfgFreeMemberRandom : EMData
    {
        public int id;
        public int dataRandomId;
        public float weight;
        public int leagueLevel;
        public string game;
    }

    public class CfgPlayerMemberRandom : EMData
    {
        public int id;
        public EMGameType game;
        public EMDivision division;
        public int leagueLevel;
        public int scheme;
        public int[] member1;
        public int[] member2;
        public int[] member3;
        public int[] member4;
        public int[] member5;
        public int[] bench;

        public List<int[]> members;
        public override void InitData()
        {
            members = new List<int[]>();
            members.Add(member1);
            members.Add(member2);
            members.Add(member3);
            members.Add(member4);
            members.Add(member5);
        }
    }

    [Serializable]
    public class TeamMemberAbilityAging : EMData
    {
        public int id;
        public int age;
        public float min;
        public float max;
    }

    public class CfgRetireEffectAge : EMData
    {
        public int id;
        public int age;
        public float probability;
    }

    public class CfgRetireEffectSalary : EMData
    {
        public int id;
        public int salary;
        public double rate;
        public float probability;
    }

    public class CfgContractAttitude : EMData
    {
        public int id;
        public float condition;
        public float probability;
        public string[] conversation;
        public string icon;
    }

    public class CfgContractParam : EMData
    {
        public int id;
        public string type;
        public float[] selection;
        public float weight;
    }

    public class CfgTeamMemberCharacterPool : EMData
    {
        public string stringID;
        public int criticalValue;
        public int[] groupOrder;
        public float[] groupProbability;
    }

    public class CfgTeamMemberCharacteristic : EMData
    {
        public int id;
        public int group;
        public int value;
        public string name;
        public int dis;
        public string description;
        public int[] effect;
    }

    public class CfgTeamMemberEffect : EMData
    {
        public int id;
        public object[] param;
        public EMTeamMemberEffect type;
    }

    public class CfgTeamMemberClaim : EMData
    {
        public int id;
        public EMTeamMemberClaimID IDType;
        public EMTeamMemberClaimDifficultyType difficultyType;
        public EMTeamMemberClaimType type;
        public string[] mobaPosition;
        public string[] fpsPosition;
        public string[] param;
        public int difficulty;
        public float goldStar;
        public float grayStar;

        public string GetDesc(EMGameType game = EMGameType.MOBA,EMNation playernation = EMNation.CHN,string dayProcess = null)
        {
            string[] output = null;
            if(param!=null)
            {
                output = new string[param.Length];
                for(int i=0;i<param.Length;i++)
                {
                    output[i] = param[i];
                }
            }

            if(IDType==EMTeamMemberClaimID.ToGetKillsInDays||
                IDType == EMTeamMemberClaimID.ToGetAssistsInDays||
                IDType == EMTeamMemberClaimID.ToGetMatchTimesInDays||
                IDType == EMTeamMemberClaimID.ToGetWinMatchTimesInDays||
                IDType == EMTeamMemberClaimID.ToGetMatchTimesWithLimitDieInDays)
            {
                if(dayProcess!=null)
                {
                    output[param.Length - 1] = dayProcess;
                }
            }

            if (IDType == EMTeamMemberClaimID.LeagueIn || IDType == EMTeamMemberClaimID.LeagueRank || IDType == EMTeamMemberClaimID.LeagueRankInSeaons
                 || IDType == EMTeamMemberClaimID.ToGetLeagueKDARank || IDType == EMTeamMemberClaimID.ToGetLeagueKillRank || IDType == EMTeamMemberClaimID.ToGetLeagueAssistRank)
            {
                int leagueLevel;
                if(int.TryParse(output[0], out leagueLevel))
                {
                    EMLeagueType league = (EMLeagueType)leagueLevel;
                    output[0] = Language.Instance.GetText("STRINGS.UI.LEAGUE." + league.ToString().ToUpper());
                }
                else
                {
                    Utility.LogError("TeamMemberClaim  param type error ID:" + id.ToString());
                }
            }
            else if (IDType == EMTeamMemberClaimID.MemberAbility)
            {
                int position;
                
                if(int.TryParse(output[2],out position))
                {
                    if (game == EMGameType.FPS)
                    {
                        EMGamePositionFPS p = (EMGamePositionFPS)position;
                        output[2] = Language.Instance.GetText("STRINGS.CONFIG.POSITION_FPS." + p.ToString().ToUpper());
                    }
                    else if (game == EMGameType.MOBA)
                    {
                        EMGamePositionMoba p = (EMGamePositionMoba)position;
                        output[2] = Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + p.ToString().ToUpper());
                    }
                }
                else
                {
                    Utility.LogError("TeamMemberClaim  param type error ID:" + id.ToString());
                }

            }
            else if (IDType == EMTeamMemberClaimID.MemberNation || IDType == EMTeamMemberClaimID.TeamNation)
            {
                string nationStr = output[0];

                if(nationStr != "SELF")
                {
                    if (Enum.IsDefined(typeof(EMNation), nationStr))
                    {
                        EMNation n = (EMNation)Enum.Parse(typeof(EMNation), nationStr);
                        output[0] = LuaManager.Instance.GetNationData(n).name;
                    }
                }
                else
                {
                    output[0] = LuaManager.Instance.GetNationData(playernation).name;
                }
                 
            }
            else if (IDType == EMTeamMemberClaimID.CupRank || IDType == EMTeamMemberClaimID.CupRankInMonths || 
                IDType == EMTeamMemberClaimID.ToGetCupRank || IDType == EMTeamMemberClaimID.ToGetCupRankTimes)
            {
                int cupLevel, cupId;
                if(int.TryParse(output[0],out cupLevel) && int.TryParse(output[1], out cupId))
                {
                    EMCupType cup = (EMCupType)cupLevel;
                    output[0] = Language.Instance.GetText("STRINGS.UI.CHAMPION." + cup.ToString().ToUpper());
                    output[1] = "";
                    if (cupId != 0)
                    {
                        CfgCup c = LuaManager.Instance.GetCup(cupId);
                        if (c != null)
                        {
                            output[1] = Language.Instance.GetText(c.name);
                        }
                    }
                }
                else
                {
                    Utility.LogError("TeamMemberClaim  param type error ID:" + id.ToString());
                }
            }
            else if(IDType == EMTeamMemberClaimID.ClubLevel)
            {
                string facilityName = output[0];
                int facilityLevel;
                if(int.TryParse(output[1],out facilityLevel) && Enum.IsDefined(typeof(EMRoomType), facilityName))
                {
                    EMRoomType roomID = (EMRoomType)Enum.Parse(typeof(EMRoomType), facilityName);
                    CfgRoomData room =  LuaManager.Instance.GetFacilityRoomData((int)roomID, facilityLevel);
                    output[1] = Language.Instance.GetText(room.name);
                }
                else
                {
                    Utility.LogError("TeamMemberClaim  param type error ID:" + id.ToString());
                }

            }
            else if (IDType == EMTeamMemberClaimID.MemberFans)
            {
                string fanCountStr = output[0];
                int fanCount;
                if (int.TryParse(output[0], out fanCount))
                {

                }
                else
                {
                    Utility.LogError("TeamMemberClaim  param type error ID:" + id.ToString());
                }

            }

            string des = Language.Instance.GetText("STRINGS.UI.CLAIM." + IDType.ToString().ToUpper());
            if(output != null)
                des = string.Format(des, output);
#if UNITY_EDITOR
            Debug.Log(des);
#endif
            return des;
        }
    }

    public class CfgTeamMemberTeamClaim : EMData
    {
        public int id;
        public int[] claim;
    }

    public class CfgTeamMemberContractAttitude : EMData
    {
        public int id;
        public List<string> attitude;
        public List<List<int>> satisfaction;
    }

    public class CfgTeamMemberConversation : EMData
    {
        public int id;
        public string[] joinTeam;
        public string[] retire;
        public string[] terminate;
        public string[] injure;
        public string[] rest;
        public string[] contract;
    }

    public class CfgTeamMemberEnduranceMorale : EMData
    {
        public int id;
        public int endurance;
        public int morale;
    }

    public class CfgFreeMemberSeekPool : EMData
    {
        public int id;
        public EMGameType game;
        public EMDivision division;
        public int level;
        public int knowledge;
        public int[] memberPool;
        public float[] weight;
    }

    public class CfgTeamMemberPotentialClaim : EMData
    {
        public int id;
        public int ID1;
        public EMTeamMemberClaimDifficultyType difficulty1;
        public int potential1;
        public int ID2;
        public EMTeamMemberClaimDifficultyType difficulty2;
        public int potential2;
        public int ID3;
        public EMTeamMemberClaimDifficultyType difficulty3;
        public int potential3;

        public class PotentialClaim
        {
            public int id;
            public EMTeamMemberClaimDifficultyType difficulty;
            public int potential;

            public PotentialClaim(int id, EMTeamMemberClaimDifficultyType difficulty, int potential)
            {
                this.id = id;
                this.difficulty = difficulty;
                this.potential = potential;
            }
        }

        private List<PotentialClaim> _potentialClaim;

        public List<PotentialClaim> GetPotentialClaim()
        {
            if(null == _potentialClaim)
            {
                _potentialClaim = new List<PotentialClaim>();
                if (difficulty1 != EMTeamMemberClaimDifficultyType.Undefined)
                    _potentialClaim.Add(new PotentialClaim(ID1, difficulty1, potential1));
                if (difficulty2 != EMTeamMemberClaimDifficultyType.Undefined)
                    _potentialClaim.Add(new PotentialClaim(ID2, difficulty2, potential2));
                if (difficulty3 != EMTeamMemberClaimDifficultyType.Undefined)
                    _potentialClaim.Add(new PotentialClaim(ID3, difficulty3, potential3));
            }
            return _potentialClaim;
        }
    }

    public class CfgMobaInitialHeroPool : EMData
    {
        public int id;
        public string stringID;
        public string[] skillPool;
    }

    public class CfgMobaInitialHeroSkillPool : EMData
    {
        public int id;
        public string stringID;
        public string[] skill;
        public int[] num;
        public int[] level;
    }

    public class CfgTeamMemberExtraPotential: EMData
    {
        public EMCupType cupLevel;
        public float star;
        public float starMax;
        public float potentialAdd;
        public float cost;
        public float morale;
    }

    //public class CfgMobaInitialUnderstandPool : EMData
    //{
    //    public int id;
    //    public string stringID;
    //    public string[] understand;
    //}

    public List<TeamMemberAbilityAging> _abilityAging;
    public List<CfgRetireEffectAge> _cfgRetireEffectAge;
    public List<CfgRetireEffectSalary> _cfgRetireEffectSalary;
    public List<CfgContractAttitude> _cfgContractAttitude;

    private List<CfgFreeMemberRandom> _cfgFreeMemberRandom;
    private Dictionary<int, CfgPlayerMemberRandom> _cfgPlayerMemberRandom;
    private List<CfgContractParam> _cfgContractParam;

    private Dictionary<string, CfgTeamMemberCharacterPool> _cfgTeamMemberCharacterPool;
    private List<int> _allTeamMemberCharacteristicGroup;
    private Dictionary<int, CfgTeamMemberCharacteristic> _cfgTeamMemberCharacteristic;
    private Dictionary<int, CfgTeamMemberEffect> _cfgTeamMemberEffect;
    private Dictionary<int, CfgTeamMemberClaim> _cfgTeamMemberClaim;
    private Dictionary<int, CfgTeamMemberTeamClaim> _cfgTeamMemberTeamClaim;
    private Dictionary<int, CfgTeamMemberConversation> _cfgTeamMemberConversation;
    private Dictionary<int, CfgTeamMemberContractAttitude> _cfgTeamMemberContractAttitude;
    private List<CfgTeamMemberEnduranceMorale> _cfgTeamMemberEnduranceMorale;

    private List<CfgFreeMemberSeekPool> _cfgFreeMemberSeekPool;

    private Dictionary<int, CfgTeamMemberPotentialClaim> _cfgTeamMemberPotentialClaim;

    //private Dictionary<int, CfgMobaInitialUnderstandPool> _cfgMobaInitialUnderstandPool;
    private Dictionary<int, CfgMobaInitialHeroPool> _cfgMobaInitialHeroPool;
    private Dictionary<int, CfgMobaInitialHeroSkillPool> _cfgMobaInitialHeroSkillPool;


    private List<CfgTeamMemberExtraPotential> _cfgMemberrExtraPotential;

    void LoadTeamMemberAbilityAgingCfg()
    {
        LuaManager.Instance.DoFile("CfgTeamMember.lua");
        _cfgFreeMemberRandom = new List<CfgFreeMemberRandom>();
        LuaDictTable dic = GetTable("CfgFreeMemberRandom").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable valueTable = item.Value as LuaTable;
            CfgFreeMemberRandom data = new CfgFreeMemberRandom();
            data.LoadCfg(valueTable);
            _cfgFreeMemberRandom.Add(data);
        }

        _cfgMemberrExtraPotential = new List<CfgTeamMemberExtraPotential>();
        dic = GetTable("CfgTeamMemberExtraPotential").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable valueTable = item.Value as LuaTable;
            CfgTeamMemberExtraPotential data = new CfgTeamMemberExtraPotential();
            data.LoadCfg(valueTable);
            _cfgMemberrExtraPotential.Add(data);
        }


        _cfgPlayerMemberRandom = new Dictionary<int, CfgPlayerMemberRandom>();
        dic = GetTable("CfgPlayerMemberRandom").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable t = item.Value as LuaTable;
            CfgPlayerMemberRandom cfg = new CfgPlayerMemberRandom();
            cfg.LoadCfg(t);
            _cfgPlayerMemberRandom.Add(cfg.id, cfg);
        }

        _abilityAging = new List<TeamMemberAbilityAging>();
        LuaTable luaTable = LuaManager.Instance.GetTable("CfgAbilityAging");
        for (int id = 1; id <= luaTable.Length; id++)
        {
            LuaTable valueTable = luaTable[id] as LuaTable;
            TeamMemberAbilityAging data = new TeamMemberAbilityAging();
            data.LoadCfg(valueTable);
            _abilityAging.Add(data);
        }

        _cfgRetireEffectAge = new List<CfgRetireEffectAge>();
        luaTable = LuaManager.Instance.GetTable("CfgRetireEffectAge");
        for (int id = 1; id <= luaTable.Length; id++)
        {
            LuaTable valueTable = luaTable[id] as LuaTable;
            CfgRetireEffectAge data = new CfgRetireEffectAge();
            data.LoadCfg(valueTable);
            _cfgRetireEffectAge.Add(data);
        }

        _cfgRetireEffectSalary = new List<CfgRetireEffectSalary>();
        luaTable = LuaManager.Instance.GetTable("CfgRetireEffectSalary");
        for (int id = 1; id <= luaTable.Length; id++)
        {
            LuaTable valueTable = luaTable[id] as LuaTable;
            CfgRetireEffectSalary data = new CfgRetireEffectSalary();
            data.LoadCfg(valueTable);
            _cfgRetireEffectSalary.Add(data);
        }

        _cfgContractAttitude = new List<CfgContractAttitude>();
        luaTable = LuaManager.Instance.GetTable("CfgContractAttitude");
        for (int id = 1; id <= luaTable.Length; id++)
        {
            LuaTable valueTable = luaTable[id] as LuaTable;
            CfgContractAttitude data = new CfgContractAttitude();
            data.LoadCfg(valueTable);
            _cfgContractAttitude.Add(data);
        }

        _cfgContractParam = new List<CfgContractParam>();
        luaTable = LuaManager.Instance.GetTable("CfgContractParam");
        for (int id = 1; id <= luaTable.Length; id++)
        {
            LuaTable valueTable = luaTable[id] as LuaTable;
            CfgContractParam data = new CfgContractParam();
            data.LoadCfg(valueTable);
            _cfgContractParam.Add(data);
        }

        _cfgTeamMemberCharacterPool = new Dictionary<string, CfgTeamMemberCharacterPool>();
        dic = GetTable("CfgTeamMemberCharacterPool").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable t = item.Value as LuaTable;
            CfgTeamMemberCharacterPool cfg = new CfgTeamMemberCharacterPool();
            cfg.LoadCfg(t);
            _cfgTeamMemberCharacterPool.Add(cfg.stringID, cfg);
        }

        _allTeamMemberCharacteristicGroup = new List<int>();

        _cfgTeamMemberCharacteristic = new Dictionary<int, CfgTeamMemberCharacteristic>();
        dic = GetTable("CfgTeamMemberCharacteristic").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable t = item.Value as LuaTable;
            CfgTeamMemberCharacteristic cfg = new CfgTeamMemberCharacteristic();
            cfg.LoadCfg(t);
            _cfgTeamMemberCharacteristic.Add(cfg.id, cfg);
            if (!_allTeamMemberCharacteristicGroup.Contains(cfg.group))
                _allTeamMemberCharacteristicGroup.Add(cfg.group);
        }

        _cfgTeamMemberEffect = new Dictionary<int, CfgTeamMemberEffect>();
        dic = GetTable("CfgTeamMemberEffect").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable t = item.Value as LuaTable;
            CfgTeamMemberEffect cfg = new CfgTeamMemberEffect();
            cfg.LoadCfg(t);
            _cfgTeamMemberEffect.Add(cfg.id, cfg);
        }

        _cfgTeamMemberTeamClaim = new Dictionary<int, CfgTeamMemberTeamClaim>();
        dic = GetTable("CfgTeamMemberTeamClaim").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable t = item.Value as LuaTable;
            CfgTeamMemberTeamClaim cfg = new CfgTeamMemberTeamClaim();
            cfg.LoadCfg(t);
            _cfgTeamMemberTeamClaim.Add(cfg.id, cfg);
        }

        _cfgTeamMemberContractAttitude = new Dictionary<int, CfgTeamMemberContractAttitude>();
        dic = GetTable("CfgTeamMemberContractAttitude").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable t = item.Value as LuaTable;
            CfgTeamMemberContractAttitude cfg = new CfgTeamMemberContractAttitude();
            cfg.id = Convert.ToInt32(t["id"].ToString());
            cfg.attitude = new List<string>();
            cfg.satisfaction = new List<List<int>>();
            for (int i = 1; i <= 7; i++) //Warning 暂时只有7个选项 选项数量变动时这里也要变动
            {
                string attitude = t["clause" + i + "Attitude"].ToString();
                cfg.attitude.Add(attitude);
                List<int> satisfaction = new List<int>();
                object[] s = (t["clause" + i + "Satisfaction"] as LuaTable).ToArray();
                for (int j = 0; j < s.Length; j++)
                {
                    satisfaction.Add((int)((double)s[j]));
                }
                cfg.satisfaction.Add(satisfaction);
            }
            _cfgTeamMemberContractAttitude.Add(cfg.id, cfg);
        }

        _cfgTeamMemberConversation = new Dictionary<int, CfgTeamMemberConversation>();
        dic = GetTable("CfgTeamMemberConversation").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable t = item.Value as LuaTable;
            CfgTeamMemberConversation cfg = new CfgTeamMemberConversation();
            cfg.LoadCfg(t);
            _cfgTeamMemberConversation.Add(cfg.id, cfg);
        }

        _cfgTeamMemberEnduranceMorale = new List<CfgTeamMemberEnduranceMorale>();
        luaTable = LuaManager.Instance.GetTable("CfgTeamMemberEnduranceMorale");
        for (int id = 1; id <= luaTable.Length; id++)
        {
            LuaTable valueTable = luaTable[id] as LuaTable;
            CfgTeamMemberEnduranceMorale data = new CfgTeamMemberEnduranceMorale();
            data.LoadCfg(valueTable);
            _cfgTeamMemberEnduranceMorale.Add(data);
        }

        _cfgFreeMemberSeekPool = new List<CfgFreeMemberSeekPool>();
        dic = GetTable("CfgFreeMemberSeekPool").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable t = item.Value as LuaTable;
            CfgFreeMemberSeekPool cfg = new CfgFreeMemberSeekPool();
            cfg.LoadCfg(t);
            _cfgFreeMemberSeekPool.Add(cfg);
        }

        _cfgTeamMemberPotentialClaim = new Dictionary<int, CfgTeamMemberPotentialClaim>();
        dic = GetTable("CfgTeamMemberPotentialClaim").ToDictTable();
        foreach(var item in dic)
        {
            LuaTable t = item.Value as LuaTable;
            CfgTeamMemberPotentialClaim cfg = new CfgTeamMemberPotentialClaim();
            cfg.LoadCfg(t);
            _cfgTeamMemberPotentialClaim.Add(cfg.id, cfg);
        }

        //_cfgMobaInitialUnderstandPool = new Dictionary<int, CfgMobaInitialUnderstandPool>();
        //dic = GetTable("CfgMobaInitialUnderstandPool").ToDictTable();
        //foreach (var item in dic)
        //{
        //    CfgMobaInitialUnderstandPool cfg = new CfgMobaInitialUnderstandPool();
        //    cfg.LoadCfg(item.Value as LuaTable);
        //    _cfgMobaInitialUnderstandPool.Add(cfg.id, cfg);
        //}

        _cfgMobaInitialHeroPool = new Dictionary<int, CfgMobaInitialHeroPool>();
        dic = GetTable("CfgMobaInitialHeroPool").ToDictTable();
        foreach (var item in dic)
        {
            CfgMobaInitialHeroPool cfg = new CfgMobaInitialHeroPool();
            cfg.LoadCfg(item.Value as LuaTable);
            _cfgMobaInitialHeroPool.Add(cfg.id, cfg);
        }

        _cfgMobaInitialHeroSkillPool = new Dictionary<int, CfgMobaInitialHeroSkillPool>();
        dic = GetTable("CfgMobaInitialHeroSkillPool").ToDictTable();
        foreach (var item in dic)
        {
            CfgMobaInitialHeroSkillPool cfg = new CfgMobaInitialHeroSkillPool();
            cfg.LoadCfg(item.Value as LuaTable);
            _cfgMobaInitialHeroSkillPool.Add(cfg.id, cfg);
        }


        luaTable.Dispose(true);
        dic.Dispose();
    }

    void LoadTeamMemberClaim()
    {
        LuaManager.Instance.DoFile("CfgTeamMemberClaim.lua");

        _cfgTeamMemberClaim = new Dictionary<int, CfgTeamMemberClaim>();
        LuaDictTable dic = GetTable("CfgTeamMemberClaim").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable t = item.Value as LuaTable;
            CfgTeamMemberClaim cfg = new CfgTeamMemberClaim();
            cfg.LoadCfg(t);
            _cfgTeamMemberClaim.Add(cfg.id, cfg);
        }
    }

    public List<CfgFreeMemberRandom> GetFreeCfgTeamMember(EMGameType type, int level)
    {
        List<CfgFreeMemberRandom> result = new List<CfgFreeMemberRandom>();
        for (int i = 0; i < _cfgFreeMemberRandom.Count; i++)
        {
            if(_cfgFreeMemberRandom[i].leagueLevel == level && _cfgFreeMemberRandom[i].game.Equals(type.ToString()))
            {
                result.Add(_cfgFreeMemberRandom[i]);
            }
        }
        return result;
    }

    public List<CfgPlayerMemberRandom> GetCfgPlayerMemberRandom(EMGameType game, EMDivision division, int level)
    {
        List<CfgPlayerMemberRandom> reslut = new List<CfgPlayerMemberRandom>();
        foreach (var item in _cfgPlayerMemberRandom)
        {
            if (item.Value.game == game && item.Value.division == division && item.Value.leagueLevel == level)
                reslut.Add(item.Value);
        }
        return reslut;
    }

    public TeamMemberAbilityAging GetTeamMemberAbilityAging(int age)
    {
        if (age < _abilityAging[0].age)
            return null;

        if (age > _abilityAging[_abilityAging.Count - 1].age)
            return _abilityAging[_abilityAging.Count - 1];

        for (int i = 0; i < _abilityAging.Count; i++)
        {
            if (_abilityAging[i].age == age)
                return _abilityAging[i];
        }

        return null;
    }

    public CfgContractAttitude GetConctractAttitude(float percent)
    {
        for (int i = 0; i < _cfgContractAttitude.Count; i++)
        {
            if(percent <= _cfgContractAttitude[i].condition)
            {
                return _cfgContractAttitude[i];
            }
        }
        return _cfgContractAttitude[_cfgContractAttitude.Count - 1];
    }

    /// <summary>
    /// 得到杯赛冠军的额外奖励
    /// </summary>
    /// <returns></returns>
    public CfgTeamMemberExtraPotential GetPlayerExtraPotential(EMCupType cupType,float playerStar,out float morale)
    {
        morale = 0;
        foreach (var item in _cfgMemberrExtraPotential)
        {
            if(item.cupLevel == cupType)
            {
                morale = item.morale;

                if (playerStar >= item.star && playerStar <= item.starMax)
                    return item;
            }
        }
        return null;
    }


    /// <summary>
    /// index:0薪水1时长2违约金3签约金4比赛奖金5赛季奖金
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public float[] GetContractSelection(int index)
    {
        return _cfgContractParam[index].selection;
    }

    /// <summary>
    /// 获取offer真实价值
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public float GetContractOfferRealValue(ContractPlayerData data)
    {
        return (data.salary * data.seasons * 6 + data.signOnFee * _cfgContractParam[3].weight + data.matchBonus * _cfgContractParam[4].weight + data.seasonBonus * _cfgContractParam[5].weight) / (data.seasons * 6);
    }

    public CfgTeamMemberCharacterPool GetTeamMemberCharacterPool(string id)
    {
        CfgTeamMemberCharacterPool pool;
        if (_cfgTeamMemberCharacterPool.TryGetValue(id, out pool))
            return pool;

        Utility.LogError("Cannot find " + id + " in CfgTeamMemberCharacterPool");
        return null;
    }

    /// <summary>
    /// 获取除了指定的特性组外其他的所有特性组
    /// </summary>
    /// <param name="nowGroup"></param>
    /// <returns></returns>
    public List<int> GetOtherTeamMemberCharacteristicGroup(int[] nowGroup)
    {
        List<int> result = new List<int>();
        foreach (var item in _allTeamMemberCharacteristicGroup)
        {
            if(!nowGroup.Contains(item))
            {
                result.Add(item);
            }
        }

        return result;
    }

    public CfgTeamMemberCharacteristic GetTeamMemberCharacteristic(int id)
    {
        CfgTeamMemberCharacteristic characteristic;
        if (_cfgTeamMemberCharacteristic.TryGetValue(id, out characteristic))
            return characteristic;

        Utility.LogError("Cannot find " + id + " in CfgTeamMemberCharacteristic");
        return null;
    }

    public List<CfgTeamMemberCharacteristic> GetTeamMemberCharacteristicsByGroup(int group)
    {
        List<CfgTeamMemberCharacteristic> result = new List<CfgTeamMemberCharacteristic>();
        foreach (var item in _cfgTeamMemberCharacteristic)
        {
            if (item.Value.group == group)
                result.Add(item.Value);
        }

        return result;
    }

    public CfgTeamMemberCharacteristic GetRandomTeamMemberCharacteristicByGroup(int group, System.Random random)
    {
        List<CfgTeamMemberCharacteristic> result = GetTeamMemberCharacteristicsByGroup(group);
        if (result.Count == 0)
            return null;
        return result[Utility.Random(random, 0, result.Count)];
    }

    public CfgTeamMemberEffect GetCharacterEffect(int id)
    {
        CfgTeamMemberEffect effect;
        if (_cfgTeamMemberEffect.TryGetValue(id, out effect))
            return effect;
        return null;
    }

    /// <summary>
    /// 获取选手要求信息
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public CfgTeamMemberClaim GetTeamMemberClaim(int id)
    {
        CfgTeamMemberClaim claim;
        if (_cfgTeamMemberClaim.TryGetValue(id, out claim))
            return claim;

        return null;
    }

    /// <summary>
    /// 根据难度获取一组选手要求id
    /// </summary>
    /// <param name="difficulty"></param>
    /// <returns></returns>
    public List<int> GetTeamMemberClaimIDByDifficulty(EMTeamMemberClaimDifficultyType difficulty,string[] position,EMGameType gameType)
    {
        List<int> result = new List<int>();

        foreach (var item in _cfgTeamMemberClaim)
        {
            if (item.Value.difficultyType == difficulty)
            {
                if(gameType == EMGameType.MOBA && item.Value.mobaPosition!=null && item.Value.mobaPosition.Length>0)
                {
                    string[] contain =  item.Value.mobaPosition.Intersect(position).ToArray() ;
                    if (contain != null && contain.Length > 0)
                        result.Add(item.Key);
                }
                else if (gameType == EMGameType.FPS && item.Value.fpsPosition != null && item.Value.fpsPosition.Length > 0)
                {
                    string[] contain = item.Value.fpsPosition.Intersect(position).ToArray();
                    if (contain != null && contain.Length > 0)
                        result.Add(item.Key);
                }
                else
                {
                    result.Add(item.Key);
                }  
            }   
        }

        return result;
    }

    /// <summary>
    /// 获取选手合同要求
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public int[] GetTeamMemberTeamClaim(int id)
    {
        CfgTeamMemberTeamClaim contract;
        if(_cfgTeamMemberTeamClaim.TryGetValue(id, out contract))
        {
            return contract.claim;
        }

        return null;
    }

    public CfgTeamMemberContractAttitude GetTeamMemberContractClauseAttitude(int id)
    {
        CfgTeamMemberContractAttitude attitude;
        if(_cfgTeamMemberContractAttitude.TryGetValue(id, out attitude))
        {
            return attitude;
        }
        return null;
    }

    public enum ConversationType
    {
        JoinTeam,
        Retire,
        Terminate,
        Injure,
        Rest,
        Contract,
    }

    public string GetTeamMemberConversation(int conversationID, ConversationType type)
    {
        CfgTeamMemberConversation conversation;
        if (_cfgTeamMemberConversation.TryGetValue(conversationID, out conversation))
        {
            switch (type)
            {
                case ConversationType.JoinTeam:
                    return conversation.joinTeam[Utility.Random(GameManager.Instance._random, 0, conversation.joinTeam.Length)];
                case ConversationType.Retire:
                    return conversation.retire[Utility.Random(GameManager.Instance._random, 0, conversation.retire.Length)];
                case ConversationType.Terminate:
                    return conversation.terminate[Utility.Random(GameManager.Instance._random, 0, conversation.terminate.Length)];
                case ConversationType.Injure:
                    return conversation.injure[Utility.Random(GameManager.Instance._random, 0, conversation.injure.Length)];
                case ConversationType.Rest:
                    return conversation.rest[Utility.Random(GameManager.Instance._random, 0, conversation.rest.Length)];
                case ConversationType.Contract:
                    return conversation.contract[Utility.Random(GameManager.Instance._random, 0, conversation.contract.Length)];
            }
        }

        return "";
    }

    public int GetEnduranceMorale(int endurance)
    {
        for (int i = 0; i < _cfgTeamMemberEnduranceMorale.Count; i++)
        {
            if(endurance > _cfgTeamMemberEnduranceMorale[i].endurance)
            {
                return _cfgTeamMemberEnduranceMorale[i].morale;
            }
        }

        return 0;
    }

    public List<CfgFreeMemberSeekPool> GetObserverFreeMemberPool(EMStaffObserver observer)
    {
        List<CfgFreeMemberSeekPool> result = new List<CfgFreeMemberSeekPool>();

        foreach (var item in _cfgFreeMemberSeekPool)
        {
            if (observer.IsFreeMemberPoolAvaliable(item))
                result.Add(item);
        }
        return result;
    }

    public CfgTeamMemberPotentialClaim GetTeamMemberPotentialClaim(int id)
    {
        CfgTeamMemberPotentialClaim cfg = null;
        _cfgTeamMemberPotentialClaim.TryGetValue(id, out cfg);
        return cfg;
    }

    public CfgMobaInitialHeroPool GetCfgMobaInitialHeroPool(string stringID)
    {
        CfgMobaInitialHeroPool result = null;
        foreach (var item in _cfgMobaInitialHeroPool)
        {
            if (item.Value.stringID.Equals(stringID))
            {
                result = item.Value;
                break;
            }
        }

        if (null == result)
            Utility.LogError("Cann't find CfgMobaInitialHeroPool stringID : " + stringID);
        return result;
    }

    public CfgMobaInitialHeroSkillPool GetCfgMobaInitialHeroSkillPool(int id)
    {
        CfgMobaInitialHeroSkillPool result = null;
        if(!_cfgMobaInitialHeroSkillPool.TryGetValue(id, out result))
        {
            Utility.LogError("Cann't find CfgMobaInitialHeroSkillPool id : " + id);
        }
        return result;
    }

    public CfgMobaInitialHeroSkillPool GetCfgMobaInitialHeroSkillPool(string stringID)
    {
        CfgMobaInitialHeroSkillPool result = null;
        foreach(var item in _cfgMobaInitialHeroSkillPool)
        {
            if(item.Value.stringID.Equals(stringID))
            {
                result = item.Value;
                break;
            }
        }

        if(null == result)
            Utility.LogError("Cann't find CfgMobaInitialHeroSkillPool stringID : " + stringID);
        return result;
    }

    //public CfgMobaInitialUnderstandPool GetCfgMobaInitialUnderstandPool(int id)
    //{
    //    CfgMobaInitialUnderstandPool result = null;
    //    if(!_cfgMobaInitialUnderstandPool.TryGetValue(id, out result))
    //    {
    //        Utility.LogError("Cann't find CfgMobaInitialUnderstandPool id : " + id);
    //    }
    //    return result;
    //}

    //public CfgMobaInitialUnderstandPool GetCfgMobaInitialUnderstandPool(string stringID)
    //{
    //    CfgMobaInitialUnderstandPool result = null;
    //    foreach (var item in _cfgMobaInitialUnderstandPool)
    //    {
    //        if (item.Value.stringID.Equals(stringID))
    //        {
    //            result = item.Value;
    //            break;
    //        }
    //    }

    //    if (null == result)
    //        Utility.LogError("Cann't find CfgMobaInitialUnderstandPool stringID : " + stringID);
    //    return result;
    //}

    #endregion


    #region 提示

    [Serializable]
    public class UITipsStruct : EMData
    {
        public int id;
        public string icon;
        public string title;
        public string content;
    }

    public Dictionary<int, UITipsStruct> _tips;

    void LoadTipCfg()
    {
        _tips = new Dictionary<int, UITipsStruct>();
        LuaManager.Instance.DoFile("CfgTips.lua");
        LuaDictTable luaTable = LuaManager.Instance.GetTable("CfgTips").ToDictTable();
        foreach (var t in luaTable)
        {
            LuaTable valueTable = t.Value as LuaTable;
            UITipsStruct data = new UITipsStruct();
            data.LoadCfg(valueTable);
            _tips.Add(data.id,data);
        }
    }

    public UITipsStruct GetTips(int key)
    {
        if (_tips.ContainsKey(key))
            return _tips[key];
        return null;
    }

    #endregion

    #region 引导
    void LoadTutorialCfg()
    {
        DoFile("CfgTutorial.lua");
    }
    #endregion

    #region FPS Weapon

    public class WeaponBodyDamage : EMData
    {
        public EMWeaponBodyDamage BodyParts;
        public float DamageRaido;
    }

    public Dictionary<EMWeapon, CSWeapon.CSWeaponData> _weaponDic;
    private Dictionary<EMWeaponBodyDamage,WeaponBodyDamage> _bodyDamage;

    void LoadWeaponCfg()
    {
        DoFile("CfgWeapon.lua");

        _weaponDic = new Dictionary<EMWeapon, CSWeapon.CSWeaponData>();
        LuaDictTable luaTable = GetTable("CfgWeapon").ToDictTable();
        foreach (var item in luaTable)
        {
            CSWeapon.CSWeaponData weapon = new CSWeapon.CSWeaponData();
            weapon.LoadCfg(item.Value as LuaTable);
            _weaponDic.Add(weapon.name, weapon);
        }

        _bodyDamage = new Dictionary<EMWeaponBodyDamage, WeaponBodyDamage>();
        luaTable = GetTable("CfgWeaponBodyDamage").ToDictTable();
        foreach (var item in luaTable)
        {
            WeaponBodyDamage damage = new WeaponBodyDamage();
            damage.LoadCfg(item.Value as LuaTable);
            _bodyDamage.Add(damage.BodyParts,damage);
        }
    }

    public WeaponBodyDamage GetBodyDamage(EMWeaponBodyDamage body)
    {
        return _bodyDamage[body];
    }

    #endregion

    #region Event

    [Serializable]
    public class CfgEvent : EMData
    {
        [Serializable]
        public class Condition
        {
            public EMEventCondition condition;
            public List<string> para;
        }

        [Serializable]
        public class Effect
        {
            public EMEventEffect effect;
            public List<string> para;
        }

        public EMEventID id;
        public string name;
        public string content;
        public EMEventType type;
        public List<string> conditionparastr;
        public List<Condition> conditions;

  
        public float probability;
        public int cooldown;
        public string[] option;
        public List<List<string>> effectparastr;
        public List<List<Effect>> effects;

        public List<string> immediateEffectParamStr;
        public List<Effect> immediateEffects;

        public int shareCD;

        public List<Effect> GetEffect(int optionIndex)
        {
            if (effects.Count <= optionIndex)
                return null;

            return effects[optionIndex];
        }
    }

    public Dictionary<EMEventID, CfgEvent> _cfgEvents;

    void LoadEventCfg()
    {
        DoFile("CfgEvent.lua");

        _cfgEvents = new Dictionary<EMEventID, CfgEvent>();
        LuaDictTable luatable = GetTable("CfgEvent").ToDictTable();
        foreach (var t in luatable)
        {
            LuaTable tableValue = t.Value as LuaTable;
            CfgEvent data = new CfgEvent();
            data.LoadCfg(tableValue);

            object[] array = (tableValue["condition"] as LuaTable).ToArray();
            data.conditionparastr = new List<string>();
            for (int i = 0; i < array.Length; i++)
            {
                data.conditionparastr.Add(array[i].ToString());
            }

            data.conditions = new List<CfgEvent.Condition>();
            for (int i = 0; i < data.conditionparastr.Count; i++)
            {
                string[] str = data.conditionparastr[i].Split('_');
                CfgEvent.Condition c = new CfgEvent.Condition();

                if (!Enum.IsDefined(typeof(EMEventCondition), str[0]))
                {
                    Utility.LogError(str[0] + " is not EMEventCondition!");
                    continue;
                }

                c.condition = (EMEventCondition)Enum.Parse(typeof(EMEventCondition), str[0]);
                c.para = new List<string>();
                for (int j = 1; j < str.Length; j++)
                {
                    c.para.Add(str[j]);
                }
                data.conditions.Add(c);
            }

            array = (tableValue["effect"] as LuaTable).ToArray();
            data.effectparastr = new List<List<string>>();
            for (int i = 0; i < array.Length; i++)
            {
                object[] table = (array[i] as LuaTable).ToArray();
                List<string> value = new List<string>();
                for (int j = 0; j < table.Length; j++)
                {
                    value.Add(table[j].ToString());
                }
                data.effectparastr.Add(value);
            }
            data.effects = new List<List<CfgEvent.Effect>>();
            for (int i = 0; i < data.effectparastr.Count; i++)
            {
                List<CfgEvent.Effect> ef = new List<CfgEvent.Effect>();
                for (int j = 0; j < data.effectparastr[i].Count; j++)
                {
                    string[] str = data.effectparastr[i][j].Split('_');

                    if (!Enum.IsDefined(typeof(EMEventEffect), str[0]))
                    {
                        Utility.LogError(str[0] + " is not EMEventEffect!");
                        continue;
                    }

                    CfgEvent.Effect e = new CfgEvent.Effect();
                    e.effect = (EMEventEffect)Enum.Parse(typeof(EMEventEffect), str[0]);
                    e.para = new List<string>();

                    for (int k = 1; k < str.Length; k++)
                    {
                        e.para.Add(str[k]);
                    }
                    ef.Add(e);
                }

                data.effects.Add(ef);
            }

            data.immediateEffectParamStr = new List<string>();
            array = (tableValue["immediateEffect"] as LuaTable).ToArray();
            for (int i = 0; i < array.Length; i++)
            {
                data.immediateEffectParamStr.Add(array[i].ToString());
            }

            data.immediateEffects = new List<CfgEvent.Effect>();
            for (int i = 0; i < data.immediateEffectParamStr.Count; i++)
            {
                string[] str = data.immediateEffectParamStr[i].Split('_');

                if (!Enum.IsDefined(typeof(EMEventEffect), str[0]))
                {
                    Utility.LogError(str[0] + " is not EMEventEffect!");
                    continue;
                }

                CfgEvent.Effect e = new CfgEvent.Effect();
                e.effect = (EMEventEffect)Enum.Parse(typeof(EMEventEffect), str[0]);
                e.para = new List<string>();

                for (int k = 1; k < str.Length; k++)
                {
                    e.para.Add(str[k]);
                }
                data.immediateEffects.Add(e);
            }

            _cfgEvents.Add(data.id, data);
        }
    }

    public CfgEvent GetCfgEvent(EMEventID id)
    {
        if (_cfgEvents.ContainsKey(id))
            return _cfgEvents[id];
        return null;
    }

    public List<CfgEvent> GetCfgEventShareCD(CfgEvent e)
    {
        List<CfgEvent> result = new List<CfgEvent>();
        if (e.shareCD != 0)
        {
            foreach (var item in _cfgEvents)
            {
                if (item.Key != e.id && item.Value.shareCD == e.shareCD)
                {
                    result.Add(item.Value);
                }
            }
        }
        return result;
    }

    #endregion

    #region Staff

    public class CfgStaffSkillRandom : EMData
    {
        public int id;
        public int[] param;
    }

    public class CfgStaffFunctionRandom : EMData
    {
        public int id;
        public int[] param;
    }

    public class CfgPlayerStaffRandom : EMData
    {
        public int id;
        public EMGameType game;
        public EMDivision division;
        public int leagueLevel;
        public int[] coach;
        public int[] observer;
    }

    public class CfgStaffRecruit : EMData
    {
        public int id;
        public EMGameType game;
        public EMStaffType type;
        public string name;
        public string description;
        public int unlockWay;
        public int time;
        public int cost;
        public string icon;
        public int[] staffPool;
        public int min;
        public int max;
    }

    public class CfgTeamBuilding : EMData
    {
        public int id;
        public string name;
        public string icon;
        public string description;
        public EMTeamBuildingType type;
        public int[] scope;
        public int[] memberCount;
        public int cost;
        public int time;
        public float effect;
        public float risk;
    }

    public class CfgStaffPositionUnlockClaim : EMData
    {
        public EMStaffType staff;
        public int[] claim;
    }

    private Dictionary<int, CfgStaffSkillRandom> _cfgStaffSkillRandom;
    private Dictionary<int, CfgStaffFunctionRandom> _cfgStaffFunctionRandom;
    private Dictionary<int, CfgTeamBuilding> _cfgTeamBuilding;

    private List<CfgStaffRecruit> _cfgStaffRecruit;
    private Dictionary<int, CfgPlayerStaffRandom> _cfgPlayerStaffRandom;
    private Dictionary<int, CfgTeamMemberContractAttitude> _cfgStaffContractAttitude;
    private Dictionary<EMStaffType, CfgStaffPositionUnlockClaim> _cfgStaffPositionUnlockClaim;

    void LoadStaffCfg()
    {
        DoFile("CfgStaff.lua");

        _cfgStaffSkillRandom = new Dictionary<int, CfgStaffSkillRandom>();
        LuaDictTable table = GetTable("CfgStaffSkillRandom").ToDictTable();
        foreach (var value in table)
        {
            LuaTable t = value.Value as LuaTable;
            CfgStaffSkillRandom cfg = new CfgStaffSkillRandom();
            cfg.LoadCfg(t);
            _cfgStaffSkillRandom.Add(cfg.id, cfg);
        }

        _cfgStaffFunctionRandom = new Dictionary<int, CfgStaffFunctionRandom>();
        table = GetTable("CfgStaffFunctionRandom").ToDictTable();
        foreach (var value in table)
        {
            LuaTable t = value.Value as LuaTable;
            CfgStaffFunctionRandom cfg = new CfgStaffFunctionRandom();
            cfg.LoadCfg(t);
            _cfgStaffFunctionRandom.Add(cfg.id, cfg);
        }

        _cfgStaffRecruit = new List<CfgStaffRecruit>();
        table = GetTable("CfgStaffRecruit").ToDictTable();
        foreach (var value in table)
        {
            LuaTable t = value.Value as LuaTable; 
            CfgStaffRecruit cfg = new CfgStaffRecruit();
            cfg.LoadCfg(t);
            _cfgStaffRecruit.Add(cfg);
        }
        _cfgStaffRecruit.Sort((x, y) => (x.id.CompareTo(y.id)));

        _cfgTeamBuilding = new Dictionary<int, CfgTeamBuilding>();
        table = GetTable("CfgTeamBuilding").ToDictTable();
        foreach (var value in table)
        {
            LuaTable t = value.Value as LuaTable;
            CfgTeamBuilding cfg = new CfgTeamBuilding();
            cfg.LoadCfg(t);
            _cfgTeamBuilding.Add(cfg.id, cfg);
        }

        _cfgStaffContractAttitude = new Dictionary<int, CfgTeamMemberContractAttitude>();
        LuaDictTable dic = GetTable("CfgStaffContractAttitude").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable t = item.Value as LuaTable;
            CfgTeamMemberContractAttitude cfg = new CfgTeamMemberContractAttitude();
            cfg.id = Convert.ToInt32(t["id"].ToString());
            cfg.attitude = new List<string>();
            cfg.satisfaction = new List<List<int>>();
            for (int i = 1; i <= 3; i++) //Warning 暂时只有7个选项 选项数量变动时这里也要变动
            {
                string attitude = t["clause" + i + "Attitude"].ToString();
                cfg.attitude.Add(attitude);
                List<int> satisfaction = new List<int>();
                object[] s = (t["clause" + i + "Satisfaction"] as LuaTable).ToArray();
                for (int j = 0; j < s.Length; j++)
                {
                    satisfaction.Add((int)((double)s[j]));
                }
                cfg.satisfaction.Add(satisfaction);
            }
            _cfgStaffContractAttitude.Add(cfg.id, cfg);
        }

        _cfgStaffPositionUnlockClaim = new Dictionary<EMStaffType, CfgStaffPositionUnlockClaim>();
        dic = GetTable("CfgStaffPositionUnlockClaim").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable t = item.Value as LuaTable;
            CfgStaffPositionUnlockClaim cfg = new CfgStaffPositionUnlockClaim();
            cfg.LoadCfg(t);
            _cfgStaffPositionUnlockClaim.Add(cfg.staff, cfg);
        }

        _cfgPlayerStaffRandom = new Dictionary<int, CfgPlayerStaffRandom>();
        dic = GetTable("CfgPlayerStaffRandom").ToDictTable();
        foreach (var item in dic)
        {
            LuaTable t = item.Value as LuaTable;
            CfgPlayerStaffRandom cfg = new CfgPlayerStaffRandom();
            cfg.LoadCfg(t);
            _cfgPlayerStaffRandom.Add(cfg.id, cfg);
        }


        table.Dispose();
        dic.Dispose();
    }

    public List<int> GetStaffSkillRandom(int id)
    {
        List<int> result = new List<int>();
        if(_cfgStaffSkillRandom.ContainsKey(id))
        {
            int[] skill = _cfgStaffSkillRandom[id].param;
            for (int i = 0; i < skill.Length; i++)
            {
                result.Add(skill[i]);
            }
        }

        return result;
    }

    public List<int> GetStaffFunctionRandom(int id)
    {
        List<int> result = new List<int>();
        if (_cfgStaffFunctionRandom.ContainsKey(id))
        {
            int[] func = _cfgStaffFunctionRandom[id].param;
            for (int i = 0; i < func.Length; i++)
            {
                result.Add(func[i]);
            }
        }

        return result;
    }

    public CfgPlayerStaffRandom GetCfgPlayerStaffRandom(EMGameType game, EMDivision division, int level)
    {
        foreach (var item in _cfgPlayerStaffRandom)
        {
            if (item.Value.game == game && item.Value.division == division && item.Value.leagueLevel == level)
                return item.Value;
        }

        return null;
    }

    public List<CfgStaffRecruit> GetStaffRecruitList(EMGameType game, EMStaffType type)
    {
        List<CfgStaffRecruit> result = new List<CfgStaffRecruit>();
        for (int i = 0; i < _cfgStaffRecruit.Count; i++)
        {
            if(_cfgStaffRecruit[i].game == game && _cfgStaffRecruit[i].type == type)
            {
                result.Add(_cfgStaffRecruit[i]);
            }
        }
        return result;
    }

    public CfgStaffRecruit GetStaffRecruit(int id)
    {
        for (int i = 0; i < _cfgStaffRecruit.Count; i++)
        {
            if (_cfgStaffRecruit[i].id == id)
            {
                return _cfgStaffRecruit[i];
            }
        }
        return null;
    }

    public CfgTeamBuilding GetCfgTeamBuilding(int id)
    {
        CfgTeamBuilding cfg;
        if (_cfgTeamBuilding.TryGetValue(id, out cfg))
            return cfg;
        return null;
    }

    public CfgTeamMemberContractAttitude GetStaffContractClauseAttitude(int id)
    {
        CfgTeamMemberContractAttitude attitude;
        if (_cfgStaffContractAttitude.TryGetValue(id, out attitude))
        {
            return attitude;
        }
        return null;
    }

    public CfgStaffPositionUnlockClaim GetStaffPositionUnlockClaim(EMStaffType staffType)
    {
        CfgStaffPositionUnlockClaim result;
        if (_cfgStaffPositionUnlockClaim.TryGetValue(staffType, out result))
        {
            return result;
        }
        return null;
    }

    #endregion

    #region Custom Player


  
    public class CfgCustomPlayer : EMData
    {
        public int id;
        public EMGameType game;
        public int clubID;
        public string firstName;
        public string lastName;
        public string nickName;
        public string birth;
        public EMNation nation;
        public string region;
        public string customfigure;

        public string position;
        public float[] ability;
        public int potential;
    }


    public List<CfgCustomPlayer> _customPlayers = new List<CfgCustomPlayer>();
    void LoadCustomPlayerCfg()
    {
        DoFile("CfgCustomPlayer.lua");
        _customPlayers = new List<CfgCustomPlayer>();
        LuaDictTable table = GetTable("CfgCustomPlayer").ToDictTable();
        foreach (var value in table)
        {
            LuaTable t = value.Value as LuaTable;
            CfgCustomPlayer cfg = new CfgCustomPlayer();
            cfg.LoadCfg(t);
            _customPlayers.Add(cfg);
        }
    }

    #endregion
}
