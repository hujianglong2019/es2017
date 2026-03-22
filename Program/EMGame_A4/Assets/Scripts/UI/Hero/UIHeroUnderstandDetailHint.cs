using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIHeroUnderstandDetailHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private int _hero;
    private RectTransform _target;

    public void OnPointerEnter(PointerEventData eventData)
    {
        UIManager.Instance.ShowHeroUnderstandHint(null, _hero, _target);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        UIManager.Instance.HideHeroUnderstandHint();
    }

    public void SetHero(int hero)
    {
        _hero = hero;

        if (null == _target)
            _target = GetComponent<RectTransform>();
    }


}
