using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class UITipsElement : MonoBehaviour , IPointerEnterHandler, IPointerExitHandler
{
    public bool _customTip = false;

    public int _tipKey;
    public LuaManager.UITipsStruct _tip;

    [HideInInspector]
    public bool _isOn;

    void OnEnable()
    {
        _isOn = false;
    }

    public virtual void OnPointerEnter(PointerEventData eventData)
    {
        _isOn = true;
        if(!_customTip)
            _tip = LuaManager.Instance.GetTips(_tipKey);

        UIManager.Instance.ShowTip(_tip, gameObject);
    }
   
    public virtual void OnPointerExit(PointerEventData eventData)
    {
        _isOn = false;
        UIManager.Instance.ShowTip(null, gameObject);
    }

    void Update()
    {
        if(_isOn)
        {
            UIManager.Instance.CursorManager.State = CursorManager.CursorState.Tooltip;
        }
    }

}
