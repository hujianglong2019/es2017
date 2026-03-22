using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class UITeamTacticsDevelopSkill : MonoBehaviour
{
    public UIExpBar _current;

    public Button[] _heroTypes;

    public UIScrollView2 _generalScroll, _specialScroll;

    private EMTeamMember _member;

    private EMCharacter _currentHeroType;

    private List<EMTeamMember.MemberSkill> _generalSkills, _specialSkills;

    private bool _init;

    void Init()
    {
        if (!_init)
        {
            for (int i = 0; i < _heroTypes.Length; i++)
            {
                _heroTypes[i].gameObject.name = Enum.GetName(typeof(EMCharacter), i);
            }

            _generalScroll.Init(new UIScrollView2.ItemUpdateDeleget(OnGeneralScrollUpdate));
            _specialScroll.Init(new UIScrollView2.ItemUpdateDeleget(OnSpecialScrollUpdate));

            _init = true;
        }
    }

    bool OnGeneralScrollUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _generalSkills.Count)
            return false;

        item.GetComponent<UIHeroSkillItem>().Show(_generalSkills[index], false, null, true);

        return true;
    }

    bool OnSpecialScrollUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _specialSkills.Count)
            return false;

        item.GetComponent<UIHeroSkillItem>().Show(_specialSkills[index], false, null, true);

        return true;
    }

    void ResetHeroType()
    {
        string name = "";
        foreach (var t in _heroTypes)
        {
            if (!t.interactable)
            {
                name = t.gameObject.name;
                break;
            }
        }

        _currentHeroType = (EMCharacter)Enum.Parse(typeof(EMCharacter), name);
        ResetCurrentSkill();
    }

    void ResetCurrentSkill()
    {
        _generalSkills = new List<EMTeamMember.MemberSkill>();
        _specialSkills = new List<EMTeamMember.MemberSkill>();
        List<EMTeamMember.MemberSkill> skills = Utility.Clone(_member.skills);
        if(_currentHeroType != EMCharacter.NONE)
        {
            foreach (var skill in skills)
            {
                if(skill.hero > 0)
                {
                    LuaManager.CfgChampions hero = LuaManager.Instance._cfgGetHeroData(skill.hero);
                    foreach(var idle in hero.role)
                    {
                        if(idle.Equals(_currentHeroType.ToString()))
                        {
                            _specialSkills.Add(skill);
                            break;
                        }
                    }
                }
                else
                {
                    if(skill.character == _currentHeroType)
                    {
                        _generalSkills.Add(skill);
                    }
                }
            }
        }
        else
        {
            foreach (var skill in skills)
            {
                if (skill.hero > 0)
                {
                    _specialSkills.Add(skill);
                }
                else
                {
                    _generalSkills.Add(skill);
                }
            }
        }

        _generalScroll.Reload(_generalSkills.Count);
        _specialScroll.Reload(_specialSkills.Count);
    }

    public void OnHeroTypeClick(Button btn)
    {
        foreach (var b in _heroTypes)
        {
            b.interactable = b.GetInstanceID() != btn.GetInstanceID();
        }
        ResetHeroType();
    }

    public void OpenHeroPool()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.MemberHeroPool, UIManager.CanvasType.top, _member._data.id);
    }

    public void OnClick(UITeamMemberHead head)
    {
        OnClick(head.member);
    }

    public void OnClick(EMTeamMember member)
    {
        Init();
        _member = member;

        _current.ShowBar(member.MemberSkillCost / 100 * 10, member._data.skillLimit / 100f * 10);
        _current.SetHint(((int)member.MemberSkillCost).ToString() + " / " + member._data.skillLimit);

        ResetHeroType();
    }
}
