using UnityEngine;
using System;
using System.Collections.Generic;
using LuaInterface;

public enum TutorialType
{
    Tutorial_Skill,
    Tutorial_SearchMember,
}

[Serializable]
public class EMTutorialManager
{
    //*************************** Old Tutorial *******************************//
    public Dictionary<UIModelName, bool> _tutorialUI;
    public Dictionary<string, bool> _tutorialCheck;

    public void Init()
    {
        _tutorialUI = new Dictionary<UIModelName, bool>();
        _tutorialCheck = new Dictionary<string, bool>();
    }

    public bool CheckTutorial(string tutorialName)
    {
        if (_tutorialCheck == null)
            _tutorialCheck = new Dictionary<string, bool>();

        if (!_tutorialCheck.ContainsKey(tutorialName))
        {
            _tutorialCheck.Add(tutorialName, false);
        }

        return _tutorialCheck[tutorialName];
    }

    public void CloseTutorial(string tutorialName)
    {
        if (_tutorialCheck == null)
            _tutorialCheck = new Dictionary<string, bool>();

        _tutorialCheck[tutorialName] = true;
    }


    //*************************** New Tutorial *******************************//
    private List<TutorialType> _tutorialDone;

    private bool IsTutorialDone(TutorialType tutorial)
    {
        if (null == _tutorialDone)
            _tutorialDone = new List<TutorialType>();

        return _tutorialDone.Contains(tutorial);
    }

    public void FinishTutorial(TutorialType tutorial)
    {
        if (null == _tutorialDone)
            _tutorialDone = new List<TutorialType>();

        if(!_tutorialDone.Contains(tutorial))
            _tutorialDone.Add(tutorial);
    }

    public void Continue()
    {
        //技巧引导
        if(!IsTutorialDone(TutorialType.Tutorial_Skill))
        {
            if(TutorialConditionCheck(TutorialType.Tutorial_Skill))
            {
                GameManager.Instance._game._emailManager.SendTutorialSkill();
                FinishTutorial(TutorialType.Tutorial_Skill);
            }
        }
    }

    public bool TutorialConditionCheck(TutorialType type)
    {
        switch(type)
        {
            case TutorialType.Tutorial_Skill:
                EMTeam team = GameManager.Instance._game.GetPlayerTeam();
                if (team._data.members.Count <= 0)
                    return false;
                for (int i = 0; i < team._data.members.Count; i++)
                {
                    if (GameManager.Instance._game._researchManager.IsMemberResearching(team._data.members[i]))
                        continue;
                    EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[i]);
                    List<EMTeamMember.MemberSkillItem> _heroData = new List<EMTeamMember.MemberSkillItem>();
                    List<EMTeamMember.MemberSkillItem> _skillData = new List<EMTeamMember.MemberSkillItem>();
                    foreach (var item in member.skillItems)
                    {
                        if ((int)item.type >= 100)
                            _heroData.Add(item);
                        else
                            _skillData.Add(item);
                    }

                    if (_heroData.Count == 0 || _skillData.Count == 0)
                        continue;

                    for (int j = 0; j < _heroData.Count; j++)
                    {
                        int index = -1;
                        if (_heroData[j].type == EMMobaUnderstandType.HeroSpecified)
                        {
                            index = member.GetSkillUnderstandForHeroIndex(int.Parse(_heroData[j].param));
                        }
                        else
                        {
                            index = member.GetSkillUnderstandForCommonIndex(_heroData[j].param);
                        }

                        if (index >= 0 && GameManager.Instance._game._staffManager.coaches.Count > 0)
                        {
                            return true;
                        }
                    }
                }
                break;
        }

        return false;
    }
}

