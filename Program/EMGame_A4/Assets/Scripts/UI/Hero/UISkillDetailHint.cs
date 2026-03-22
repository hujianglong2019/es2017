using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class UISkillDetailHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler{

    private EMTeamMember.MemberSkill _skill;
    private RectTransform _target;

    public void OnPointerEnter(PointerEventData eventData)
    {
        UIManager.Instance.ShowSkillHint(_skill, _target);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        UIManager.Instance.HideSkillHint();
    }

    private void OnDisable()
    {
        if(UIManager.Exists)
            UIManager.Instance.HideSkillHint();
    }

    public void SetSkill(EMTeamMember.MemberSkill skill)
    {
        _skill = skill;

        if(null == _target)
            _target = GetComponent<RectTransform>();
    }


}
