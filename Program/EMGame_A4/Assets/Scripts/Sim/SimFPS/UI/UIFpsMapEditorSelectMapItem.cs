using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;

public class UIFpsMapEditorSelectMapItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public GameObject _select;

    public Image _map;
    public Text _mapName;

    public UnityAction<UIFpsMapEditorSelectMapItem> OnActionClick;

    [HideInInspector]
    public UIFpsMapEditorSelect.CfgFpsMap _mapData;

    [HideInInspector]
    public bool _bSelectd;

    public void OnPointerEnter(PointerEventData eventData)
    {
         
    }

    public void OnPointerExit(PointerEventData eventData)
    {
         
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (OnActionClick != null)
            OnActionClick(this);

        Select(true);
    }

    public void Select(bool bSelectd)
    {
        _bSelectd = bSelectd;

        if (bSelectd)
            Utility.SetActive(_select.gameObject, true);
        else Utility.SetActive(_select.gameObject, false);
    }

    public void Show(UIFpsMapEditorSelect.CfgFpsMap mapData)
    {
        _mapData = mapData;
        _bSelectd = false;

        if (_bSelectd)
            Utility.SetActive(_select.gameObject, true);
        else Utility.SetActive(_select.gameObject, false);

        _mapName.ShowText(mapData.mapName);
        _map.sprite = mapData.mapSprite;
    }

}
