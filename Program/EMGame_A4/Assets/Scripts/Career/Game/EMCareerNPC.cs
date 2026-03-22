using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EMCareerNPC : EMCareerRole
{
    public const float LEVELUP_RELATION_VALUE = 100;
    public const float LEVELUP_RELATION_MAXVALUE = 10;

    public uint ID;

    public CfgCareerNPC CfgNPC
    {
        get
        {
            return GameManager.Instance._careerGame._npcManager.GetNpc(ID);
        }
    }

    public override void Init(CfgCareerRole role)
    {
        base.Init(role);

        _pickList = new List<uint>();
    }

    public void Init(CfgCareerNPC npc)
    {
        ID = npc.ID;
        Init(npc._roleData);
    }

    public override EMTeamMember GetTeamMember()
    {
        EMTeamMember member = base.GetTeamMember();
        member._data.id = (int)ID;
        return member;
    }

    public override uint GetGameID()
    {
        return ID;
    }

    public void AddSkill(EMTeamMember.MemberSkill newSkill)
    {
        if (_skills.Count == 0)
            newSkill.index = 1;
        else
            newSkill.index = _skills[_skills.Count - 1].index + 1;
        _skills.Add(newSkill);
    }

    public override void LevelUp()
    {
        float[] add = CfgNPC._roleData._addAbilityPerLevel;
        for (int i = 0; i < _gamerAbility.Length; i++)
        {
            _gamerAbility[i] += add[i];
        }

        _spiritLimit += CfgNPC._roleData._spirit._add;
        _stressLimit += CfgNPC._roleData._stress._add;

        base.LevelUp();
        SkillLevelUp();
    }

    /// <summary>
    /// 队友的英雄技巧成长
    /// </summary>
    void SkillLevelUp()
    {
        //随机1个现有的英雄技巧，专用英雄优先当前英雄池里没有，并且该技巧类型支持的，普通职业(lv1)，增加
        if (_level == 5 || _level == 10)
        {
            EMTeamMember.MemberSkill skill = Utility.Clone(GetTargetLevelSkill(1));
            uint hero = GetAvaliableSkillHero(skill.type, 1);
            if(hero > 0)
            {
                skill.hero = (int)hero;
                CfgChampionNew cfgHero = GameManager.Instance._careerGame._championManager.GetChampion(hero);
                CfgCareerTalentSkill cfgSkill = GameManager.Instance._careerGame._talentSkillManager.GetTalentSkill(skill.attack);
                if (null != cfgHero && null != cfgSkill)
                {
                    if (cfgHero._tag != cfgSkill._talnet._tag)
                    {
                        List<CfgCareerTalentSkill> skills = GameManager.Instance._careerGame._talentSkillManager.GetTargetTypeAndTagSkills(skill.type, cfgHero._tag);
                        if (skills.Count > 0)
                        {
                            skill.attack = skills[Utility.Random(GameManager.Instance._random, 0, skills.Count)]._talnet.ID;
                        }
                    }

                    AddSkill(skill);
                }
            }
        }
        //随机1个现有的英雄技巧（低于lv2)，升级技巧等级为，职业高手（lv2）
        else if (_level == 15 || _level == 20 || _level == 30)
        {
            GetTargetLevelSkill(1).star = 2;
        }
        //随机1个现有的英雄技巧（低于lv2)，升级技巧等级为，职业高手（lv2） 新增
        else if (_level == 25)
        {
            EMTeamMember.MemberSkill skill = Utility.Clone(GetTargetLevelSkill(1));
            uint hero = GetAvaliableSkillHero(skill.type, 1);
            if (hero > 0)
            {
                skill.hero = (int)hero;
                skill.star = 2;
                CfgChampionNew cfgHero = GameManager.Instance._careerGame._championManager.GetChampion(hero);
                CfgCareerTalentSkill cfgSkill = GameManager.Instance._careerGame._talentSkillManager.GetTalentSkill(skill.attack);
                if (null != cfgHero && null != cfgSkill)
                {
                    if (cfgHero._tag != cfgSkill._talnet._tag)
                    {
                        List<CfgCareerTalentSkill> skills = GameManager.Instance._careerGame._talentSkillManager.GetTargetTypeAndTagSkills(skill.type, cfgHero._tag);
                        if (skills.Count > 0)
                        {
                            skill.attack = skills[Utility.Random(GameManager.Instance._random, 0, skills.Count)]._talnet.ID;
                        }
                    }

                    AddSkill(skill);
                }
            }
        }
        //随机1个现有的英雄技巧（低于lv3)，升级技巧等级为，职业顶尖（lv3）
        else if (_level == 35 || _level == 40 || _level == 50)
        {
            GetTargetLevelSkill(2).star = 3;
        }
        //随机1个现有的英雄技巧（低于lv3)，升级技巧等级为，职业顶尖（lv3） 新增
        else if (_level == 45)
        {
            EMTeamMember.MemberSkill skill = Utility.Clone(GetTargetLevelSkill(2));
            uint hero = GetAvaliableSkillHero(skill.type, 2);
            if (hero > 0)
            {
                skill.star = 3;
                skill.hero = (int)hero;
                CfgChampionNew cfgHero = GameManager.Instance._careerGame._championManager.GetChampion(hero);
                CfgCareerTalentSkill cfgSkill = GameManager.Instance._careerGame._talentSkillManager.GetTalentSkill(skill.attack);
                if (null != cfgHero && null != cfgSkill)
                {
                    if (cfgHero._tag != cfgSkill._talnet._tag)
                    {
                        List<CfgCareerTalentSkill> skills = GameManager.Instance._careerGame._talentSkillManager.GetTargetTypeAndTagSkills(skill.type, cfgHero._tag);
                        if (skills.Count > 0)
                        {
                            skill.attack = skills[Utility.Random(GameManager.Instance._random, 0, skills.Count)]._talnet.ID;
                        }
                    }

                    AddSkill(skill);
                }
            }
        }
        //随机1个现有的英雄技巧（低于lv4)，升级技巧等级为，王者（lv4）
        else if (_level == 55 || _level == 60 || _level == 70)
        {
            GetTargetLevelSkill(3).star = 4;
        }
        //随机1个现有的英雄技巧（低于lv4)，升级技巧等级为，王者（lv4） 新增
        else if (_level == 45)
        {
            EMTeamMember.MemberSkill skill = Utility.Clone(GetTargetLevelSkill(3));
            uint hero = GetAvaliableSkillHero(skill.type, 3);
            if (hero > 0)
            {
                skill.star = 4;
                skill.hero = (int)hero;
                CfgChampionNew cfgHero = GameManager.Instance._careerGame._championManager.GetChampion(hero);
                CfgCareerTalentSkill cfgSkill = GameManager.Instance._careerGame._talentSkillManager.GetTalentSkill(skill.attack);
                if (null != cfgHero && null != cfgSkill)
                {
                    if (cfgHero._tag != cfgSkill._talnet._tag)
                    {
                        List<CfgCareerTalentSkill> skills = GameManager.Instance._careerGame._talentSkillManager.GetTargetTypeAndTagSkills(skill.type, cfgHero._tag);
                        if (skills.Count > 0)
                        {
                            skill.attack = skills[Utility.Random(GameManager.Instance._random, 0, skills.Count)]._talnet.ID;
                        }
                    }

                    AddSkill(skill);
                }
            }
        }
    }

    EMTeamMember.MemberSkill GetTargetLevelSkill(int level = 1)
    {
        List<EMTeamMember.MemberSkill> skills = new List<EMTeamMember.MemberSkill>();
        foreach (var s in _skills)
        {
            if (s.star <= level)
                skills.Add(s);
        }

        if (skills.Count > 0)
        {
            EMTeamMember.MemberSkill skill = skills[Utility.Random(GameManager.Instance._random, 0, skills.Count)];

            CfgCareerTalentSkill cfgSkill = GameManager.Instance._careerGame._talentSkillManager.GetTalentSkill(skill.attack);
            skill.type = cfgSkill._type;

            return skill;
        }
        else
        {
            EMTeamMember.MemberSkill skill = new EMTeamMember.MemberSkill(EMMobaSkillType.Dart, level, 0, 0, EMCharacter.Assassin);
            switch (_position)
            {
                case EMGamePositionMoba.Top:
                    skill.type = EMMobaSkillType.MeleeAttack;
                    List<uint> topHeroes = GameManager.Instance._careerGame._championManager.GetHeroByCharacter(EMCharacter.Tank);
                    skill.hero = (int)topHeroes[Utility.Random(GameManager.Instance._random, 0, topHeroes.Count)];
                    List<CfgCareerTalentSkill> topSkills = GameManager.Instance._careerGame._talentSkillManager.GetTargetTypeSkills(EMMobaSkillType.MeleeAttack);
                    skill.attack = topSkills[Utility.Random(GameManager.Instance._random, 0, topSkills.Count)]._talnet.ID;
                    skill.effect = GameManager.Instance._careerGame._talentSkillEffectManager._values[0].ID;
                    break;
                case EMGamePositionMoba.Jungle:
                    skill.type = EMMobaSkillType.MeleeAttack;
                    List<uint> jugHeroes = GameManager.Instance._careerGame._championManager.GetHeroByCharacter(EMCharacter.Fighters);
                    skill.hero = (int)jugHeroes[Utility.Random(GameManager.Instance._random, 0, jugHeroes.Count)];
                    List<CfgCareerTalentSkill> jugSkills = GameManager.Instance._careerGame._talentSkillManager.GetTargetTypeSkills(EMMobaSkillType.MeleeAttack);
                    skill.attack = jugSkills[Utility.Random(GameManager.Instance._random, 0, jugSkills.Count)]._talnet.ID;
                    skill.effect = GameManager.Instance._careerGame._talentSkillEffectManager._values[0].ID;
                    break;
                case EMGamePositionMoba.Mid:
                    skill.type = EMMobaSkillType.Dart;
                    List<uint> midHeroes = GameManager.Instance._careerGame._championManager.GetHeroByCharacter(EMCharacter.Master);
                    skill.hero = (int)midHeroes[Utility.Random(GameManager.Instance._random, 0, midHeroes.Count)];
                    List<CfgCareerTalentSkill> midSkills = GameManager.Instance._careerGame._talentSkillManager.GetTargetTypeSkills(EMMobaSkillType.RemotePoke);
                    skill.attack = midSkills[Utility.Random(GameManager.Instance._random, 0, midSkills.Count)]._talnet.ID;
                    skill.effect = GameManager.Instance._careerGame._talentSkillEffectManager._values[0].ID;
                    break;
                case EMGamePositionMoba.Adc:
                    skill.type = EMMobaSkillType.RemotePoke;
                    List<uint> adcHeroes = GameManager.Instance._careerGame._championManager.GetHeroByCharacter(EMCharacter.Shooter);
                    skill.hero = (int)adcHeroes[Utility.Random(GameManager.Instance._random, 0, adcHeroes.Count)];
                    List<CfgCareerTalentSkill> adcSkills = GameManager.Instance._careerGame._talentSkillManager.GetTargetTypeSkills(EMMobaSkillType.RemotePoke);
                    skill.attack = adcSkills[Utility.Random(GameManager.Instance._random, 0, adcSkills.Count)]._talnet.ID;
                    skill.effect = GameManager.Instance._careerGame._talentSkillEffectManager._values[0].ID;
                    break;
                case EMGamePositionMoba.Support:
                    skill.type = EMMobaSkillType.Protect;
                    List<uint> supHeroes = GameManager.Instance._careerGame._championManager.GetHeroByCharacter(EMCharacter.Support);
                    skill.hero = (int)supHeroes[Utility.Random(GameManager.Instance._random, 0, supHeroes.Count)];
                    List<CfgCareerTalentSkill> supSkills = GameManager.Instance._careerGame._talentSkillManager.GetTargetTypeSkills(EMMobaSkillType.Protect);
                    skill.attack = supSkills[Utility.Random(GameManager.Instance._random, 0, supSkills.Count)]._talnet.ID;
                    skill.effect = GameManager.Instance._careerGame._talentSkillEffectManager._values[0].ID;
                    break;
            }
            return skill;
        }
    }

    uint GetAvaliableSkillHero(EMMobaSkillType skillType, int level = 1)
    {
        List<uint> avaliableHeroes = GetHeroBySkillType(skillType);
        foreach (var s in _skills)
        {
            if (s.star == level)
                avaliableHeroes.Remove((uint)s.hero);
        }

        //检查天赋可用
        List<EMCharacter> avaliableCharacter = new List<EMCharacter>();
        foreach (var talent in _talents)
        {
            CfgCareerTalent cfgTalent = GameManager.Instance._careerGame._talentManager.GetTalent(talent);
            foreach (var character in cfgTalent._heroRequire)
            {
                if (!avaliableCharacter.Contains(character))
                {
                    avaliableCharacter.Add(character);
                }
            }
        }
        if(avaliableCharacter.Count > 0)
        {
            List<uint> characterHero = new List<uint>();
            foreach (var hero in avaliableHeroes)
            {
                CfgChampionNew cfgHero = GameManager.Instance._careerGame._championManager.GetChampion(hero);
                if(null != cfgHero._role.Find((n)=>(avaliableCharacter.Contains(n._role))))
                {
                    characterHero.Add(hero);
                }
            }

            if (characterHero.Count > 0)
                avaliableHeroes = characterHero;
        }

        if (avaliableHeroes.Count > 0)
        {
            return avaliableHeroes[Utility.Random(GameManager.Instance._random, 0, avaliableHeroes.Count)];
        }

        return 0;
    }

    /// <summary>
    /// 指定技巧类型对应的英雄
    /// </summary>
    /// <param name="skill"></param>
    /// <returns></returns>
    List<uint> GetHeroBySkillType(EMMobaSkillType skill)
    {
        List<uint> result = new List<uint>();

        foreach (var character in LuaManager.Instance.GetHeroCharacterBySkillType(skill))
        {
            List<uint> heroes = GameManager.Instance._careerGame._championManager.GetHeroByCharacter(character);
            foreach (var h in heroes)
            {
                if (!result.Contains(h))
                    result.Add(h);
            }
        }

        return result;
    }

    #region Base Info
    public override Sprite GetRoleHalfImage()
    {
        return CfgNPC._roleData._imageHalf;
    }

    public override Sprite GetRoleHeadImage()
    {
        return CfgNPC._roleData._imageHead;
    }

    #endregion
}