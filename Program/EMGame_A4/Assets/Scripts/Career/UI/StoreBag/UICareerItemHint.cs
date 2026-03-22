using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UICareerItemHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public UIManager.CanvasType _canvas;
    public bool _keyColor = true;
    public Text _name;

    protected CfgCareerItem _item;
    private RectTransform _target;

    public void Show(CfgCareerItem item)
    {
        _item = item;

        if(null != _name)
        {
            _name.text = EMCareerActionManager.GetItemActionDesc(item, _keyColor);
        }

        if (null == _target)
            _target = GetComponent<RectTransform>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (null != _item)
        {
            if(_item._type == CareerItemType.Skill)
            {
                EMTeamMember.MemberSkill skill = new EMTeamMember.MemberSkill(EMMobaSkillType.Dart, _item._skill._level, 0, _item._skill._isCommon ? 0 :(int) _item._skill._hero, _item._skill._character);
                if (_item._skill._skillBase != null)
                    skill.attack = _item._skill._skillBase.ID;
                if (null != _item._skill._skillEffect)
                    skill.effect = _item._skill._skillEffect.ID;
                UIManager.Instance.ShowCareerSkillWindow(skill, _target, _canvas);
            }
            else if(_item._type == CareerItemType.SkillEffect)
            {
                UIManager.Instance.ShowCareerSkillWindow(new EMTeamMember.MemberSkill(EMMobaSkillType.Common, 1, 0, 0, EMCharacter.Assassin) { effect = _item._effect .ID}, _target, _canvas);
            }
            else if(_item._type == CareerItemType.Talent)
            {
                UIManager.Instance.ShowCareerSkillWindow(_item._talent.ID, _target, _canvas);
            }
            else if(_item._type == CareerItemType.HeroUnderstand && !_item._understand._isCommon)
            {
                UIManager.Instance.ShowCareerChampionWindow(_item._understand._hero, _target);
            }
            else
                UIManager.Instance.ShowCareerItemWindow(_item, _target, _canvas);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_item._type == CareerItemType.Skill || _item._type == CareerItemType.Talent || _item._type == CareerItemType.SkillEffect)
        {
            UIManager.Instance.HideCareerSkillWindow();
        }
        else if (_item._type == CareerItemType.HeroUnderstand && !_item._understand._isCommon)
        {
            UIManager.Instance.HideCareerChampionWindow();
        }
        else
            UIManager.Instance.HideCareerItemWindow();
    }
}
