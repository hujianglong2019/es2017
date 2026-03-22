using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class UICareerSkillHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public UIManager.CanvasType _canvas;

    private uint _skillID;
    private EMTeamMember.MemberSkill _skill;
    private RectTransform _target;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_skillID > 0)
            UIManager.Instance.ShowCareerSkillWindow(_skillID, _target, _canvas);

        else if(null != _skill)
            UIManager.Instance.ShowCareerSkillWindow(_skill, _target, _canvas);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        UIManager.Instance.HideCareerSkillWindow();
    }

    public void SetSkill(uint skill)
    {
        _skillID = skill;

        if (null == _target)
            _target = GetComponent<RectTransform>();
    }

    public void SetSkill(EMTeamMember.MemberSkill skill)
    {
        _skill = skill;

        if (null == _target)
            _target = GetComponent<RectTransform>();
    }
}