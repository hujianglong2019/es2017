using UnityEngine;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public partial class EMTeamMember
{
    [Serializable]
    public class MemberSkillData
    {
        public int id; 
        public int level;

        public int star;

        public bool hide;

        public MemberSkillData(int id, int level, bool hide = false)
        {
            this.id = id;
            this.level = level;
            this.hide = hide;
        }
    }

    [Serializable]
    public class MemberSkill
    {
        public int index;
        public EMMobaSkillType type;
        public int star;
        public int skill;
        public int hero;
        public EMCharacter character;
        public int hideTimes;

        public uint attack;
        public uint effect;

        public MemberSkill(EMMobaSkillType type, int star, int skill, int hero, EMCharacter character)
        {
            this.type = type;
            this.star = star;
            this.skill = skill;
            this.hero = hero;
            this.character = character;
        }

        public bool isHide
        {
            get
            {
                return hideTimes > 0;
            }
        }

        public float HideProbability
        {
            get
            {
                if (hideTimes >= 5)
                    return 1;
                else if (hideTimes >= 3)
                    return 0.8f;
                else if (hideTimes > 0)
                    return 0.5f;
                return 0;
            }
        }

        public List<string> characters
        {
            get
            {
                if(hero > 0)
                {
                    if(GameManager.Instance._gameMode == GameMode.Club)
                        return new List<string>(LuaManager.Instance._cfgGetHeroData(hero).role);
                    else
                    {
                        List<string> result = new List<string>();
                        foreach (var item in GameManager.Instance._careerGame._championManager.GetChampion((uint)hero)._role)
                        {
                            result.Add(item._role.ToString());
                        }
                        return result;
                    }
                }
                else
                {
                    return new List<string> { character.ToString() };
                }
            }
        }
    }

    [Serializable]
    public class MemberSkillItem
    {
        public EMMobaUnderstandType type;
        public int level;
        public string param;

        public MemberSkillItem(EMMobaUnderstandType type, int level, string param = null)
        {
            this.type = type;
            this.level = level;
            this.param = param;
        }

        public bool IsHeroUnderstand
        {
            get
            {
                return type == EMMobaUnderstandType.HeroSpecified || type == EMMobaUnderstandType.HeroCharacter;
            }
        }

        public bool IsSpecifiedHeroUnderstand
        {
            get
            {
                return type == EMMobaUnderstandType.HeroSpecified;
            }
        }

        public string GetTypeName()
        {
            string str = Language.Instance.GetText("skillunderstand." + type.ToString());
            return str;
        }

        public string GetName()
        {
            if (type == EMMobaUnderstandType.MeleeContinuous
                || type == EMMobaUnderstandType.MeleeBurst
                || type == EMMobaUnderstandType.RemotePoke
                || type == EMMobaUnderstandType.Creeps
                || type == EMMobaUnderstandType.Support
                || type == EMMobaUnderstandType.Harry)
            {
                string str = Language.Instance.GetText("skillunderstand." + type.ToString());
                return str;
            }
            else if (type == EMMobaUnderstandType.HeroCharacter)
            {
                string str = Language.Instance.GetText("word.mcm_" + param);
                return str;
            }
            else if (type == EMMobaUnderstandType.HeroSpecified)
            {
                string str;
                if (GameManager.Instance._gameMode == GameMode.Club)
                {
                    LuaManager.CfgChampions hero = LuaManager.Instance._cfgGetHeroData(int.Parse(this.param));
                    str = Language.Instance.GetText(hero.name);
                }
                else
                {
                    str = Language.Instance.GetText(GameManager.Instance._careerGame._championManager.GetChampion(uint.Parse(this.param))._name);
                }
                return str;
            }

            return "";
        }

        public string GetDesc()
        {
            string str = Language.Instance.GetText("skillunderstanddes." + type.ToString());
            return str;
        }
    }

    private List<MemberSkill> _skills;
    /// <summary>
    /// MOBA:英雄技巧
    /// </summary>
    public List<MemberSkill> skills
    {
        get
        {
            if (null == _skills)
            {
                _skills = new List<MemberSkill>();
            }
            return _skills;
        }
        set
        {
            _skills = value;
        }
    }


    /// <summary>
    /// 选手获得新技巧
    /// </summary>
    /// <param name="id"></param>
    public MemberSkill AddSkill(EMMobaSkillType type, int star, int effect, int hero, EMCharacter character, int hideTimes = 0)
    {
        MemberSkill skill = new MemberSkill(type, star, effect, hero, character);
        if (skills.Count == 0)
            skill.index = 1;
        else
            skill.index = skills[skills.Count - 1].index + 1;

        skill.hideTimes = hideTimes;

        skills.Add(skill);

        return skill;
    }
    public void AddSkill(MemberSkill skill)
    {
        MemberSkill newSkill = AddSkill(skill.type, skill.star, skill.skill, skill.hero, skill.character, 5);

        newSkill.attack = skill.attack;
        newSkill.effect = skill.effect;
    }

    public MemberSkill GetSkill(int index)
    {
        foreach (var item in skills)
        {
            if (item.index == index)
                return item;
        }
        return null;
    }

    private List<MemberSkillItem> _skillItems;
    /// <summary>
    /// MOBA:英雄技巧理解
    /// </summary>
    public List<MemberSkillItem> skillItems
    {
        get
        {
            if (null == _skillItems)
                _skillItems = new List<MemberSkillItem>();
            return _skillItems;
        }
        set
        {
            _skillItems = value;
        }
    }

    private Dictionary<string, int> _understandExp;
    public Dictionary<string, int> understandExp
    {
        get
        {
            if(null == _understandExp)
            {
                _understandExp = new Dictionary<string, int>();

                // 旧存档理解转经验
                if (null != _skillItems)
                {
                    foreach (var item in _skillItems)
                    {
                        if (!string.IsNullOrEmpty(item.param))
                            ChangeTargetHeroUnderstandExp(item.param, LuaManager.Instance.GetHeroUnderstandConsume(item.level));
                    }
                }
            }
            return _understandExp;
        }
    }

    public int HeroUnderstandCount
    {
        get
        {
            int count = 0;
            foreach (var item in skillItems)
            {
                if (item.IsHeroUnderstand)
                    count++;
            }
            return count;
        }
    }

    public int SkillUnderstandCount
    {
        get { return skillItems.Count - HeroUnderstandCount; }
    }

    /// <summary>
    /// 获得新技巧理解 param:技巧理解null 特定英雄理解id 类别英雄理解EMCharacter
    /// </summary>
    /// <param name="type"></param>
    /// <param name="level"></param>
    public void AddSkillUnderstanding(EMMobaUnderstandType type, int level, string param = null)
    {
        MemberSkillItem item = new MemberSkillItem(type, level);
        if(item.IsHeroUnderstand)
        {
            if (HeroUnderstandCount >= EMDataFunctionTeamMember.HeroUnderstandMax)
                return;
        }
        else
        {
            if (SkillUnderstandCount >= EMDataFunctionTeamMember.SkillUnderstandMax)
                return;
        }
        item.param = param;
        skillItems.Add(item);
    }

    /// <summary>
    /// 消耗技巧理解
    /// </summary>
    /// <param name="type"></param>
    /// <param name="level"></param>
    /// <param name="param"></param>
    public void CostSkillUnderstanding(EMMobaUnderstandType type, int level, string param = null)
    {
        for (int i = 0; i < skillItems.Count; i++)
        {
            if(skillItems[i].type == type && skillItems[i].level == level && skillItems[i].param == param)
            {
                skillItems.RemoveAt(i);
                break;
            }
        }
    }

    /// <summary>
    /// 获得指定英雄的可用技巧
    /// </summary>
    /// <param name="heroID"></param>
    /// <returns></returns>
    public List<MemberSkill> GetHeroSkill(int heroID)
    {
        List<MemberSkill> result = new List<MemberSkill>();

        if (GameManager.Instance._gameMode == GameMode.Club)
        {
            LuaManager.CfgChampions hero = LuaManager.Instance._cfgGetHeroData(heroID);

            foreach (var skill in skills)
            {
                if (skill.hero == 0)
                {
                    foreach (var idle in hero.role)
                    {
                        if (skill.characters.Contains(idle))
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
        }
        else
        {
            CfgChampionNew hero = GameManager.Instance._careerGame._championManager.GetChampion((uint)heroID);
            foreach (var skill in skills)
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
        }

        return result;
    }

    /// <summary>
    /// 获得指定英雄的可用技巧Fade
    /// </summary>
    /// <param name="heroID"></param>
    /// <returns></returns>
    public List<MemberSkill> GetHeroSkillFade(int heroID)
    {
        List<MemberSkill> result = new List<MemberSkill>();

        if (GameManager.Instance._gameMode == GameMode.Club)
        {
            LuaManager.CfgChampions hero = LuaManager.Instance._cfgGetHeroData(heroID);

            foreach (var skill in skills)
            {
                if (skill.isHide)
                    continue;

                if (skill.hero == 0)
                {
                    foreach (var idle in hero.role)
                    {
                        if (skill.characters.Contains(idle))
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
        }
        else
        {
            CfgChampionNew hero = GameManager.Instance._careerGame._championManager.GetChampion((uint)heroID);

            foreach (var skill in skills)
            {
                if (skill.isHide)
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
        }

        return result;
    }

    /// <summary>
    /// 获得可以合成高级技能的英雄ID
    /// </summary>
    /// <returns></returns>
    public int GetCanResearchSkillHero()
    {
        List<EMTeamMember.MemberSkillData> heroSkills = this.HeroPool();

        int maxLevel = int.MinValue;
        int heroId = -1;
        foreach (var heroSkill in heroSkills)
        {
            int level = this.GetHeroSkillLevel(heroSkill.id);
            int exp = this.GetTargetHeroUnderstandExp(heroSkill.id.ToString());
            if (level < 5)
            {
                int needExp = LuaManager.Instance.GetHeroUnderstandConsume(level + 1);
                if (exp > needExp)
                {
                    if(level> maxLevel)
                    {
                        maxLevel = level;
                        heroId = heroSkill.id;
                    }
                }
            }
        }

        return heroId;
    }

    /// <summary>
    /// 获得指定英雄的技巧等级
    /// </summary>
    /// <param name="heroID"></param>
    /// <returns></returns>
    public int GetHeroSkillLevel(int heroID)
    {
        int level = 0;
        List<MemberSkill> skills = GetHeroSkill(heroID);
        foreach (var item in skills)
        {
            if (level < item.star)
                level = item.star;
        }
        return level;
    }

    /// <summary>
    /// 获取按技巧等级排序后的英雄列表
    /// </summary>
    /// <returns></returns>
    public List<PlayerHeroData> GetHeroListSortedByLevel()
    {
        List<PlayerHeroData> list = new List<PlayerHeroData>();

        if (GameManager.Instance._gameMode == GameMode.Club)
        {
            foreach (var item in LuaManager.Instance._champions)
            {
                PlayerHeroData data = new PlayerHeroData()
                {
                    hero = item.Value.id,
                    level = GetHeroSkillLevel(item.Value.id),
                    exp = GetTargetHeroUnderstandExp(item.Value.id.ToString())
                };

                list.Add(data);
            }
        }
        else
        {
            foreach (var item in GameManager.Instance._careerGame._championManager._Champions)
            {
                PlayerHeroData data = new PlayerHeroData()
                {
                    hero = (int)item.ID,
                    level = GetHeroSkillLevel((int)item.ID),
                    exp = GetTargetHeroUnderstandExp(item.ID.ToString())
                };

                list.Add(data);
            }
        }

        list.Sort((y, x) =>
        {
            if (x.level != y.level)
                return x.level.CompareTo(y.level);
            return x.exp.CompareTo(y.exp);
        });

        return list;
    }

    /// <summary>
    /// 获得指定英雄的技巧等级，不考虑隐藏状态技巧
    /// </summary>
    /// <param name="heroID"></param>
    /// <returns></returns>
    public int GetHeroSkillLevelFade(int heroID)
    {
        int level = 0;
        List<MemberSkill> skills = GetHeroSkill(heroID);
        foreach (var item in skills)
        {
            if (!item.isHide && level < item.star)
                level = item.star;
        }
        return level;
    }

    /// <summary>
    /// 获得指定英雄的技巧等级，考虑隐藏状态技巧
    /// </summary>
    /// <param name="heroID"></param>
    /// <returns></returns>
    public int GetHeroSkillLevelRandom(int heroID, System.Random random)
    {
        int level = 0;
        List<MemberSkill> skills = GetHeroSkill(heroID);
        foreach (var item in skills)
        {
            if (level < item.star)
            {
                if(item.isHide)
                {
                    if(Utility.RandomValid(random, 0, 1, item.HideProbability)) //成功隐藏
                    {
                        continue;
                    }
                }
                level = item.star;
            }
        }
        return level;
    }

    //public bool IsHeroHide(int heroID)
    //{
    //    List<MemberSkill> skills = GetHeroSkill(heroID);
    //    foreach (var item in skills)
    //    {
    //        if (item.isHide)
    //            return true;
    //    }
    //    return false;
    //}

    /// <summary>
    /// 获取选手英雄池信息
    /// </summary>
    public List<MemberSkillData> HeroPool(SkillHideType type = SkillHideType.Real, int seed = 0)
    {
        List<MemberSkillData> pool = new List<MemberSkillData>();

        if (GameManager.Instance._gameMode == GameMode.Club)
        {
            if (type == SkillHideType.Real)
            {
                foreach (var hero in LuaManager.Instance._champions)
                {
                    pool.Add(new MemberSkillData(hero.Key, GetHeroSkillLevel(hero.Key)));
                }
            }
            else if (type == SkillHideType.Fade)
            {
                foreach (var hero in LuaManager.Instance._champions)
                {
                    int level = GetHeroSkillLevelFade(hero.Key);
                    int levelFade = GetHeroSkillLevelFade(hero.Key);
                    pool.Add(new MemberSkillData(hero.Key, levelFade, levelFade < level));
                }
            }
            else if (type == SkillHideType.Random)
            {
                System.Random r = new System.Random(seed);
                foreach (var hero in LuaManager.Instance._champions)
                {
                    int level = GetHeroSkillLevelFade(hero.Key);
                    int levelRandom = GetHeroSkillLevelRandom(hero.Key, r);
                    pool.Add(new MemberSkillData(hero.Key, levelRandom, levelRandom < level));
                }
            }
        }
        else
        {
            if (type == SkillHideType.Real)
            {
                foreach (var hero in GameManager.Instance._careerGame._championManager._Champions)
                {
                    pool.Add(new MemberSkillData((int)hero.ID, GetHeroSkillLevel((int)hero.ID)));
                }
            }
            else if (type == SkillHideType.Fade)
            {
                foreach (var hero in GameManager.Instance._careerGame._championManager._Champions)
                {
                    int id = (int)hero.ID;
                    int level = GetHeroSkillLevelFade(id);
                    int levelFade = GetHeroSkillLevelFade(id);
                    pool.Add(new MemberSkillData(id, levelFade, levelFade < level));
                }
            }
            else if (type == SkillHideType.Random)
            {
                System.Random r = new System.Random(seed);
                foreach (var hero in GameManager.Instance._careerGame._championManager._Champions)
                {
                    int id = (int)hero.ID;
                    int level = GetHeroSkillLevelFade(id);
                    int levelRandom = GetHeroSkillLevelRandom(id, r);
                    pool.Add(new MemberSkillData(id, levelRandom, levelRandom < level));
                }
            }
        }

        return pool;
    }

    /// <summary>
    /// 获得选手英雄池消耗
    /// </summary>
    public float MemberSkillCost
    {
        get
        {
            float result = 0;
            foreach (var skill in skills)
            { 
                result += LuaManager.Instance.GetMobaSkillCost(skill.star, skill.hero);
            }

            return result;
        }
    }

    /// <summary>
    /// 修改指定英雄的理解经验
    /// </summary>
    /// <param name="param"></param>
    /// <param name="exp"></param>
    public void ChangeTargetHeroUnderstandExp(string param, int exp)
    {
        if (!understandExp.ContainsKey(param))
            understandExp.Add(param, exp);
        else
            understandExp[param] += exp;

        understandExp[param] = Mathf.Clamp(understandExp[param], 0, 1000);
    }

    /// <summary>
    /// 获取指定英雄的理解经验
    /// </summary>
    /// <param name="param">英雄ID或定位string</param>
    /// <returns></returns>
    public int GetTargetHeroUnderstandExp(string param)
    {
        int value = 0;
        if(understandExp.TryGetValue(param, out value))
        {
            if (value > 1000)
                value = 1000;
        }
        return value;
    }

    /// <summary>
    /// 获取指定英雄指定等级的理解数量
    /// </summary>
    /// <param name="hero"></param>
    /// <param name="level"></param>
    /// <returns></returns>
    public int GetTargetHeroUnderstandCountByLevel(int hero, int level)
    {
        int count = 0;

        string heroStr = hero.ToString();

        foreach (var item in skillItems)
        {
            if(item.level == level && item.param == heroStr)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>
    /// 获取指定英雄指定等级的通用理解数量
    /// </summary>
    /// <param name="hero"></param>
    /// <param name="level"></param>
    /// <returns></returns>
    public List<int> GetTargetCommonUnderstandCountByLevel(int hero, int level)
    {
        List<int> count = new List<int>();

        List<string> heroStr;
        
        if(GameManager.Instance._gameMode == GameMode.Club)
            heroStr= new List<string>(LuaManager.Instance._cfgGetHeroData(hero).role);
        else
        {
            heroStr = new List<string>();
            foreach (var role in GameManager.Instance._careerGame._championManager.GetChampion((uint)hero)._role)
            {
                heroStr.Add(role._role.ToString());
            }
        }

        for (int i = 0; i < heroStr.Count; i++)
        {
            count.Add(0);
        }

        foreach (var item in skillItems)
        {
            if (item.level == level)
            {
                for (int i = 0; i < heroStr.Count; i++)
                {
                    if (item.param == heroStr[i])
                        count[i]++;
                }
            }
        }

        return count;
    }

    /// <summary>
    /// 是否存在指定英雄理解可用技巧理解
    /// </summary>
    /// <param name="hero"></param>
    /// <returns></returns>
    public bool SkillUnderstandForHeroEnough(int hero)
    {
        List<EMMobaUnderstandType> avaliable = new List<EMMobaUnderstandType>();
        avaliable.AddRange(LuaManager.Instance.GetMobaUnderstandTypeOther());

        if (GameManager.Instance._gameMode == GameMode.Club)
        {
            foreach (var item in LuaManager.Instance._cfgGetHeroData(hero).role)
            {
                avaliable.AddRange(LuaManager.Instance.GetMobaUnderstandTypeByHeroCharacter(item));
            }
        }
        else
        {
            foreach (var item in GameManager.Instance._careerGame._championManager.GetChampion((uint)hero)._role)
            {
                avaliable.AddRange(LuaManager.Instance.GetMobaUnderstandTypeByHeroCharacter(item._role.ToString()));
            }
        }

        foreach (var item in skillItems)
        {
            if (avaliable.Contains(item.type))
                return true;
        }

        return false;
    }

    /// <summary>
    /// 是否存在指定通用理解可用技巧理解
    /// </summary>
    /// <param name="hero"></param>
    /// <returns></returns>
    public bool SkillUnderstandForCommonEnough(string character)
    {
        List<EMMobaUnderstandType> avaliable = new List<EMMobaUnderstandType>();
        avaliable.AddRange(LuaManager.Instance.GetMobaUnderstandTypeOther());
        avaliable.AddRange(LuaManager.Instance.GetMobaUnderstandTypeByHeroCharacter(character));

        foreach (var item in skillItems)
        {
            if (avaliable.Contains(item.type))
                return true;
        }

        return false;
    }

    /// <summary>
    /// 指定英雄理解可用技巧理解index
    /// </summary>
    /// <param name="hero"></param>
    /// <returns></returns>
    public int GetSkillUnderstandForHeroIndex(int hero)
    {
        List<EMMobaUnderstandType> avaliable = new List<EMMobaUnderstandType>();
        avaliable.AddRange(LuaManager.Instance.GetMobaUnderstandTypeOther());

        if (GameManager.Instance._gameMode == GameMode.Club)
        {
            foreach (var item in LuaManager.Instance._cfgGetHeroData(hero).role)
            {
                avaliable.AddRange(LuaManager.Instance.GetMobaUnderstandTypeByHeroCharacter(item));
            }
        }
        else
        {
            foreach (var item in GameManager.Instance._careerGame._championManager.GetChampion((uint)hero)._role)
            {
                avaliable.AddRange(LuaManager.Instance.GetMobaUnderstandTypeByHeroCharacter(item._role.ToString()));
            }

        }

        List<MemberSkillItem> items = new List<MemberSkillItem>();
        foreach (var item in _skillItems)
        {
            if (!item.IsHeroUnderstand)
                items.Add(item);
        }

        for (int i = 0; i < items.Count; i++)
        {
            if (avaliable.Contains(items[i].type))
                return i;
        }

        return -1;
    }

    /// <summary>
    /// 指定通用理解可用技巧理解index
    /// </summary>
    /// <param name="hero"></param>
    /// <returns></returns>
    public int GetSkillUnderstandForCommonIndex(string character)
    {
        List<EMMobaUnderstandType> avaliable = new List<EMMobaUnderstandType>();
        avaliable.AddRange(LuaManager.Instance.GetMobaUnderstandTypeOther());
        avaliable.AddRange(LuaManager.Instance.GetMobaUnderstandTypeByHeroCharacter(character));

        List<MemberSkillItem> items = new List<MemberSkillItem>();
        foreach (var item in _skillItems)
        {
            if (!item.IsHeroUnderstand)
                items.Add(item);
        }

        for(int i = 0; i < items.Count; i ++)
        {
            if (avaliable.Contains(items[i].type))
                return i;
        }

        return -1;
    }
}

public enum SkillHideType
{
    Real,
    Fade,
    Random,
}

public struct PlayerHeroData
{
    public int hero;
    public int level;
    public int exp;
}

public class PlayerHeroAmountData
{
    public string hero;
    public int level;
    public int amount;
}