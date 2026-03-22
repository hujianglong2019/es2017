using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public partial class EMCareerRole
{
    public static readonly int[] CHARACTER_ABILITY_KEY = new int[6] { 30, 90, 180, 300, 450, 630}; //品格格子数对应能力(30, 60 ,90, 120 ,150)
    public static readonly int[] CHARACTER_ABILITY_MAX_LEVEL = new int[5] { 3, 3, 3, 3, 3 }; //五个品格对应的最大等级数
    public static readonly int[] HERO_TALENT_LIMIT = new int[6] { 1, 1, 1, 1, 1, 1 }; //英雄技巧等级对应的可用天赋数量
    public static readonly int[] SKILL_LEVEL_REQUIRE = new int[5] { 0, 10, 30, 50, 70 }; //研发指定等级技巧所需要的比赛能力等级
    public static readonly int[] SKILL_COST = new int[5] { 10, 50, 150, 300, 600 }; //研发指定等级技巧所需理解值
    public static readonly int[] SNS_LEVEL_FANS = new int[8] { 0, 100, 500, 1000, 2000, 5000, 10000, 20000 }; //社交等级对应粉丝数
    public static readonly int[] SNS_LEVEL_SALARY = new int[8] { 0, 100, 200, 300, 400, 500, 600, 700 }; //社交等级对应附加工资
    public static readonly string[] SNS_LEVEL_TITLE = new string[8] { "TITLE0", "TITLE1", "TITLE1", "TITLE2", "TITLE2", "TITLE2", "TITLE3", "TITLE3" }; //设计等级对应称谓

    public uint _id;
    public string _nickName;
    public string _name = "";
    public int _level;

    public EMGamePositionMoba _position;

    public float[] _gamerAbility;   //比赛能力
    protected float _gamerExp;
    public float GameExp
    {
        get
        {
            return _gamerExp;
        }
    }

    public int Fans
    {
        protected set;
        get;
    }

    public int SNSLevel
    {
        get
        {
            for (int i = SNS_LEVEL_FANS.Length - 1; i >= 0; i--)
            {
                if (Fans >= SNS_LEVEL_FANS[i])
                    return i + 1;
            }

            return 1;
        }
    }

    public string SNSTitle
    {
        get
        {
            return XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.SNS." + SNS_LEVEL_TITLE[SNSLevel - 1]);
        }
    }

    public float _spiritLimit;
    public float _spiritCurrent;
    public float _stressLimit;
    public float _stressCurrent;

    //英雄技巧池
    public List<EMTeamMember.MemberSkill> _skills;

    //赛场天赋池
    public List<uint> _talents;

    public List<uint> _banList, _pickList;

    public string _mobaGameUseHero;

    [NonSerialized]
    public List<string> _currentTrainHeroes;

    public virtual void Init(CfgCareerRole cfg)
    {
        _id = cfg.ID;

        _nickName = XL.Game.Language.Language.Instance.GetText(cfg._nickName);
        _name = XL.Game.Language.Language.Instance.GetText(cfg._name);

        _position = cfg._position;
        _level = cfg._level;
        _gamerAbility = new float[cfg._baseAbility.Length];
        for (int i = 0; i < _gamerAbility.Length; i++)
        {
            _gamerAbility[i] = cfg._baseAbility[i] + cfg._addAbilityPerLevel[i] * (_level - 1);
        }
        _spiritLimit = _spiritCurrent = cfg._spirit._base + cfg._spirit._add * (_level - 1);
        _stressLimit = cfg._stress._base + cfg._stress._add * _level;
        _talents = new List<uint>();

        if(cfg._talents!=null)
        {
            foreach (var t in cfg._talents)
            {
                _talents.Add(t.ID);
            }
        }

        ResetSkills(cfg._skills);

        _buffs = new List<Buff>();
    }

    protected virtual void ResetSkills(CfgCareerRoleHeroSkill[] skills)
    {
        if (skills == null)
            return;

        _skills = new List<EMTeamMember.MemberSkill>();
        int index = 1;
        foreach (var skill in skills)
        {
            EMMobaSkillType skillType = EMMobaSkillType.Common;

            if (null != skill._skillBase)
            {
                CfgCareerTalentSkill cfgSkill = GameManager.Instance._careerGame._talentSkillManager.GetTalentSkill(skill._skillBase.ID);
                if (null != cfgSkill)
                    skillType = cfgSkill._type;
            }

            EMTeamMember.MemberSkill newSkill = new EMTeamMember.MemberSkill(skillType, skill._level, 1, skill._isCommon ? 0 : (int)skill._hero, skill._character);
            if (null != skill._skillBase)
                newSkill.attack = skill._skillBase.ID;
            else
                Debug.LogError("skill attack missing. player id " + GetGameID());
            if(null != skill._skillEffect)
                newSkill.effect = skill._skillEffect.ID;
            else
                Debug.LogError("skill effect missing. player id " + GetGameID());
            newSkill.index = index;
            index++;
            _skills.Add(newSkill);
        }
    }

    /// <summary>
    /// 获得英雄技巧
    /// </summary>
    /// <param name="skill"></param>
    public void AddSkill(CfgCareerRoleHeroSkill skill)
    {
        EMTeamMember.MemberSkill newSkill = new EMTeamMember.MemberSkill(EMMobaSkillType.Common, skill._level, 1, skill._isCommon ? 0 : (int)skill._hero, skill._character);
        newSkill.attack = skill._skillBase.ID;
        newSkill.effect = skill._skillEffect.ID;
        if (_skills.Count == 0)
            newSkill.index = 1;
        else
            newSkill.index = _skills[_skills.Count - 1].index + 1;
        _skills.Add(newSkill);
    }

    public EMTeamMember.MemberSkill GetSkill(int index)
    {
        foreach (var skill in _skills)
        {
            if (skill.index == index)
                return skill;
        }

        return new EMTeamMember.MemberSkill(EMMobaSkillType.MeleeAttack, 1, 1, 1, EMCharacter.Fighters);
    }

    /// <summary>
    /// 获取选手英雄池信息
    /// </summary>
    public List<EMTeamMember.MemberSkillData> GetHeroPool()
    {
        List<EMTeamMember.MemberSkillData> pool = new List<EMTeamMember.MemberSkillData>();

        foreach (var hero in GameManager.Instance._careerGame._championManager.Champions)
        {
            pool.Add(new EMTeamMember.MemberSkillData((int)hero.ID, GetHeroSkillLevel((int)hero.ID)));
        }

        return pool;
    }

    /// <summary>
    /// 获得指定英雄的可用技巧
    /// </summary>
    /// <param name="heroID"></param>
    /// <returns></returns>
    public List<EMTeamMember.MemberSkill> GetHeroSkill(int heroID)
    {
        List<EMTeamMember.MemberSkill> result = new List<EMTeamMember.MemberSkill>();

        CfgChampionNew hero = GameManager.Instance._careerGame._championManager.GetChampion((uint)heroID);

        foreach (var skill in _skills)
        {
            CfgCareerTalentSkill cfgSkill = GameManager.Instance._careerGame._talentSkillManager.GetTalentSkill(skill.attack);
            if (null == cfgSkill || null == cfgSkill._talnet || cfgSkill._talnet._tag != hero._tag)
                continue;

            if (skill.hero == 0)
            {
                foreach (var idle in hero._role)
                {
                    if (skill.characters.Contains(idle._role.ToString()))
                    {
                        result.Add(skill);
                        break;
                    }
                }
            }
            else
            {
                if (skill.hero == heroID)
                    result.Add(skill);
            }
        }

        return result;
    }

    /// <summary>
    /// 指定分类可用的技巧
    /// </summary>
    /// <param name="character"></param>
    /// <returns></returns>
    public List<EMTeamMember.MemberSkill> GetHeroSkill(string character)
    {
        List<EMTeamMember.MemberSkill> result = new List<EMTeamMember.MemberSkill>();

        foreach (var skill in _skills)
        {
            if (skill.hero == 0)
            {
                if (skill.characters.Contains(character))
                {
                    result.Add(skill);
                    break;
                }
            }
        }

        return result;
    }

    /// <summary>
    /// 获得指定英雄的技巧等级
    /// </summary>
    /// <param name="heroID"></param>
    /// <returns></returns>
    public int GetHeroSkillLevel(int heroID)
    {
        int level = 0;
        List<EMTeamMember.MemberSkill> skills = GetHeroSkill(heroID);
        foreach (var item in skills)
        {
            if (level < item.star)
                level = item.star;
        }
        return level;
    }

    public int GetHeroSkillLevel(string hero)
    {
        int level = 0;
        int heroID;
        if(int.TryParse(hero, out heroID))
        {
            level = GetHeroSkillLevel(heroID);
        }
        else
        {
            List<EMTeamMember.MemberSkill> skills = GetHeroSkill(hero);
            foreach (var item in skills)
            {
                if (level < item.star)
                    level = item.star;
            }
        }

        return level;
    }

    /// <summary>
    /// 获得指定英雄的理解数量
    /// </summary>
    /// <param name="hero"></param>
    /// <returns></returns>
    public virtual int GetHeroUnderstand(string hero)
    {
        return 0;
    }

    public virtual EMTeamMember GetTeamMember()
    {
        EMTeamMember member = new EMTeamMember();
        member._role = this;
        member._isPlayerMember = true;
        member.AddKnowledge(1, 1);

        member._data.endurance = 20;
        member.ResetEndurance();

        member._data.nation = EMNation.CHN;

        member.ResetEmotion();
        member.ResetMorale();

        member._spirit = _spiritCurrent;
        member._spiritLimit = _spiritLimit;
        member._stress = _stressCurrent;
        member._stressLimit = _stressLimit;

        member._data.nickName = _nickName;
        member._data.name = _name;
        member._data.lastName = "";
        member._data.firstName = "";

        member._data.position = new string[1] { _position.ToString() };

        member._data.abilityNew = new float[5];
        for (int i = 0; i < 5; i++)
        {
            member._data.abilityNew[i] = _gamerAbility[i] + GetBuff_Ability((EMGameAblilityMoba)(i + 1));
        }

        member.skills = _skills;

        member._activedTalents = _talents;

        return member;
    }

    /// <summary>
    /// 选手实例ID,非配置ID
    /// </summary>
    /// <returns></returns>
    public virtual uint GetGameID()
    {
        return _id;
    }

    public virtual void AddTalent(uint talent)
    {
        if (_talents.Contains(talent))
            return;

        _talents.Add(talent);
    }

    public virtual bool AddGameExp(float exp)
    {
        _gamerExp += exp;
        float levelupExp = LEVELUP_EXP;
        if (_gamerExp >= levelupExp)
        {
            while(_gamerExp >= levelupExp)
            {
                LevelUp();
                _gamerExp -= levelupExp;
                levelupExp = LEVELUP_EXP;
            }

            return true;
        }

        return false;
    }

    public virtual void LevelUp()
    {
        _level++;
    }

    /// <summary>
    /// 选手升级需要的经验
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    public float LEVELUP_EXP
    {
        get
        {
            //升级需要的经验 
            return GetLevelUpExp(_level);
        }
    }

    public float GetLevelUpExp(int level)
    {
        float exp = Mathf.CeilToInt(18 * Mathf.Pow(1.1f, level - 1));
        return exp;
    }

    public virtual void FansChange(int change)
    {
        Fans += change;
        if (Fans < 0)
            Fans = 0;
    }

    public void StressChange(float value)
    {
        _stressCurrent += value;
        if (_stressCurrent < 0)
            _stressCurrent = 0;
        if (_stressCurrent > _stressLimit)
            _stressCurrent = _stressLimit;
    }

    public void SpiritChange(float value)
    {
        _spiritCurrent += value;
        if (_spiritCurrent < 0)
            _spiritCurrent = 0;
        if (_spiritCurrent > _spiritLimit)
            _spiritCurrent = _spiritLimit;
    }

    #region Base Info
    public virtual Sprite GetRoleHalfImage()
    {
        return null;
    }

    public virtual Sprite GetRoleHeadImage()
    {
        return null;
    }

    public virtual string GetRoleDesc()
    {
        return "";
    }

    public virtual GameObject GetRolePrefab()
    {
        return null;
    }
    #endregion
}