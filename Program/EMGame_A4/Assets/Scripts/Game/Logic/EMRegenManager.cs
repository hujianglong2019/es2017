using UnityEngine;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;

//位置，能力权重分布
public class CfgGamePositionRandom : EMData
{
    public string id;
    public string[] position;
    public float[] abilityWeight;
}

public class CfgTeamMemberCommon : EMData
{
    public int abilityLevel;
    public float abilityMin;
    public float abilityMax;
    public float bodyEnduranceMin;
    public float bodyEnduranceMax;
    public float mentalEnduranceMin;
    public float mentalEnduranceMax;
    public float potentialMin;
    public float potentialMax;
}

public class TeamMemberRandomTemplate : EMData
{
    public int id;
    public int abilityLevel;

    public int[] age;
    public string[] nation;
    public string[] region;

    public string[] position;
    public int[] style;
    public int[] styleMin;
    public int[] styleMax;
    public int[] fans;

    public int[] expMax;
    public int[] endurance;
    public float[] personality;
    public string[] characteristic;
    public int[] patience;
    public int[] contractAttitude;
    public int[] teamClaim;
    public int[] upgradeClaim;
    public int[] conversationPool;

    public string[] initialSkillPool;
    //public string[] initialUnderstand;

    public int[] skillLimit;

    public System.Random random;

    public EMTeamMember CreateTeamMemberRandom(EMDivision division, EMGameType gameType, bool bRandom)
    {
        EMTeamMember teamMember = new EMTeamMember();
        ResetTeamMemberRandom(teamMember, division, gameType, bRandom);
        return teamMember;
    }

    public void ResetTeamMemberRandom(EMTeamMember teamMember, EMDivision division, EMGameType gameType, bool bRandom)
    {
        teamMember._data.dataRandomId = id;

        teamMember.freeAgentRecyleTime = UnityEngine.Random.Range(30, 90);//选手生成时随机一个回收时长值

        SetGameType(ref teamMember._data, gameType);

        if (bRandom)
        {
            random = new System.Random(GameManager.Instance._random.Next());
        }
        else
        {
            random = new System.Random(0);
        }

        int positionIndex = SetAbility(ref teamMember);

        if (GameManager.Exists)
        {
            if (division != EMDivision.NONE)
            {
                SetAge(ref teamMember._data);
                SetNation(ref teamMember._data, division);
                SetName(ref teamMember._data);
                SetState(ref teamMember);
                SetID(ref teamMember._data);
            }
            SetFans(ref teamMember._data);
            SetExtroProperty(ref teamMember._data);
            SetMemberSkill(positionIndex, teamMember);
            if (division != EMDivision.NONE)
                teamMember._data.InitData();
        }

        SetStyle(ref teamMember._data);
        
        //生成选手时确定衰减值
        LuaManager.TeamMemberAbilityAging agingCfg = LuaManager.Instance.GetTeamMemberAbilityAging(teamMember.Age);
        if (agingCfg != null)
        {
            teamMember.abilityAging = new float[teamMember._data.abilityNew.Length];
            for (int i = 0; i < teamMember.abilityAging.Length; i++)
            {
                teamMember.abilityAging[i] = Utility.Random(random, agingCfg.min, agingCfg.max);
            }
        }
        else
            teamMember.abilityAging = null;

        teamMember.Reset();
    }

    void SetGameType(ref TeamMemberData data, EMGameType gameType)
    {
        data.game = gameType;
    }

    void SetID(ref TeamMemberData data)
    {
        //int typeMinId = 0;
        //int typeMaxId = 0;
        //int maxId = 0;

        //if (data.game == EMGameType.FPS)
        //{
        //    maxId = 0;
        //    typeMinId = 0;
        //    typeMaxId = 9999;
        //}
        //else if (data.game == EMGameType.MOBA)
        //{
        //    maxId = 10000;
        //    typeMinId = 10000;
        //    typeMaxId = 19999;
        //}

        //if(GameManager.Instance._game._teamMember.Count>0)
        //{
        //    var member = GameManager.Instance._game._teamMember.Where(n => n.Value._data.id >= typeMinId && n.Value._data.id <= typeMaxId).OrderByDescending(x => x.Key).First();
        //    maxId = member.Key;
        //}

        //if (maxId >= typeMaxId)
        //{
        //    DebugManager.DebugError("SetID" + maxId.ToString());
        //}

        //data.id = maxId + 1;
        data.id = GameManager.Instance._game.TeamMemberCount + 1;
        GameManager.Instance._game.TeamMemberCount++;
    }

    void SetName(ref TeamMemberData data)
    {
        data.firstName = GameManager.Instance._game._regenManager.GetTeamMemberFristName(data.nation);
        data.lastName = GameManager.Instance._game._regenManager.GetTeamMemberLastName(data.nation);
        data.nickName = GameManager.Instance._game._regenManager.GetTeamMemberNickname();
        data.figure = GameManager.Instance._game._regenManager.GetTeamMemberHead();

        data.name = data.lastName + " " + data.firstName;
        data.fullname = data.lastName + " '" + data.nickName + "' " + data.firstName;
    }

    void SetFans(ref TeamMemberData data)
    {
        data.fans = Utility.Random(random, fans[0], fans[1]);
    }

    void SetAge(ref TeamMemberData data)
    {
        if (age == null)
        {
            age = new int[2];
            age[0] = 15;
            age[1] = 25;
        }

        int currentAge = Utility.Random(random, age[0], age[1] + 1);
        int birthYear = 2000;
        if (GameManager.Exists)
            birthYear = GameManager.Instance._game.CurrentDate.Year - currentAge;
        int birthMonth = Utility.Random(random, 1, 13);
        int birthDay = 0;
        if (birthMonth == 1 || birthMonth == 3 || birthMonth == 5 || birthMonth == 7 || birthMonth == 8 || birthMonth == 10 || birthMonth == 12)
            birthDay = Utility.Random(random, 1, 32);
        else if (birthMonth == 2)
            birthDay = Utility.Random(random, 1, birthYear % 4 == 0 ? 30 : 29);
        else
            birthDay = Utility.Random(random, 1, 31);

        data.birth = birthYear.ToString() + "." + birthMonth.ToString() + "." + birthDay.ToString();
    }

    void SetNation(ref TeamMemberData data, EMDivision division)
    {
        if (nation != null && nation.Length > 0)
        {
            int index = Utility.Random(random, 0, nation.Length);
            string nstr = nation[index];
            EMNation n = (EMNation)Enum.Parse(typeof(EMNation), nstr);

            EMDivision d = LuaManager.Instance.GetDivision(data.game, n);

            if (d != division)
            {
                nation = null;
                Debug.LogWarning("CfgTeamMemberRandom id = " + data.id.ToString() + " " + n.ToString() + " not in " + division.ToString());
            }
            else
            {
                data.nation = n;

                //region
                if (region != null)
                {
                    int regionIndex = Utility.Random(random, 0, region.Length);
                    string regionStr = region[regionIndex];
                    data.region = regionStr;
                }
                else
                {
                    string[] regions = LuaManager.Instance.GetRegions(data.nation);
                    int regionIndex = Utility.Random(random, 0, regions.Length);
                    string regionStr = regions[regionIndex];
                    data.region = regionStr;
                }
            }
        }

        if (nation == null)
        {
            //nation
            List<EMNation> nations = LuaManager.Instance.GetNations(data.game, division);
            int index = Utility.Random(random, 0, nations.Count);
            data.nation = nations[index];

            //region
            string[] regions = LuaManager.Instance.GetRegions(data.nation);
            int regionIndex = Utility.Random(random, 0, regions.Length);
            string regionStr = regions[regionIndex];
            data.region = regionStr;
        }

    }

    void SetState(ref EMTeamMember member)
    {
        member.BodyFitness = 100;
        member.MentalFitness = 100;
    }

    int SetAbility(ref EMTeamMember member)
    {
        //能力值
        CfgTeamMemberCommon commonData = GameManager.Instance._game._regenManager._teamMemberCommonData[this.abilityLevel];

        //位置
        int positionIndex = UnityEngine.Random.Range(0, this.position.Length);
        string positionName = this.position[positionIndex];

        if (!GameManager.Instance._game._regenManager._positionData.ContainsKey(positionName))
            Utility.LogError(positionName + " is not exist.");

        CfgGamePositionRandom pos = GameManager.Instance._game._regenManager._positionData[positionName];
        member._data.position = new string[pos.position.Length];
        for (int i = 0; i < pos.position.Length; i++)
        {
            member._data.position[i] = pos.position[i];
        }

        member._data.abilityNew = new float[pos.abilityWeight.Length];
        float BaseAblility = UnityEngine.Random.Range(commonData.abilityMin, commonData.abilityMax);

        for (int i = 0; i < pos.abilityWeight.Length; i++)
        {
            member._data.abilityNew[i] = BaseAblility * pos.abilityWeight[i] * UnityEngine.Random.Range(0.9f, 1f);

            if (member._data.abilityNew[i] > 100)
                member._data.abilityNew[i] = 100;
        }

        //潜力
        member._data.potential = (int)UnityEngine.Random.Range(member.OverallAbility / member._data.abilityNew.Length > commonData.potentialMin ? member.OverallAbility / member._data.abilityNew.Length : commonData.potentialMin, commonData.potentialMax) * member._data.abilityNew.Length;
        member._data.bodyEndurance = UnityEngine.Random.Range(commonData.bodyEnduranceMin, commonData.bodyEnduranceMax);
        member._data.mentalEndurance = UnityEngine.Random.Range(commonData.mentalEnduranceMin, commonData.mentalEnduranceMax);

        return positionIndex;
    }

    void SetStyle(ref TeamMemberData data)
    {
        if (style.Length == 0)
            return;

        List<string> stlyes = new List<string>();

        int stylePoolIndex = Utility.Random(random, 0, style.Length);

        int stylesId = this.style[stylePoolIndex];

        LuaTable CfgGameStyleRandomTable = LuaManager.Instance.GetTable("CfgGameStyleRandom");
        LuaTable GameStyleRandomTable = CfgGameStyleRandomTable[stylesId] as LuaTable;
        LuaTable styleTable = GameStyleRandomTable["style"] as LuaTable;

        int minCount = styleMin[Utility.Random(random, 0, styleMin.Length)];
        int maxCount = styleMax[Utility.Random(random, 0, styleMin.Length)];
        int count = Utility.Random(random, minCount, maxCount + 1);

        List<string> currentStyles = new List<string>();

        for (int j = 1; j <= styleTable.Length; j++)
        {
            currentStyles.Add(styleTable[j].ToString());
        }

        for (int j = 0; j < count; j++)
        {
            int styleIndex = Utility.Random(random, 0, currentStyles.Count);
            stlyes.Add(currentStyles[styleIndex]);
            currentStyles.RemoveAt(styleIndex);
        }
 
        data.style = stlyes.ToArray();
    }

    void SetExtroProperty(ref TeamMemberData data)
    {
        data.experienceMax = Utility.Random(random, expMax[0], expMax[1] + 1);
        data.endurance = Utility.Random(random, endurance[0], endurance[1] + 1);
        data.personality = Utility.Random(random, personality[0], personality[1] + 1);
        data.patience = Utility.Random(random, patience[0], patience[1] + 1);
        data.teamClaim = Utility.Clone(LuaManager.Instance.GetTeamMemberTeamClaim(teamClaim[Utility.Random(random, 0, teamClaim.Length)]));
        data.contractAttitude = contractAttitude[Utility.Random(random, 0, contractAttitude.Length)];

        List<int> memberCharacteristics = new List<int>();
        LuaManager.CfgTeamMemberCharacterPool characterPool = LuaManager.Instance.GetTeamMemberCharacterPool(characteristic[Utility.Random(random, 0, characteristic.Length)]);
        if(null != characterPool)
        {
            int targetValue = characterPool.criticalValue;
            int nowValue = 0;
            for (int i = 0; i < characterPool.groupOrder.Length; i++)
            {
                if(characterPool.groupProbability.Length <= i || Utility.RandomValid(random, 0f, 1f, characterPool.groupProbability[i]))
                {
                    LuaManager.CfgTeamMemberCharacteristic c = LuaManager.Instance.GetRandomTeamMemberCharacteristicByGroup(characterPool.groupOrder[i], random);
                    if (null != c && c.value + nowValue <= targetValue)
                    {
                        nowValue += c.value;
                        memberCharacteristics.Add(c.id);
                    }
                }
            }

            List<int> otherGroup = LuaManager.Instance.GetOtherTeamMemberCharacteristicGroup(characterPool.groupOrder);
            for (int i = 0; i < otherGroup.Count; i++)
            {
                LuaManager.CfgTeamMemberCharacteristic c = LuaManager.Instance.GetRandomTeamMemberCharacteristicByGroup(otherGroup[i], random);
                if (null != c && c.value + nowValue <= targetValue)
                {
                    nowValue += c.value;
                    memberCharacteristics.Add(c.id);
                }
            }
        }

        if (memberCharacteristics.Count > 0)
        {
            data.characteristic = new int[memberCharacteristics.Count > 5 ? 5 : memberCharacteristics.Count]; //最多5个特性
            for (int i = 0; i < data.characteristic.Length; i++)
            {
                data.characteristic[i] = memberCharacteristics[i];
            }
        }
        else
        {
            data.characteristic = new int[1] {2 }; //保底有一个按部就班
        }

        int upgrade = upgradeClaim[Utility.Random(random, 0, upgradeClaim.Length)];
        LuaManager.CfgTeamMemberPotentialClaim cfgPotential = LuaManager.Instance.GetTeamMemberPotentialClaim(upgrade);
        if (null == cfgPotential)
        {
            data.upgradeClaim = new int[0];
            data.upgradePotential = new int[0];
            Utility.LogError("Connot find id:" + upgrade + " in CfgTeamMemberPotentialClaim !!!");
        }
        else
        {
            List<LuaManager.CfgTeamMemberPotentialClaim.PotentialClaim> potentialClaim = cfgPotential.GetPotentialClaim();
            data.upgradeClaim = new int[potentialClaim.Count];
            data.upgradePotential = new int[potentialClaim.Count];

            for (int i = 0; i < potentialClaim.Count; i++)
            {
                if(potentialClaim[i].difficulty == EMTeamMemberClaimDifficultyType.Limited)
                {
                    data.upgradeClaim[i] = potentialClaim[i].id;
                }
                else
                {
                    List<int> claims = LuaManager.Instance.GetTeamMemberClaimIDByDifficulty(potentialClaim[i].difficulty, data.position, data.game);

                    if(claims.Count>0)
                        data.upgradeClaim[i] = claims[Utility.Random(random, 0, claims.Count)];
                }

                data.upgradePotential[i] = potentialClaim[i].potential * data.abilityNew.Length; //WARNING 属性条目可能有变化！！！
                if (data.upgradePotential[i] < data.potential) //防止负增长
                    data.upgradePotential[i] = data.potential;
            }
        }

        data.conversationPoolID = conversationPool[Utility.Random(random, 0, conversationPool.Length)];
    }

    public void SetMemberSkill(int positionIndex, EMTeamMember member)
    {
        if (null == random)
            random = GameManager.Instance._random;

        if(null != initialSkillPool && initialSkillPool.Length > 0)
        {
            if(member._data.game == EMGameType.MOBA)
            { 
                if(positionIndex >= initialSkillPool.Length)
                {
                    Utility.LogError("Position And InitialSkillPool 数量不一致! Template ID : " + id);
                    return;
                }

                member.skills.Clear();

                LuaManager.CfgMobaInitialHeroPool heroPool = LuaManager.Instance.GetCfgMobaInitialHeroPool(initialSkillPool[positionIndex]);

                if(null != heroPool && null != heroPool.skillPool)
                {
                    foreach (var c in heroPool.skillPool)
                    {
                        LuaManager.CfgMobaInitialHeroSkillPool cfg = LuaManager.Instance.GetCfgMobaInitialHeroSkillPool(c);
                        if (null != cfg)
                        {
                            int num = Utility.Random(random, cfg.num[0], cfg.num[1] + 1);
                            for (int i = 0; i < num; i++)
                            {
                                string skill = cfg.skill[Utility.Random(random, 0, cfg.skill.Length)];
                                string[] param = skill.Split('_');
                                EMMobaUnderstandType type = (EMMobaUnderstandType)Enum.Parse(typeof(EMMobaUnderstandType), param[0]);
                                EMCharacter character = (EMCharacter)Enum.Parse(typeof(EMCharacter), param[1]);
                                if (type == EMMobaUnderstandType.HeroCharacter)
                                {
                                    int level = Utility.Random(random, cfg.level[0], cfg.level[1] + 1);
                                    if (level > 3) level = 3;
                                    List<EMMobaSkillType> skillTypes = LuaManager.Instance.GetMobaMobaSkillTypeByHeroCharacter(param[1]);
                                    if (skillTypes.Count > 0)
                                    {
                                        EMMobaSkillType skillType = skillTypes[Utility.Random(random, 0, skillTypes.Count)];
                                        List<int> skillEffects = LuaManager.Instance.GetAvaliableSkillEffectBySkillType(skillType);
                                        member.AddSkill(skillType, level, skillEffects[Utility.Random(random, 0, skillEffects.Count)], 0, character);
                                    }
                                }
                                else
                                {
                                    int level = Utility.Random(random, cfg.level[0], cfg.level[1] + 1);
                                    if (level > 5) level = 5;
                                    List<int> heroes = LuaManager.Instance.GetHeroByCharacter(character);
                                    int hero = heroes[Utility.Random(random, 0, heroes.Count)];
                                    List<EMMobaSkillType> skillTypes = LuaManager.Instance.GetMobaMobaSkillTypeByHeroCharacter(param[1]);
                                    if (skillTypes.Count > 0)
                                    {
                                        EMMobaSkillType skillType = skillTypes[Utility.Random(random, 0, skillTypes.Count)];
                                        List<int> skillEffects = LuaManager.Instance.GetAvaliableSkillEffectBySkillType(skillType);
                                        member.AddSkill(skillType, level, skillEffects[Utility.Random(random, 0, skillEffects.Count)], hero, character);
                                    }
                                }
                            }
                        }
                    }
                }
                else
                    Debug.Log(id);
            }
        }

        if (member._data.game == EMGameType.MOBA)
        {
            if (null != skillLimit && skillLimit.Length == 2)
            {
                member._data.skillLimit = Utility.Random(random, skillLimit[0], skillLimit[1] + 1);
            }

            float cost = member.MemberSkillCost;
            if (cost > member._data.skillLimit)
                member._data.skillLimit = (int)cost;
        }
    }
}

public class EMRegenManager
{
    
    public List<string> _clubNames = new List<string>();
    
    public List<string> _clubNameShorts = new List<string>();
    
    public List<string> _teamMemberNicknames = new List<string>();
    
    public Dictionary<string, CfgGamePositionRandom> _positionData = new Dictionary<string, CfgGamePositionRandom>();
    
    public Dictionary<int, CfgTeamMemberCommon> _teamMemberCommonData = new Dictionary<int, CfgTeamMemberCommon>();
    
    public Dictionary<int, TeamMemberRandomTemplate> _teamMemberTemplate = new Dictionary<int, TeamMemberRandomTemplate>();
    
    public Dictionary<int, TeamRandomTemplate> _teamTemplate = new Dictionary<int, TeamRandomTemplate>();

    public Dictionary<int, StaffRandomTemplate> _staffTemplate = new Dictionary<int, StaffRandomTemplate>();
    
    public Dictionary<EMNation, List<string>> _fristName = new Dictionary<EMNation, List<string>>();
    
    public Dictionary<EMNation, List<string>> _lastName = new Dictionary<EMNation, List<string>>();

    public void Start()
    {
        #region 战队，队员和俱乐部 随机配置表

        LuaManager.Instance.DoFile("CfgName.lua");

        _clubNames = LoadClubName();

        _clubNameShorts = LoadClubNameShort();

        _teamMemberNicknames = LoadTeamMemberNickname();

        _fristName = LoadTeamMemberNameFirst();

        _lastName = LoadTeamMemberNameLast();

        _positionData = CreatePositionData();

        _teamMemberCommonData = CreateTeamMemberCommonData();

        _teamMemberTemplate = CreateTemplateTeamMember();

        _teamTemplate = CreateTemplateTeam();

        _staffTemplate = CreateTemplateStaff();

        #endregion
    }

    public static void PotentialClaimReset( TeamMemberRandomTemplate template, ref TeamMemberData data)
    {
        System.Random random = new System.Random();
        int upgrade = template.upgradeClaim[Utility.Random(random, 0, template.upgradeClaim.Length)];
        LuaManager.CfgTeamMemberPotentialClaim cfgPotential = LuaManager.Instance.GetTeamMemberPotentialClaim(upgrade);
        if (null == cfgPotential)
        {
            data.upgradeClaim = new int[0];
            data.upgradePotential = new int[0];
            Utility.LogError("Connot find id:" + upgrade + " in CfgTeamMemberPotentialClaim !!!");
        }
        else
        {
            List<LuaManager.CfgTeamMemberPotentialClaim.PotentialClaim> potentialClaim = cfgPotential.GetPotentialClaim();
            data.upgradeClaim = new int[potentialClaim.Count];
            data.upgradePotential = new int[potentialClaim.Count];

            for (int i = 0; i < potentialClaim.Count; i++)
            {
                if (potentialClaim[i].difficulty == EMTeamMemberClaimDifficultyType.Limited)
                {
                    data.upgradeClaim[i] = potentialClaim[i].id;
                }
                else
                {
                    List<int> claims = LuaManager.Instance.GetTeamMemberClaimIDByDifficulty(potentialClaim[i].difficulty, data.position, data.game);

                    if (claims.Count > 0)
                        data.upgradeClaim[i] = claims[Utility.Random(random, 0, claims.Count)];
                }

                data.upgradePotential[i] = potentialClaim[i].potential * data.abilityNew.Length; //WARNING 属性条目可能有变化！！！
                if (data.upgradePotential[i] < data.potential) //防止负增长
                    data.upgradePotential[i] = data.potential;
            }
        }
    }

    public void Start(EMRegenManager other)
    {
        //_clubNames = Utility.Clone(other._clubNames);

        //_clubNameShorts = Utility.Clone(other._clubNameShorts);

        //_teamMemberNicknames = Utility.Clone(other._clubNameShorts);

        //_fristName = Utility.Clone(other._fristName);

        //_lastName = Utility.Clone(other._lastName);

        //_positionData = Utility.Clone(other._positionData);

        //_teamMemberCommonData = Utility.Clone(other._teamMemberCommonData);

        //_teamMemberTemplate = Utility.Clone(other._teamMemberTemplate);

        //_teamTemplate = Utility.Clone(other._teamTemplate);

        _clubNames = other._clubNames;

        _clubNameShorts = other._clubNames;

        _teamMemberNicknames = other._clubNames;

        _fristName = other._fristName;

        _lastName = other._lastName;

        _positionData = other._positionData;

        _teamMemberCommonData = other._teamMemberCommonData;

        _teamMemberTemplate = other._teamMemberTemplate;

        _teamTemplate = other._teamTemplate;
    }

    #region Load Config

    //player position style
    Dictionary<string, CfgGamePositionRandom> CreatePositionData()
    {
        Dictionary<string, CfgGamePositionRandom> position = new Dictionary<string, CfgGamePositionRandom>();
        LuaDictTable positions = LuaManager.Instance.GetTable("CfgGamePositionRandom").ToDictTable();
        foreach (var member in positions)
        {
            LuaTable memberTable = (LuaTable)member.Value;
            string memberTemplateId = memberTable["id"].ToString();

            CfgGamePositionRandom p = new CfgGamePositionRandom();
            p.LoadCfg(memberTable);
            position.Add(memberTemplateId, p);

            p.abilityWeight = new float[5];
            for(int i=1;i<=5;i++)
            {
                p.abilityWeight[i - 1] = float.Parse(memberTable["a" + i.ToString()].ToString());
            }
        }

        return position;
    }

    Dictionary<int , CfgTeamMemberCommon> CreateTeamMemberCommonData()
    {
        LuaDictTable members = LuaManager.Instance.GetTable("CfgTeamMemberCommon").ToDictTable();

        Dictionary<int, CfgTeamMemberCommon> tp = new Dictionary<int, CfgTeamMemberCommon>();
        foreach (var member in members)
        {
            LuaTable memberTable = (LuaTable)member.Value;
            int memberTemplateId = Convert.ToInt32(memberTable["abilityLevel"]);

            CfgTeamMemberCommon tm = new CfgTeamMemberCommon();
            tm.LoadCfg(memberTable);
            tp.Add(memberTemplateId, tm);
        }

        return tp;
    }

    Dictionary<int, TeamMemberRandomTemplate> CreateTemplateTeamMember()
    {
        LuaDictTable members = LuaManager.Instance.GetTable("CfgTeamMemberRandom").ToDictTable();

        Dictionary<int, TeamMemberRandomTemplate> tp = new Dictionary<int, TeamMemberRandomTemplate>();
        foreach (var member in members)
        {
            LuaTable memberTable = (LuaTable)member.Value;
            int memberTemplateId = Convert.ToInt32(memberTable["id"]);

            TeamMemberRandomTemplate tm = new TeamMemberRandomTemplate();
            tm.LoadCfg(memberTable);
            tp.Add(memberTemplateId, tm);
        }

        return tp;

    }
 
    Dictionary<int, TeamRandomTemplate> CreateTemplateTeam()
    {
        LuaManager.Instance.DoFile("CfgTeamRandom.lua");
        Dictionary<int, TeamRandomTemplate> tp = new Dictionary<int, TeamRandomTemplate>();
        LuaDictTable teams = LuaManager.Instance.GetTable("CfgTeamRandom").ToDictTable();
        foreach (var team in teams)
        {
            LuaTable teamTable = (LuaTable)team.Value;

            int teamTemplateId = Convert.ToInt32(teamTable["id"]);

            TeamRandomTemplate tm = new TeamRandomTemplate();
            tm.LoadCfg(teamTable);
            tp.Add(teamTemplateId, tm);
        }
        return tp;
    }

    public string GetTeamMemberNickname()
    {
        string name;
        int index = Utility.Random(GameManager.Instance._random, 0, _teamMemberNicknames.Count);
        name = _teamMemberNicknames[index];

        /*if (_teamMemberNicknames.Count > 10)
        {
            _teamMemberNicknames.RemoveAt(index);
        }*/
        return name;
    }

    public string GetTeamMemberFristName(EMNation nation)
    {
        if (!_fristName.ContainsKey(nation))
        {
            Utility.LogError("FristName Cfg No Nation " + nation.ToString());
            nation = EMNation.NONE;
        }

        int firstNameIndex = Utility.Random(GameManager.Instance._random, 0, _fristName[nation].Count);
        string fristName = _fristName[nation][firstNameIndex];
        return fristName;
    }

    public string GetTeamMemberLastName(EMNation nation)
    {
        if (!_fristName.ContainsKey(nation))
        {
            Utility.LogError("FristName Cfg No Nation " + nation.ToString());
            nation = EMNation.NONE;
        }

        int lastNameIndex = Utility.Random(GameManager.Instance._random, 0, _lastName[nation].Count);
        string lastName = _lastName[nation][lastNameIndex];
        return lastName;
    }

    public string GetTeamMemberHead()
    {
        int head = Utility.Random(GameManager.Instance._random, 1, 7);
        int hair = Utility.Random(GameManager.Instance._random, 1, 7);

        int hasGlass = Utility.Random(GameManager.Instance._random, 0, 4);
        int glass = 0;
        if(hasGlass == 0)
           glass = Utility.Random(GameManager.Instance._random, 1, 4);

        int bread = Utility.Random(GameManager.Instance._random, 0, 5);
        int eyebrow = Utility.Random(GameManager.Instance._random, 1, 5);
        int eye = Utility.Random(GameManager.Instance._random, 1, 7);

        string headStr = "head" + head.ToString() + "_hair" + hair.ToString() + "_glass" + glass.ToString() + "_bread" + bread.ToString() + "_eyebrow" + eyebrow.ToString() + "_eyes" + eye.ToString();
        return headStr;
    }

 
    List<string> LoadClubName()
    {
        List<string> ns = new List<string>();

        LuaDictTable names = LuaManager.Instance.GetTable("CfgClubName").ToDictTable();
        foreach (var name in names)
        {
            LuaTable t = (LuaTable)name.Value;
            ns.Add(t["name"].ToString());
        }
        return ns;
    }

    List<string> LoadClubNameShort()
    {
        List<string> ns = new List<string>();

        LuaDictTable names = LuaManager.Instance.GetTable("CfgClubName").ToDictTable();
        foreach (var name in names)
        {
            LuaTable t = (LuaTable)name.Value;
            ns.Add(t["short"].ToString());
        }
        return ns;
    }

    List<string> LoadTeamMemberNickname()
    {
        List<string> ns = new List<string>();

        LuaDictTable names = LuaManager.Instance.GetTable("CfgTeamMemberNickname").ToDictTable();
        foreach (var name in names)
        {
            LuaTable t = (LuaTable)name.Value;
            ns.Add(t["name"].ToString());
        }
        return ns;
    }

    Dictionary<EMNation, List<string>> LoadTeamMemberNameFirst()
    {
        Dictionary<EMNation, List<string>> ns = new Dictionary<EMNation, List<string>>();

        foreach (var e in Enum.GetValues(typeof(EMNation)))
        {
            EMNation nation = (EMNation)e;
            if (nation == EMNation.TPE || nation == EMNation.HKG)
                nation = EMNation.CHN;

            string luaName = "Cfg" + nation.ToString();

            LuaTable t = LuaManager.Instance.GetTable(luaName);
            if (t != null)
            {
                ns.Add((EMNation)e, new List<string>());
                LuaDictTable names = LuaManager.Instance.GetTable(luaName).ToDictTable();
                foreach (var name in names)
                {
                    if (name.Value is LuaTable)
                    {
                        LuaTable n = (LuaTable)name.Value;
                        string firstName = n["firstname"].ToString();

                        if(nation == EMNation.CHN )
                        {
                            firstName = n["firstnamecn"].ToString();
                        }

                        if (firstName != "" && firstName != null)
                            ns[(EMNation)e].Add(firstName);
                    }
                    else
                    {
                        Debug.Log("");
                    }
                }
            }
        }

        return ns;
    }

    Dictionary<EMNation, List<string>> LoadTeamMemberNameLast()
    {
        Dictionary<EMNation, List<string>> ns = new Dictionary<EMNation, List<string>>();

        foreach (var e in Enum.GetValues(typeof(EMNation)))
        {
            EMNation nation = (EMNation)e;
            if (nation == EMNation.TPE || nation == EMNation.HKG)
                nation = EMNation.CHN;

            string luaName = "Cfg" + nation.ToString();

            LuaTable t = LuaManager.Instance.GetTable(luaName);
            if (t != null)
            {
                ns.Add((EMNation)e, new List<string>());
                LuaDictTable names = LuaManager.Instance.GetTable(luaName).ToDictTable();
                foreach (var name in names)
                {
                    LuaTable n = (LuaTable)name.Value;
                    string firstName = n["lastname"].ToString();
                    if (nation == EMNation.CHN )
                    {
                        firstName = n["lastnamecn"].ToString();
                    }

                    if (firstName != "" && firstName != null)
                        ns[(EMNation)e].Add(firstName);
                }
            }
        }

        return ns;
    }

    #endregion

    #region Create Teammember

    bool IsAvaliableRandomID(EMGameType game, int id)
    {
        if (game == EMGameType.FPS)
            return id >= 1000000 && id < 2000000;
        else if (game == EMGameType.MOBA)
            return id >= 2000000 && id <= 3000000;
        return false;
    }

    public EMTeamMember CreateTeamMember(EMGameType game, EMDivision division, int teamMemberTemplateId)
    {
        if(!_teamMemberTemplate.ContainsKey(teamMemberTemplateId)) //模板配置表里不存在对应模板id时（老存档可能导致的问题），从现有模板中随机一个模板id重新生成选手
        {
#if UNITY_EDITOR
            Debug.LogError("模板配置表里不存在对应模板id : " + teamMemberTemplateId);
#endif
            int randomID = -1;
            while (!IsAvaliableRandomID(game, randomID))
            {
                randomID = Utility.Random(GameManager.Instance._random, 0, _teamMemberTemplate.Count);
                int count = 0;
                foreach (var item in _teamMemberTemplate)
                {
                    count++;
                    if (count == randomID)
                    {
                        randomID = item.Key;
                        break;
                    }
                }
            }

            return CreateTeamMember(game, division, randomID);
        }

        TeamMemberRandomTemplate memberTemplate = _teamMemberTemplate[teamMemberTemplateId];
        EMTeamMember member = memberTemplate.CreateTeamMemberRandom(division, game,true);

        GameManager.Instance._game._teamMember.Add(member._data.id, member);


 

        member.AddKnowledge(0, 0);

        return member;
    }

    //基于老选手生成新的
    public EMTeamMember CreateTeamMember(EMTeamMember member)
    {
        EMTeamMember _member = CreateTeamMember(member._data.game, member.GetCompetition().Const.division, member._data.dataRandomId);
        _member.leagueLevel = member.GetLeagueLevel();

        return _member;
    }
    
    //重置选手数据
    public void ResetTeamMember(EMTeamMember member, EMGameType game, EMDivision division, int teamMemberTemplateId)
    {
        if (!_teamMemberTemplate.ContainsKey(teamMemberTemplateId)) //模板配置表里不存在对应模板id时（老存档可能导致的问题），从现有模板中随机一个模板id重新生成选手
        {
            return;
        }

        TeamMemberRandomTemplate memberTemplate = _teamMemberTemplate[teamMemberTemplateId];
        memberTemplate.ResetTeamMemberRandom(member, division, game, true);
    }

    #endregion

    #region Create Team
    public EMTeam CreateTeam(EMGameType game, int teamTemplateId)
    {
        if (!_teamTemplate.ContainsKey(teamTemplateId))
            Utility.LogError(teamTemplateId + " team template not exsit.");
        TeamRandomTemplate teamTemplate = _teamTemplate[teamTemplateId];
        EMTeam team = teamTemplate.CreateTeamRandom(game);
        return team;
    }
    #endregion

    #region Staff
    public class StaffRandomTemplate : EMData
    {
        public int id;
        public EMGameType game;
        public EMStaffType type;
        public float[] abilityMin;
        public float[] abilityMax;
        public int skillPool;
        public int skillPoolMin;
        public int skillPoolMax;
        public int functionPool;
        public int functionPoolMin;
        public int functionPoolMax;
        public int salaryMin;
        public int salaryMax;
        public int valueMin;
        public int valueMax;
        public int[] patience;
        public int[] contractAttitude;
        public int[] teamClaim;
        public int[] conversationPool;
        public string[] nation;
        public string[] region;
        public int headIconMax;

        private System.Random random;

        public EMStaff CreateStaff()
        {
            random = new System.Random(GameManager.Instance._random.Next());

            EMStaff staff;
            if (type == EMStaffType.Coach)
            {
                staff = new EMStaffCoach();
            }
            else if (type == EMStaffType.Observer)
            {
                staff = new EMStaffObserver();
            }
            else
            {
                staff = new EMStaff();
            }

            staff._data = new StaffData();
            staff._data.dataRandomId = id;
            staff._data.game = game;
            staff._data.type = type;
            staff._data.head = Utility.Random(random, 1, headIconMax + 1).ToString() + ".png";

            if (null != abilityMin)
            {
                staff._data.ability = new float[abilityMin.Length];
                for (int i = 0; i < abilityMin.Length; i++)
                {
                    staff._data.ability[i] = Utility.Random(random, abilityMin[i], abilityMax[i]);
                }
            }
            else
            {
                staff._data.ability = new float[0];
            }

            int[] age = new int[2] { 25, 60};
            int currentAge = Utility.Random(random, age[0], age[1] + 1);
            int birthYear = GameManager.Instance._game.CurrentDate.Year - currentAge;
            int birthMonth = Utility.Random(random, 1, 13);
            int birthDay = 0;
            if (birthMonth == 1 || birthMonth == 3 || birthMonth == 5 || birthMonth == 7 || birthMonth == 8 || birthMonth == 10 || birthMonth == 12)
                birthDay = Utility.Random(random, 1, 32);
            else if (birthMonth == 2)
                birthDay = Utility.Random(random, 1, birthYear % 4 == 0 ? 30 : 29);
            else
                birthDay = Utility.Random(random, 1, 31);
            staff._data.birth = birthYear.ToString() + "." + birthMonth.ToString() + "." + birthDay.ToString();

            if (nation != null && nation.Length > 0)
            {
                int index = Utility.Random(random, 0, nation.Length);
                string nstr = nation[index];
                EMNation n = (EMNation)Enum.Parse(typeof(EMNation), nstr);

                staff._data.nation = n;

                //region
                if (region != null)
                {
                    int regionIndex = Utility.Random(random, 0, region.Length);
                    string regionStr = region[regionIndex];
                    staff._data.region = regionStr;
                }
                else
                {
                    string[] regions = LuaManager.Instance.GetRegions(staff._data.nation);
                    int regionIndex = Utility.Random(random, 0, regions.Length);
                    string regionStr = regions[regionIndex];
                    staff._data.region = regionStr;
                }
            }
            else
            {
                //nation
                int index = Utility.Random(random, 1, Enum.GetNames(typeof(EMNation)).Length);
                staff._data.nation = (EMNation)Enum.Parse(typeof(EMNation), Enum.GetNames(typeof(EMNation))[index]);

                //region
                string[] regions = LuaManager.Instance.GetRegions(staff._data.nation);
                int regionIndex = Utility.Random(random, 0, regions.Length);
                string regionStr = regions[regionIndex];
                staff._data.region = regionStr;
            }

            string firstName = GameManager.Instance._game._regenManager.GetTeamMemberFristName(staff._data.nation);
            string lastName = GameManager.Instance._game._regenManager.GetTeamMemberLastName(staff._data.nation);
            staff._data.name = lastName + " " + firstName;

            List<int> skill = LuaManager.Instance.GetStaffSkillRandom(skillPool);
            int skillCount = Utility.Random(random, skillPoolMin, skillPoolMax + 1);
            staff._data.skillPool = new int[skillCount <= skill.Count ? skillCount : skill.Count];
            for (int i = 0; i < skillCount; i++)
            {
                if(skill.Count > 0)
                {
                    int index = Utility.Random(random, 0, skill.Count);
                    staff._data.skillPool[i] = skill[index];
                    skill.RemoveAt(index);
                }
            }
            if (staff._data.skillPool.Length > 1)
                Array.Sort(staff._data.skillPool);

            List<int> function = LuaManager.Instance.GetStaffFunctionRandom(functionPool);
            int functionCount = Utility.Random(random, functionPoolMin, functionPoolMax + 1);
            staff._data.functionPool = new int[functionCount <= function.Count ? functionCount : function.Count];
            for (int i = 0; i < functionCount; i++)
            {
                if (function.Count > 0)
                {
                    int index = Utility.Random(random, 0, function.Count);
                    staff._data.functionPool[i] = function[index];
                    function.RemoveAt(index);
                }
            }
            if (staff._data.functionPool.Length > 1)
                Array.Sort(staff._data.functionPool);

            staff._data.patience = Utility.Random(random, patience[0], patience[1] + 1);
            staff._data.teamClaim = Utility.Clone(LuaManager.Instance.GetTeamMemberTeamClaim(teamClaim[Utility.Random(random, 0, teamClaim.Length)]));
            staff._data.contractAttitude = contractAttitude[Utility.Random(random, 0, contractAttitude.Length)];
            staff._data.conversationPoolID = conversationPool[Utility.Random(random, 0, conversationPool.Length)];

            staff._data.value = Utility.Random(random, valueMin, valueMax + 1);
            staff._data.salary = Utility.Random(random, salaryMin, salaryMax + 1);
            staff._data.id = GameManager.Instance._game._staff.Count + 1000000;

            return staff;
        }
    }

    public Dictionary<int, StaffRandomTemplate> CreateTemplateStaff()
    {
        LuaDictTable staff = LuaManager.Instance.GetTable("CfgStaffRandom").ToDictTable();

        Dictionary<int, StaffRandomTemplate> st = new Dictionary<int, StaffRandomTemplate>();
        foreach (var s in staff)
        {
            LuaTable table = (LuaTable)s.Value;
            int id = Convert.ToInt32(table["id"]);

            StaffRandomTemplate tm = new StaffRandomTemplate();
            tm.LoadCfg(table);
            st.Add(id, tm);
        }

        return st;
    }

    public EMStaff CreateStaff(EMGameType game, int templateId)
    {
        if(!_staffTemplate.ContainsKey(templateId))
        {
            Utility.LogError("Connot find staff template : " + templateId);
            return null;
        }

        StaffRandomTemplate staffTemplate = _staffTemplate[templateId];
        EMStaff staff = staffTemplate.CreateStaff();
        staff.Init();
        GameManager.Instance._game._staff.Add(staff._data.id, staff);
        return staff;
    }

    #endregion
}
