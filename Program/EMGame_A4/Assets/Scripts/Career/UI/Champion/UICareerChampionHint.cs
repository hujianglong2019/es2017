using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class UICareerChampionHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private uint _hero;
    private RectTransform _target;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_hero == 0)
            return;

        UIManager.Instance.ShowCareerChampionWindow(_hero, _target);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        UIManager.Instance.HideCareerChampionWindow();
    }

    public void SetHero(uint hero)
    {
        _hero = hero;

        if (null == _target)
            _target = GetComponent<RectTransform>();
    }


}