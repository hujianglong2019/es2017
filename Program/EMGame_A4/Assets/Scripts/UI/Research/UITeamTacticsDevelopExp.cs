using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class UITeamTacticsDevelopExp : MonoBehaviour
{
    private EMTeamMember _member;

    private List<EMTeamMember.MemberSkillItem> _skillHero = new List<EMTeamMember.MemberSkillItem>();
    private List<EMTeamMember.MemberSkillItem> _skillItem = new List<EMTeamMember.MemberSkillItem>();


    public Text _expNum;
    public Text _skillNum;

    public UIScrollView3 _expScroll;
    public UIScrollView3 _skillScroll;

    bool _init = false;

    void Init()
    {
        if (!_init)
        {
            _expScroll.Init(new UIScrollView3.ItemUpdateDeleget(Skill));
            _skillScroll.Init(new UIScrollView3.ItemUpdateDeleget(SkillItem));
            _init = true;
        }
    }

    public bool Skill(bool init,int index,GameObject item)
    {
        if (init)
        {
            return false;
        }
        if (index > EMDataFunctionTeamMember.HeroUnderstandMax)
        {
            return false;
        }

        if (index < _skillHero.Count)
        {
            item.transform.GetChild(0).GetComponent<UITeamTacticsDevelopHereIcon>().Show(_skillHero[index]);
        }
        else
            item.transform.GetChild(0).gameObject.SetActive(false);
        return true;
    }
    public bool SkillItem(bool init,int index,GameObject item)
    {
        if(init)
        {
            return false;
        }
        if(index > EMDataFunctionTeamMember.SkillUnderstandMax)
        {
            return false;
        }
        if (index < _skillItem.Count)
        {
            item.transform.GetChild(0).GetComponent<UITeamTacticsDevelopHereIcon>().Show(_skillItem[index]);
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

        _skillHero = new List<EMTeamMember.MemberSkillItem>();
        _skillItem = new List<EMTeamMember.MemberSkillItem>();

        for (int i = 0; i < _member.skillItems.Count; i++)
        {
            if (_member.skillItems[i].IsHeroUnderstand)
                _skillHero.Add(_member.skillItems[i]);
            else
                _skillItem.Add(_member.skillItems[i]);
        }

        _expScroll.Reload(EMDataFunctionTeamMember.HeroUnderstandMax);
        _skillScroll.Reload(EMDataFunctionTeamMember.SkillUnderstandMax);

        _expNum.text = _skillHero.Count + "/" + EMDataFunctionTeamMember.HeroUnderstandMax;
        _skillNum.text = _skillItem.Count + "/" + EMDataFunctionTeamMember.SkillUnderstandMax;
    }
}
