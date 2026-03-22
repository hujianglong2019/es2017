using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class EMResearchManager
{
    [Serializable]
    public class Research
    {
        public int member;
        public List<ResearchMaterial> material;
        public int coach;
        public int time;
        public int timeTotal;
        public EMTeamMember.MemberSkill result;
        public EMTeamMember.FpsSkill resultFps;

        public virtual bool IsSkillResearch
        {
            get
            {
                if (null == material)
                    return false;
                return material.Count > 1;
            }
        }
    }

    [Serializable]
    public class ResearchNew : Research
    {
        public string materialType;

        public override bool IsSkillResearch
        {
            get
            {
                return true;
            }
        }
    }

    [Serializable]
    public class ResearchMaterial
    {
        public int id;
        public int level;
        public string param;
        public ResearchMaterial(int id, int level, string param)
        {
            this.id = id;
            this.level = level;
            this.param = param;
        }
        public ResearchMaterial(ResearchMaterial material)
        {
            id = material.id;
            level = material.level;
            param = material.param;
        }
        public ResearchMaterial(EMTeamMember.MemberSkillItem item)
        {
            id = (int)item.type;
            level = item.level;
            param = item.param;
        }

        public EMTeamMember.MemberSkillItem ChangeToSkillItem()
        {
            return new EMTeamMember.MemberSkillItem((EMMobaUnderstandType)id, level, param);
        }

        public EMTeamMember.FpsKnowlegde ChangeToFpsKnowlegde()
        {
            return new EMTeamMember.FpsKnowlegde(id, level, param);
        }

        public EMTeamMember.FpsSkill ChangeToFpsSkill()
        {
            int mapId = 0;
            if (int.TryParse(param, out mapId))
            {
                return new EMTeamMember.FpsSkill(id, level, mapId);
            }
            return null;
        }
    }

    private List<Research> _researches;
    public List<Research> researches
    {
        get
        {
            if (null == _researches)
                _researches = new List<Research>();
            return _researches;
        }
    }

    private List<ResearchNew> _researchesNew;
    public List<ResearchNew> researchesNew
    {
        get
        {
            if (null == _researchesNew)
                _researchesNew = new List<ResearchNew>();
            return _researchesNew;
        }
    }

    public EMResearchManager()
    {
        _researches = new List<Research>();
        _researchesNew = new List<ResearchNew>();
    }

    public void Continue()
    {
        for(int i = _researches.Count - 1; i >= 0; i --)
        {
            if(null == _researches[i])
            {
                _researches.RemoveAt(i);
                continue;
            }

            _researches[i].time -= 1;
            if(_researches[i].time <= 0)
            {
                if (GameManager.Instance._game.gameType == EMGameType.FPS)
                {
                    //发送研究完成邮件
                    if (_researches[i].IsSkillResearch)
                        GameManager.Instance._game._emailManager.SendPlayerMapSkillResearchFinished(_researches[i]);
                    else
                        GameManager.Instance._game._emailManager.SendPlayerMapKnowledgeResearchFinished(_researches[i]);
                }
                else if (GameManager.Instance._game.gameType == EMGameType.MOBA)
                {
                    //发送研究完成邮件
                    //if (_researches[i].IsSkillResearch)
                    //    GameManager.Instance._game._emailManager.SendPlayerHeroSkillResearchFinished(_researches[i]);
                    //else
                    //    GameManager.Instance._game._emailManager.SendPlayerHeroUnderstandResearchFinished(_researches[i]);
                }

                _researches.RemoveAt(i);
            }
        }

        for (int i = 0; i < researchesNew.Count; i++)
        {
            if (null == researchesNew[i])
            {
                researchesNew.RemoveAt(i);
                continue;
            }

            researchesNew[i].time -= 1;
            if(researchesNew[i].time <= 0)
            {
                if (GameManager.Instance._game.gameType == EMGameType.FPS)
                {
                    //发送研究完成邮件
                    //if (_researches[i].IsSkillResearch)
                    //    GameManager.Instance._game._emailManager.SendPlayerMapSkillResearchFinished(_researches[i]);
                    //else
                    //    GameManager.Instance._game._emailManager.SendPlayerMapKnowledgeResearchFinished(_researches[i]);
                }
                else if (GameManager.Instance._game.gameType == EMGameType.MOBA)
                {
                    //发送研究完成邮件
                    GameManager.Instance._game._emailManager.SendPlayerHeroSkillResearchFinished(researchesNew[i]);
                }

                researchesNew.RemoveAt(i);
            }
        }
    }

    public void StartMobaHeroSkillResearch(int member, List<ResearchMaterial> material, int coach)
    {
        if(null == _researches.Find((a)=>(a.member == member)))
        {
            Research research = new Research();
            research.member = member;
            research.material = material;
            research.coach = coach;

            EMTeamMember.MemberSkillItem baseMaterial = material[0].ChangeToSkillItem();

            int effect = LuaManager.Instance.GetMobaSkillFormulaProduct(research);

            EMMobaSkillType type = LuaManager.Instance.GetCfgMobaSkill(effect).skillType;

            int hero = baseMaterial.type == EMMobaUnderstandType.HeroSpecified ? int.Parse(baseMaterial.param) : 0;

            EMCharacter character = baseMaterial.type == EMMobaUnderstandType.HeroCharacter ? (EMCharacter)Enum.Parse(typeof(EMCharacter), baseMaterial.param) : EMCharacter.NONE;

            research.result = new EMTeamMember.MemberSkill(type, baseMaterial.level, effect, hero, character);

            EMTeamMember m = GameManager.Instance._game.GetTeamMember(member);
            foreach (var item in material)
            {
                m.CostSkillUnderstanding((EMMobaUnderstandType)item.id, item.level, item.param);
            }

            int time = GetResearchTime(baseMaterial, coach, m);

            research.timeTotal = research.time = time;

            _researches.Add(research);
        }
    }

    public void StartFPSMapSkillResearch(int member, List<ResearchMaterial> material, int coach)
    {
        if (null == _researches.Find((a) => (a.member == member)))
        {
            Research research = new Research();
            research.member = member;
            research.material = material;
            research.coach = coach;

            EMTeamMember m = GameManager.Instance._game.GetTeamMember(member);
            EMTeamMember.FpsKnowlegde baseMaterial = material[0].ChangeToFpsKnowlegde();
            int time = GetResearchTime(baseMaterial, coach, m);
            research.timeTotal = research.time = time;

            EMTeamMember.FpsSkill skill = material[1].ChangeToFpsSkill();
            research.resultFps = skill;

            _researches.Add(research);
        }
    }

    public void StartUnderstandResearch(int member, ResearchMaterial material)
    {
        if (null == _researches.Find((a) => (a.member == member)))
        {
            Research research = new Research();
            research.member = member;
            research.material = new List<ResearchMaterial>();
            research.material.Add(material);
            EMTeamMember m = GameManager.Instance._game.GetTeamMember(member);
            research.timeTotal = research.time = LuaManager.Instance.GetHeroUnderstandTime(material.level + 1);
            _researches.Add(research);
            for (int i = 0; i < LuaManager.Instance.GetHeroUnderstandConsume(material.level + 1); i++)
            {
                m.CostSkillUnderstanding((EMMobaUnderstandType)material.id, material.level, material.param);
            }
        }
    }

    public void StartMobaSkillResearch(EMTeamMember member, string material, EMMobaSkillType type, int level, int coach)
    {
        if (null == researchesNew.Find((a) => (a.member == member._data.id)))
        {
            //可用技巧
            List<int> avaliableSkills = new List<int>();

            foreach (var skill in LuaManager.Instance.GetAvaliableSkillEffectBySkillType(type))
            {
                if (!avaliableSkills.Contains(skill))
                    avaliableSkills.Add(skill);
            }

            ResearchNew research = new ResearchNew();
            research.member = member._data.id;
            research.materialType = material;
            research.coach = coach;
            research.timeTotal = research.time = LuaManager.Instance.GetHeroUnderstandTime(level);

            int hero = 0;
            if(int.TryParse(material, out hero))
                research.result = new EMTeamMember.MemberSkill(type, level, avaliableSkills[Utility.Random(GameManager.Instance._random, 0, avaliableSkills.Count)], hero, EMCharacter.NONE);
            else
                research.result = new EMTeamMember.MemberSkill(type, level, avaliableSkills[Utility.Random(GameManager.Instance._random, 0, avaliableSkills.Count)], 0, (EMCharacter)Enum.Parse(typeof(EMCharacter), material));

            researchesNew.Add(research);

            member.ChangeTargetHeroUnderstandExp(material, -LuaManager.Instance.GetHeroUnderstandConsume(level));
        }
    }

    /// <summary>
    /// Fps Map Knowledge Research
    /// </summary>
    /// <param name="member"></param>
    /// <param name="material"></param>
    public void StartFpsKnowledgeResearch(int member, ResearchMaterial material,int days)
    {
        if (null == _researches.Find((a) => (a.member == member)))
        {
            Research research = new Research();
            research.member = member;
            research.material = new List<ResearchMaterial>();
            research.material.Add(material);
            EMTeamMember m = GameManager.Instance._game.GetTeamMember(member);
            research.timeTotal = research.time = days;
            _researches.Add(research);
        }
    }

    public int GetResearchTime(EMTeamMember.MemberSkillItem understand, int coach, EMTeamMember m)
    {
        /** 英雄专用技巧  4天
            通用技巧    6天
            教练的减少时间作用
            技巧星级 教练对应选手位置的属性 研发减少天数
            5       > 70                 - 1
            4       > 60                 - 1
            3       > 50                 - 2
            2       > 40                 - 2
            1       > 30                 - 2  **/
        int time = understand.type == EMMobaUnderstandType.HeroSpecified ? 4 : 6;
        EMStaff staffCoach = GameManager.Instance._game.GetStaff(coach);
        float ability = staffCoach._data.ability[(int)m.MobaPosition];
        int star = understand.level;
        if (star == 5 && ability > 70)
            time -= 1;
        else if (star == 4 && ability > 60)
            time -= 1;
        else if (star == 3 && ability > 50)
            time -= 2;
        else if (star == 2 && ability > 40)
            time -= 2;
        else if (star == 1 && ability > 30)
            time -= 2;

        return time;
    }

    public int GetResearchTime(EMTeamMember.FpsKnowlegde mapKnowlegde, int coach, EMTeamMember m)
    {
        /** 英雄专用技巧  4天
            通用技巧    6天
            教练的减少时间作用
            技巧星级 教练对应选手位置的属性 研发减少天数
            5       > 70                 - 1
            4       > 60                 - 1
            3       > 50                 - 2
            2       > 40                 - 2
            1       > 30                 - 2  **/
        int time = 6;
        EMStaff staffCoach = GameManager.Instance._game.GetStaff(coach);
        float ability = staffCoach._data.ability[(int)m.FpsPositon[0]];
        int star = mapKnowlegde.level;
        if (star == 5 && ability > 70)
            time -= 1;
        else if (star == 4 && ability > 60)
            time -= 1;
        else if (star == 3 && ability > 50)
            time -= 2;
        else if (star == 2 && ability > 40)
            time -= 2;
        else if (star == 1 && ability > 30)
            time -= 2;

        return time;
    }

    public bool IsMemberResearching(int memberId)
    {
        foreach (var item in _researches)
        {
            if (null != item && item.member == memberId)
                return true;
        }

        foreach (var item in researchesNew)
        {
            if (null != item && item.member == memberId)
                return true;
        }

        return false;
    }

    public bool IsCoachResearching(int coachId)
    {
        foreach (var item in _researches)
        {
            if (null != item && item.coach == coachId)
                return true;
        }

        foreach (var item in researchesNew)
        {
            if (null != item && item.coach == coachId)
                return true;
        }

        return false;
    }

    public void InflunceFromTransfer(EMTeamMember member)
    {
        for(int i = _researches.Count - 1; i >= 0 ; i --)
        {
            if(_researches[i].member == member._data.id)
            {
                _researches.RemoveAt(i);
                break;
            }
        }

        for (int i = researchesNew.Count - 1; i >= 0; i--)
        {
            if (researchesNew[i].member == member._data.id)
            {
                researchesNew.RemoveAt(i);
                break;
            }
        }
    }

    public void InflunceFromTransfer(EMStaffCoach coach)
    {
        for (int i = _researches.Count - 1; i >= 0; i--)
        {
            if (_researches[i].coach == coach._data.id)
            {
                _researches.RemoveAt(i);
            }
        }

        for (int i = researchesNew.Count - 1; i >= 0; i--)
        {
            if (researchesNew[i].coach == coach._data.id)
            {
                researchesNew.RemoveAt(i);
            }
        }
    }
}
