using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIHeroDetailHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private EMTeamMember _member;
    private int _hero;
    private RectTransform _target;

    public void OnPointerEnter(PointerEventData eventData)
    {
        UIManager.Instance.ShowHeroHint(_member, _hero, _target);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        UIManager.Instance.HideHeroHint();
    }

    public void SetHero(EMTeamMember member, int hero)
    {
        _member = member;
        _hero = hero;

        if (null == _target)
            _target = GetComponent<RectTransform>();
    }


}
