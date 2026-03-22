using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UICareerDialogueOption : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image _top;
    public Text _text;

    void OnEnable()
    {
        OnDiseleted();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        OnSelected();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        OnDiseleted();
    }

    public void OnSelected()
    {
        _text.color = Color.white;
        _top.color = new Color(43f / 255, 184f / 255, 170f / 255);
    }

    public void OnDiseleted()
    {
        _text.color = new Color(1, 1, 1, 166f / 255);
        _top.color = new Color(178f / 255, 178f / 255, 178f / 255);
    }
}
