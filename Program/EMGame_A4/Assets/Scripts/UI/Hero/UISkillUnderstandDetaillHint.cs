using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class UISkillUnderstandDetaillHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler{

    private EMTeamMember.MemberSkillItem _skillItem;
    private RectTransform _target;

    public void OnPointerEnter(PointerEventData eventData)
    {
        UIManager.Instance.ShowSkillUnderstandHint(_skillItem,_target);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        UIManager.Instance.HideSkillUnderstandHint();
    }

    private void OnDisable()
    {
        if(UIManager.Exists)
            UIManager.Instance.HideSkillUnderstandHint();
    }

    public void SetSkill(EMTeamMember.MemberSkillItem skillItem)
    {
        _skillItem = skillItem;
        if (null == _target)
            _target = GetComponent<RectTransform>();
    }

}
