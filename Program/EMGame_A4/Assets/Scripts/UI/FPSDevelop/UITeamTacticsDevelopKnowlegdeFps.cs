using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class UITeamTacticsDevelopKnowlegdeFps : MonoBehaviour
{
    private EMTeamMember _member;

    private List<EMTeamMember.FpsKnowlegde> _mapKnowlegde = new List<EMTeamMember.FpsKnowlegde>();
    private List<EMTeamMember.FpsKnowlegde> _mapSkillKnowlegde = new List<EMTeamMember.FpsKnowlegde>();

    public Text _expNum;
    public Text _skillNum;

    public UIScrollView3 _mapKnowlegdeScroll;
    public UIScrollView3 _mapSkillKnowlegdeScroll;

    bool _init = false;

    void Init()
    {
        if (!_init)
        {
            _mapKnowlegdeScroll.Init(new UIScrollView3.ItemUpdateDeleget(OnMapKnowlegdeUpdate));
            _mapSkillKnowlegdeScroll.Init(new UIScrollView3.ItemUpdateDeleget(OnMapSkillKnowlegdeUpdate));
            _init = true;
        }
    }

    public bool OnMapKnowlegdeUpdate(bool init,int index,GameObject item)
    {
        if (init)
        {
            return false;
        }
        if (index > EMDataFunctionTeamMember.HeroUnderstandMax)
        {
            return false;
        }

        if (index < _mapKnowlegde.Count)
        {
            item.transform.GetChild(0).GetComponent<UITeamTacticsDevelopKnowlegdeIcon>().Show(_mapKnowlegde[index]);
        }
        else
            item.transform.GetChild(0).gameObject.SetActive(false);
        return true;
    }


    public bool OnMapSkillKnowlegdeUpdate(bool init,int index,GameObject item)
    {
        if(init)
        {
            return false;
        }
        if(index > EMDataFunctionTeamMember.SkillUnderstandMax)
        {
            return false;
        }
        if (index < _mapSkillKnowlegde.Count)
        {
            item.transform.GetChild(0).GetComponent<UITeamTacticsDevelopKnowlegdeIcon>().Show(_mapSkillKnowlegde[index]);
        }
        else
            item.transform.GetChild(0).gameObject.SetActive(false);
        return true;
    }

    public void OnClick(UITeamMemberHead head)
    {
        OnClick(head.member);
    }

    public void OnClick(EMTeamMember member)
    {
        Init();
        _member = member;

        _mapKnowlegde = new List<EMTeamMember.FpsKnowlegde>();
        _mapSkillKnowlegde = new List<EMTeamMember.FpsKnowlegde>();

        for (int i = 0; i < _member.fpsKnowlegdes.Count; i++)
        {
            if (_member.fpsKnowlegdes[i].IsMapKnowlegde())
                _mapKnowlegde.Add(_member.fpsKnowlegdes[i]);
            else
                _mapSkillKnowlegde.Add(_member.fpsKnowlegdes[i]);
        }

        _mapKnowlegdeScroll.Reload(EMDataFunctionTeamMember.HeroUnderstandMax);
        _mapSkillKnowlegdeScroll.Reload(EMDataFunctionTeamMember.SkillUnderstandMax);

        _expNum.text = _mapKnowlegde.Count + "/" + EMDataFunctionTeamMember.HeroUnderstandMax;
        _skillNum.text = _mapSkillKnowlegde.Count + "/" + EMDataFunctionTeamMember.SkillUnderstandMax;
    }
}
