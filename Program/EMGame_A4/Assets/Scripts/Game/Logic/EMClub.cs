using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using XL.Game.Language;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

[Serializable]
public class ClubData :EMData
{
    public int id;
    [NonSerialized]
    public Action<float> OnLevelChange;
    [NonSerialized]
    public Action<bool> OnLevelUp;
    //资源
    public int level;//等级
    protected float levelValue;

    public float LevelValue//�?
    {
        get { return levelValue;}

        set
        {
            float lastValue = levelValue;
            levelValue = value;
            if (OnLevelChange!= null)
                OnLevelChange(lastValue);
            if(levelValue> LuaManager.Instance._clubLevel[level].value)
            {
                level += 1;
                levelValue -= LuaManager.Instance._clubLevel[level-1].value;
                if (OnLevelUp != null)
                    OnLevelUp(true);
            }
        }
    }

   

    public int reputation
    {
        get
        {
            //俱乐部声�? = F(所有战队中最高的一个联赛等�?) + 每个战队的联赛排名分
            int level = 0;
            int r = 0;
            for (int i = 0; i < teams.Count; i++)
            {
                EMTeam team = GameManager.Instance._game.GetTeam(teams[i]);
                int mLevel = team.GetCurrentLeague().Const.level;
                if (mLevel > level)
                    level = mLevel;
                r += EMDataFunctionLeague.LeagueTeamReputation(team.GetCurrentLeagueRank());
            }

            r += level * 1000;
            return r;
        }
    }
    public List<int> teams;
 
    //属�?
    public string name;
    public EMNation nation;
    public string region;
    public string figure;
    public string founded;

    public int Follower
    {
        get {
            int total = 0;
            if (teams!=null)
            {
                foreach(var t in teams)
                {
                    total += GameManager.Instance._game.GetTeam(t)._data.Followers;
                }

            }
            return total;
        }
    }

    public override void InitData()
    {
        this.teams = new List<int>();

        if(this.figure == null || this.figure == "")
            this.figure = UIClubIcon.GetRandomIcon();

        if (this.region == null || this.region == "")
        {
            string[] regions = LuaManager.Instance.GetRegions(this.nation);
            int regionIndex = UnityEngine.Random.Range(0, regions.Length);
            string regionStr = regions[regionIndex];
            this.region = regionStr;
        }
    }
}
 
[Serializable]
public class ClubRelation
{
    public enum RelationGroup
    {
        GroupLeft = -1,
        GroupMid = 0,
        GroupRight = 1,
    }

    public enum RelationState
    {
        Oppositional,
        Normal,
        Cooperative,
    }

    public List<int> coGroups; //AI战队间关系用 合作关系的俱乐部
    public List<int> opGroups; //AI战队间关系用 对抗关系的俱乐部

    public float relationValue { get; private set; } //与玩家俱乐部的关系�?
    public void AddRelationValue(float value)
    {
        relationValue += value;
        if (relationValue > LuaManager.Instance.maxRelationValueOfCooperation)
            relationValue = LuaManager.Instance.maxRelationValueOfCooperation;
        else if(relationValue < LuaManager.Instance.minRelationValueOfOppositional)
            relationValue = LuaManager.Instance.minRelationValueOfOppositional;
    }
    public RelationGroup _relationGroup; //AI俱乐部用�? 用于做出阵营划分
    public RelationState GetRelationState(EMClub self, EMClub target)
    {
        if(target.IsPlayerClub())
        {
            if (relationValue >= LuaManager.Instance.criticalRelationValueOfCooperation)
                return RelationState.Cooperative;
            else if (relationValue <= LuaManager.Instance.criticalRelationValueOfOppositional)
                return RelationState.Oppositional;
            else
                return RelationState.Normal;
        }
        else
        {
            if (target.relationData.coGroups.Contains(self._data.id))
                return RelationState.Cooperative;
            else if (target.relationData.opGroups.Contains(self._data.id))
                return RelationState.Oppositional;
            else
                return RelationState.Normal;
        }
    }

    public void ExchangeCamp(ClubRelation other)
    {
        coGroups = Utility.Clone(other.coGroups);
        opGroups = Utility.Clone(other.opGroups);
    }
}

[Serializable]
public class ClubCommunicationInterest
{
    public CommunicationResourceType type;
    public int index;
    public string param;

    public ClubCommunicationInterest(CommunicationResourceType type, int index = 0, string param = null)
    {
        this.type = type;
        this.index = index;
        this.param = param;
    }
}

public enum CommunicationResourceType
{
    Money,
    Exp,
    Skill,
    Add,
    Credit,
    CupPoint,
}

[Serializable]
public class EMClub : ICloneable
{
    public ClubData _data;

    [NonSerialized]
    public Sprite _icon;

    public EMTeam mainTeam
    {
        get
        {
            foreach (var item in _data.teams)
            {
                EMTeam team = GameManager.Instance._game.GetTeam(item);
                if (null != team && team._data.game == GameManager.Instance._game.gameType)
                    return team;
            }
            return null;
        }
    }

    #region Relation
    private ClubRelation _relationData;
    public ClubRelation relationData
    {
        get
        {
            if(null == _relationData || null == _relationData.opGroups)
            {
                _relationData = new ClubRelation();
                _relationData.opGroups = new List<int>();
                _relationData.coGroups = new List<int>();

                EMTeam team = mainTeam;
                if(null != team)
                {
                    GameManager.Instance._game.ResetAIClubCamp(team.GetCurrentLeague());
                }
            }
            return _relationData;
        }
    }

    public void SetRelationData(List<int> coGroup, List<int> opGroups)
    {
        _relationData = new ClubRelation();
        LuaManager.CfgCommunication cfg = GetCommunication();
        _relationData.AddRelationValue(Utility.Random(GameManager.Instance._random, cfg.initialRelation[0], cfg.initialRelation[1] + 1));
        _relationData._relationGroup = ClubRelation.RelationGroup.GroupMid;
        _relationData.coGroups = new List<int>();
        _relationData.opGroups = new List<int>();
        foreach (var co in coGroup)
        {
            _relationData.coGroups.Add(co);
        }
        foreach(var op in opGroups)
        {
            _relationData.opGroups.Add(op);
        }
    }
    #endregion

    #region Communication
    private long _communiactionMoney;
    public long communicationMoney
    {
        set
        {
            _communiactionMoney = value;
            if (_communiactionMoney > maxCommunicationMoney)
                _communiactionMoney = maxCommunicationMoney;
        }
        get
        {
            return _communiactionMoney;
        }
    }

    private long _maxCommunicationMoney;
    public long maxCommunicationMoney
    {
        get
        {
            if(_maxCommunicationMoney == 0)
            {
                _maxCommunicationMoney = LuaManager.Instance.GetCfgCommunicationMoney(GetCommunication().money).moneyAdd[1] * LuaManager.Instance.maxResourceWeeks;
            }
            return _maxCommunicationMoney;
        }
    }

    private float[] _maxCommunicationExp;
    public float[] maxCommunicationExp
    {
        get
        {
            if(_maxCommunicationExp == null)
            {
                _maxCommunicationExp = new float[5];
                LuaManager.CfgCommunicationExp cfgExp = LuaManager.Instance.GetCfgCommunicationExp(GetCommunication().exp);
                for (int i = 0; i < 5; i++)
                {
                    _maxCommunicationExp[i] = cfgExp.expAdd[i][1] * LuaManager.Instance.maxResourceWeeks;
                }
            }
            return _maxCommunicationExp;
        }
    }

    private int[] _maxCommunicationSkill;
    public int[] maxCommunicationSkill
    {
        get
        {
            if (_maxCommunicationSkill == null)
            {
                _maxCommunicationSkill = new int[5] { 0,0,0,0,0};
                LuaManager.CfgCommunicationSkill cfgSkill = LuaManager.Instance.GetCfgCommunicationSkill(GetCommunication().skill);
                for (int i = 0; i < 5; i++)
                {
                    foreach (var item in cfgSkill.skillItems[i])
                    {
                        _maxCommunicationSkill[i] += item.num[item.num.Count - 1] * LuaManager.Instance.maxResourceWeeks;
                    }
                }
            }
            return _maxCommunicationSkill;
        }
    }

    public List<int> joinCupID { get; private set; }//本月要参加的杯赛id
    private float _joinDesire = 0.1f; //参加杯赛的意�?

    private List<ClubCommunicationInterest> _interest;//感兴趣的资源
    public List<ClubCommunicationInterest> interest
    {
        get
        {
            if (null == _interest || _interest.Count == 0)
                RefreshCommunicationInterest(GetCommunication());

            return _interest;
        }
    }
    private List<ClubCommunicationInterest> _uninterest;//不感兴趣的资�?
    public List<ClubCommunicationInterest> uninterest
    {
        get
        {
            if (null == _uninterest || _uninterest.Count == 0)
                RefreshCommunicationInterest(GetCommunication());

            return _uninterest;
        }
    }

    private float _communicationMoneyRatio = 1;
    private float _communicationExpRatio = 1;
    private int _communicationSkillRatio = 0;

    private string _communication;
    public LuaManager.CfgCommunication GetCommunication()
    {
        if(string.IsNullOrEmpty(_communication) || null == LuaManager.Instance.GetCfgCommunication(_communication))
        {
            EMGameType game = GameManager.Instance._game.gameType;

            //找不到商谈数据时尝试从配置表获取
            foreach(var item in LuaManager.Instance._cfgEMSeason)
            {
                if(item.Value.game == game)
                {
                    int index = -1;
                    for(int i = 0; i < item.Value.fixedClubs.Length; i ++)
                    {
                        if(item.Value.fixedClubs[i] == _data.id)
                        {
                            index = i;
                            break;
                        }
                    }
                    if(index >= 0)
                    {
                        InitCommunication(item.Value.clubCommunication[index], mainTeam.GetCurrentLeague().Const.level);
                        break;
                    }
                }
            }
        }

        LuaManager.CfgCommunication result = LuaManager.Instance.GetCfgCommunication(_communication);

        if (null == result)//仍然找不到时 报错
            Utility.LogError("Conn't Find Club " + _data.id + " 's Communication Info !!!");

        return result;
    }

    public void InitCommunication(string communication, int leagueLevel)
    {
        _communication = communication;

        if (GameManager.Instance._game.gameType == EMGameType.FPS)
            return;

        LuaManager.CfgCommunication cfg = GetCommunication();

        if(null != cfg)
        {
            RefreshCommunicationInterest(cfg);

            //foreach (var item in cfg.baseInfo)
            //{
            //    LuaManager.CfgCommunicationInfo info = LuaManager.Instance.GetCfgCommunicationInfo(item);
            //    if(null != info)
            //    {
            //        switch(info.type)
            //        {
            //            case "Money":
            //                _communicationMoneyRatio = info.ratio;
            //                break;
            //            case "Exp":
            //                _communicationExpRatio = info.ratio;
            //                break;
            //            case "Skill":
            //                _communicationSkillRatio = (int)info.ratio;
            //                break;
            //        }
            //    }
            //}
        }

        for (int i = 0; i < LuaManager.Instance.initResourceWeeks; i++) //�?5周增量作为初始资�?
        {
            AddCommunicationMoneyPerWeek(cfg);
            AddCommunicationExpPerWeek(cfg);
            AddCommunicationSkillPerWeek(cfg, leagueLevel);
        }
    }

    public void ResetCommunication()
    {
        communicationMoney = 0;
        //EXP
        //SkillItem
        foreach (var t in _data.teams)
        {
            EMTeam team = GameManager.Instance._game.GetTeam(t);
            if (null != team && team._data.game == GameManager.Instance._game.gameType)
            {
                for (int i = 0; i < 5; i++)
                {
                    if (i < team._data.members.Count)
                    {
                        EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[i]);
                        member.skillItems = new List<EMTeamMember.MemberSkillItem>();
                    }
                }
            }
        }
    }

    void AddCommunicationMoneyPerWeek(LuaManager.CfgCommunication cfg)
    {
        if(null != cfg)
        {
            LuaManager.CfgCommunicationMoney cfgMoney = LuaManager.Instance.GetCfgCommunicationMoney(cfg.money);
            if (null != cfgMoney)
                communicationMoney += (long)(Utility.Random(GameManager.Instance._random, cfgMoney.moneyAdd[0], cfgMoney.moneyAdd[1]) * _communicationMoneyRatio);
        }
    }

    void AddCommunicationExpPerWeek(LuaManager.CfgCommunication cfg)
    {
        if (null != cfg)
        {
            LuaManager.CfgCommunicationExp cfgExp = LuaManager.Instance.GetCfgCommunicationExp(cfg.exp);
            if (null != cfgExp)
            {
                foreach(var t in _data.teams)
                {
                    EMTeam team = GameManager.Instance._game.GetTeam(t);
                    if(null != team && team._data.game == GameManager.Instance._game.gameType)
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            if (i < team._data.members.Count)
                            {
                                EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[i]);
                                member.AddExperience(Utility.Random(GameManager.Instance._random, cfgExp.expAdd[i][0], cfgExp.expAdd[i][1]) * _communicationExpRatio);
                                if (member.experienceCurrent > maxCommunicationExp[i])
                                    member.AddExperience(maxCommunicationExp[i] - member.experienceCurrent);
                            }
                        }
                    }
                }
            }
        }
    }

    void AddCommunicationSkillPerWeek(LuaManager.CfgCommunication cfg, int leagueLevel)
    {
        if (null != cfg)
        {
            LuaManager.CfgCommunicationSkill cfgSkill = LuaManager.Instance.GetCfgCommunicationSkill(cfg.skill);
            if (null != cfgSkill)
            {
                System.Random random = GameManager.Instance._random;
                foreach (var t in _data.teams)
                {
                    EMTeam team = GameManager.Instance._game.GetTeam(t);
                    if (null != team && team._data.game == GameManager.Instance._game.gameType)
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            if (i < team._data.members.Count)
                            {
                                EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[i]);
                                foreach (var skill in cfgSkill.skillItems[i])
                                {
                                    int number = Utility.Random(random, skill.num[0], skill.num[1] + 1) + _communicationSkillRatio;
                                    List<string> heroCharacher = new List<string>();
                                    for (int h = 0; h < skill.type.Count; h ++)
                                    {
                                        if(skill.type[h] == EMMobaUnderstandType.HeroCharacter)
                                        {
                                            heroCharacher.Add(skill.param[h]);
                                        }
                                        else if(skill.type[h] == EMMobaUnderstandType.NONE)
                                        {
                                            for (int j = 0; j < number; j++)
                                            {
                                                List<EMMobaUnderstandType> otherTypes = LuaManager.Instance.GetMobaUnderstandTypeOther();
                                                member.AddSkillUnderstanding(otherTypes[Utility.Random(random, 0, otherTypes.Count)], 1);
                                            }
                                        }
                                        else
                                        {
                                            for(int j = 0; j < number; j ++)
                                                member.AddSkillUnderstanding(skill.type[h], 1);
                                        }
                                    }
                                    if(heroCharacher.Count > 0)
                                    {
                                        List<int> avaliableHeroes = LuaManager.Instance.GetTargetTypeHeroes(heroCharacher);
                                        List<int> heroes = Utility.Clone(avaliableHeroes);
                                        for (int j = avaliableHeroes.Count - 1; j >= 0; j--)
                                        {
                                            if (member.GetHeroSkillLevel(avaliableHeroes[j]) < 1)
                                                avaliableHeroes.RemoveAt(j);
                                        }
                                        float star = member.OverallStar;
                                        float maxStar = LuaManager.Instance.GetCfgCommunicationLimitStar(leagueLevel);
                                        if (star > maxStar) star = maxStar;
                                        LuaManager.CfgMobaSkillMatchOutput cfgOutput = LuaManager.Instance.GetCfgMobaSkillMatchOutput(star);
                                        float heroWeightValue = star - cfgOutput.star;
                                        heroWeightValue = Mathf.Clamp(heroWeightValue, 0, 0.5f);

                                        List<int> weightBase = cfgOutput.weight[(int)(heroWeightValue / 0.1f)];
                                        int heroWeightTotal = weightBase[0] + weightBase[1] + weightBase[2];
                                        int[] heroWeight = new int[] { weightBase[0], weightBase[0] + weightBase[1], heroWeightTotal };
                                        for (int j = 0; j < number; j++)
                                        {
                                            int baseLevel = 0;
                                            int hero = 0;
                                            if (avaliableHeroes.Count > 0)
                                            {
                                                hero = avaliableHeroes[Utility.Random(random, 0, avaliableHeroes.Count)];
                                                baseLevel = member.GetHeroSkillLevel(hero);
                                            }
                                            else
                                            {
                                                hero = heroes[Utility.Random(random, 0, heroes.Count)];
                                                //Debug.Log("no hero !!!" + member._data.dataRandomId + "    " + _data.id);
                                            }
                                            int weight = Utility.Random(random, 0, heroWeightTotal);
                                            if (weight < heroWeight[0]) //同英雄同星级理解
                                            {
                                                member.AddSkillUnderstanding(EMMobaUnderstandType.HeroSpecified, Mathf.Clamp(baseLevel, 1, cfgOutput.materialLevel), hero.ToString());
                                            }
                                            else if (weight < heroWeight[1]) //同英�?+1星级理解
                                            {
                                                member.AddSkillUnderstanding(EMMobaUnderstandType.HeroSpecified, Mathf.Clamp(baseLevel + 1, 1, cfgOutput.materialLevel), hero.ToString());
                                            }
                                            else //同英�?-1星级通用定位理解
                                            {
                                                string character = heroCharacher[Utility.Random(random, 0, heroCharacher.Count)];
                                                member.AddSkillUnderstanding(EMMobaUnderstandType.HeroCharacter, Mathf.Clamp(baseLevel - 1, 1, cfgOutput.materialLevel > 3 ? 3 : cfgOutput.materialLevel), character);
                                            }
                                        }
                                    }
                                }
                                while(member.skillItems.Count > maxCommunicationSkill[i])
                                {
                                    member.skillItems.RemoveAt(0);
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    //杯赛名额被替�?
    public void CupReplaced(int cupID)
    {
        if (null != joinCupID && joinCupID.Contains(cupID))
            joinCupID.Remove(cupID);
    }

    //确定本月参加的杯�?
    public void RandomToJoinCup(List<EMCup> cupsInMonth)
    {
        joinCupID = new List<int>();

        if (cupsInMonth.Count == 0)
            return;

        for(int i = 0; i < cupsInMonth.Count; i ++)
        {
            bool join = false;
            if(cupsInMonth[i].inited)
            {
                foreach (var group in cupsInMonth[i].phases[0]._group)
                {
                    foreach (var team in group._team)
                    {
                        join = GameManager.Instance._game.GetTeam(team._teamId).GetClub()._data.id == _data.id;
                        if (join)
                        {
                            break;
                        }
                    }
                    if (join)
                    {
                        break;
                    }
                }
            }
            if(join)
            {
                joinCupID.Add(cupsInMonth[i].cupID);
            }
        }

        if(joinCupID.Count == 0)
        {
            bool join = Utility.RandomValid(GameManager.Instance._random, 0, 1, _joinDesire);
            if(join)
            {
                EMCup cup = cupsInMonth[Utility.Random(GameManager.Instance._random, 0, cupsInMonth.Count)];
                if (cup.Const.type != EMCupType.WORLD)
                {
                    int teamID = 0;
                    foreach (var t in _data.teams)
                    {
                        EMTeam team = GameManager.Instance._game.GetTeam(t);
                        if (null != team && team._data.game == GameManager.Instance._game.gameType)
                        {
                            teamID = t;
                            break;
                        }
                    }

                    if (teamID > 0)
                        cup.ReplaceTeam(teamID);
                }
            }
        }

        if (joinCupID.Count > 0)
            _joinDesire = 0.1f;
    }

    //是否还有玩家也参加的杯赛未打
    public bool HaveCupWhichPlayerJoinedToPlay()
    {
        if (null == joinCupID)
            joinCupID = new List<int>();

        foreach (var item in joinCupID)
        {
            EMCup cup = EMCup.GetCup(item);
            if (null != cup && !cup.end && cup.playerJoin)
                return true;
        }
        return false;
    }

    void RefreshCommunicationInterest(LuaManager.CfgCommunication cfg)
    {
        if (null == _interest) _interest = new List<ClubCommunicationInterest>();
        if (null == _uninterest) _uninterest = new List<ClubCommunicationInterest>();

        LuaManager.CfgCommunicationMoney cfgMoney = LuaManager.Instance.GetCfgCommunicationMoney(cfg.money);
        LuaManager.CfgCommunicationExp cfgExp = LuaManager.Instance.GetCfgCommunicationExp(cfg.exp);
        LuaManager.CfgCommunicationSkill cfgSkill = LuaManager.Instance.GetCfgCommunicationSkill(cfg.skill);

        float[] randomInterestWeight = new float[] { cfgMoney.interestWeight, cfgMoney.interestWeight + cfgExp.interestWeight, cfgMoney.interestWeight + cfgExp.interestWeight + cfgSkill.interestWeight };
        float[] randomNoInterestWeight = new float[] { cfgMoney.noInterestWeight, cfgMoney.noInterestWeight + cfgExp.noInterestWeight, cfgMoney.noInterestWeight + cfgExp.noInterestWeight + cfgSkill.noInterestWeight };

        if (_interest.Count == 2)
        {
            _interest.RemoveAt(0);
            _uninterest.RemoveAt(0);
            List<ClubCommunicationInterest> result = GenerateInterestGroup(cfgSkill, randomInterestWeight, randomNoInterestWeight);
            _interest.Add(result[0]);
            _uninterest.Add(result[1]);
        }
        else
        {
            for (int i = _interest.Count; i < 2; i++)
            {
                List<ClubCommunicationInterest> result = GenerateInterestGroup(cfgSkill, randomInterestWeight, randomNoInterestWeight);
                _interest.Add(result[0]);
                _uninterest.Add(result[1]);
            }
        }
    }

    List<ClubCommunicationInterest> GenerateInterestGroup(LuaManager.CfgCommunicationSkill cfgSkill, float[] interestWeight, float[] noInterestWeight)
    {
        List<ClubCommunicationInterest> result = new List<ClubCommunicationInterest>();

        //interest
        float value = Utility.Random(GameManager.Instance._random, 0, interestWeight[interestWeight.Length - 1]);
        for (int i = 0; i < interestWeight.Length; i++)
        {
            if(value < interestWeight[i])
            {
                if (i == 0)
                    result.Add(GenerateInterest(cfgSkill, CommunicationResourceType.Money));
                else if(i == 1)
                    result.Add(GenerateInterest(cfgSkill, CommunicationResourceType.Exp));
                else if(i == 2)
                    result.Add(GenerateInterest(cfgSkill, CommunicationResourceType.Skill));
                break;
            }
        }

        //no interest
        while(result.Count < 2)
        {
            value = Utility.Random(GameManager.Instance._random, 0, noInterestWeight[noInterestWeight.Length - 1]);
            for (int i = 0; i < noInterestWeight.Length; i++)
            {
                if (value < noInterestWeight[i])
                {
                    if (i == 0)
                    {
                        if (result[0].type != CommunicationResourceType.Money)
                            result.Add(GenerateInterest(cfgSkill, CommunicationResourceType.Money));
                    }
                    else if (i == 1)
                    {
                        ClubCommunicationInterest cci = GenerateInterest(cfgSkill, CommunicationResourceType.Exp);
                        if (result[0].type != CommunicationResourceType.Exp || result[0].index != cci.index)
                            result.Add(cci);
                    }
                    else if (i == 2)
                    {
                        ClubCommunicationInterest cci = GenerateInterest(cfgSkill, CommunicationResourceType.Skill);
                        if (result[0].type != CommunicationResourceType.Skill || result[0].index != cci.index || result[0].param != cci.param)
                            result.Add(cci);
                    }
                    break;
                }
            }
        }

        return result;
    }

    ClubCommunicationInterest GenerateInterest(LuaManager.CfgCommunicationSkill cfgSkill, CommunicationResourceType type)
    {
        ClubCommunicationInterest result = new ClubCommunicationInterest(type);

        if (type == CommunicationResourceType.Exp)
            result.index = Utility.Random(GameManager.Instance._random, 0, 5);
        else if(type == CommunicationResourceType.Skill)
        {
            List<LuaManager.CfgCommunicationSkill.CfgCommunicationSkillItem> items = new List<LuaManager.CfgCommunicationSkill.CfgCommunicationSkillItem>();
            while (items.Count == 0)
            {
                result.index = Utility.Random(GameManager.Instance._random, 0, 5);
                items = cfgSkill.skillItems[result.index];
            }
            LuaManager.CfgCommunicationSkill.CfgCommunicationSkillItem item = items[Utility.Random(GameManager.Instance._random, 0, items.Count)];
            int index = Utility.Random(GameManager.Instance._random, 0, item.type.Count);
            EMMobaUnderstandType skill = item.type[index];
            string skillParam = item.param[index];
            if (skill == EMMobaUnderstandType.HeroCharacter)
            {
                if(Utility.RandomValid(GameManager.Instance._random, 0, 1, 0.5f))
                {
                    result.param = skill.ToString() + "_" + skillParam;
                }
                else
                {
                    List<int> heroes = LuaManager.Instance.GetTargetTypeHeroes(item.param);
                    result.param = EMMobaUnderstandType.HeroSpecified.ToString() + "_" + heroes[Utility.Random(GameManager.Instance._random, 0, heroes.Count)].ToString();
                }
            }
            else
            {
                result.param = skill.ToString();
                if(skill == EMMobaUnderstandType.NONE)
                {
                    List<EMMobaUnderstandType> other = LuaManager.Instance.GetMobaUnderstandTypeOther();
                    result.param = other[Utility.Random(GameManager.Instance._random, 0, other.Count)].ToString();
                }
            }
        }

        return result;
    }

    #endregion

    public EMClub()
    {
        _data = new ClubData();
    }

    public void Continue()
    {
        if(!IsPlayerClub() && GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.MOBA)
        {
            if(GameManager.Instance._game.CurrentDate.Day == 1) //月刷�?
            {
                //参加杯赛意愿刷新
                if (_joinDesire > 0.1f)
                {
                    _joinDesire -= 0.05f;
                    if (_joinDesire < 0.1f)
                        _joinDesire = 0.1f;
                }

                //兴趣刷新
                RefreshCommunicationInterest(GetCommunication());
            }

            if (GameManager.Instance._game.CurrentDate.DayOfWeek == DayOfWeek.Monday) //周刷�?
            {
                LuaManager.CfgCommunication cfg = GetCommunication();

                //资源变化
                AddCommunicationMoneyPerWeek(cfg);
                AddCommunicationExpPerWeek(cfg);
                AddCommunicationSkillPerWeek(cfg, mainTeam.GetCurrentLeague().Const.level);

                //关系变化
                //for (int i = 0; i < cfg.claim.Length; i ++)
                //{
                //    if(EMTeamMember.IsClaimAchieve(null, GameManager.Instance._game.GetPlayerTeam(), cfg.claim[i]))
                //    {
                //        relationData._relationValue += cfg.relationAdd[i];
                //    }
                //    else
                //    {
                //        relationData._relationValue -= cfg.relationReduce[i];
                //    }
                //}
            }
        }
    }

    #region ICloneable 成员
    public object Clone()
    {
        MemoryStream ms = new MemoryStream();

        BinaryFormatter bf = new BinaryFormatter();
        bf.Serialize(ms, this);
        ms.Seek(0, 0);
        object value = bf.Deserialize(ms);
        ms.Close();
        return value;//this.MemberwiseClone();

    }
    #endregion

    public void LoadCfg(LuaTable p)
    {
        _data.LoadCfg(p);
    }

    public void LoadNewData(NewGameData newData)
    {
        _data.name = newData.clubName;
        _data.nation = newData.nation;
    }

    public bool IsPlayerClub()
    {
        return _data.id == GameManager.Instance._game._playerClubId;
    }

    //不同的俱乐部等级决定战队选手上限，具体数量由配置表决�?
    public static int GetPlayerNumber()
    {
        return 10;
    }

    public List<EMTeamMember> GetAllMember()
    {
        List<EMTeamMember> allMember = new List<EMTeamMember>();

        for (int i=0;i< _data.teams.Count;i++)
        {
            EMTeam team = GameManager.Instance._game.GetTeam(_data.teams[i]);

            List<EMTeamMember> ms = team.GetAllTeamMember();
            for(int j=0;j< ms.Count;j++)
            {
                allMember.Add(ms[j]);
            }
        }
        return allMember;
    }

    public float GetTotalSalary()
    {
        List<EMTeamMember> members = GetAllMember();
        float totalSalary = 0;
        for(int i=0;i<members.Count;i++)
        {
            totalSalary += members[i].CurrentContract.salary;
        }
        return totalSalary;
    }

    public EMTeam GetHighestTeam()
    {
        EMTeam highest = null;
        int maxLevel = int.MinValue;
        for(int i=0;i<_data.teams.Count;i++)
        {
            EMTeam team = GameManager.Instance._game.GetTeam(_data.teams[i]);
            if(maxLevel < team.GetCurrentLeague().Const.level)
            {
                maxLevel = team.GetCurrentLeague().Const.level;
                highest = team;
            }
        }

        return highest;
    }

}
