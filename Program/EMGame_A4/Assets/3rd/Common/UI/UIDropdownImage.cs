using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIDropdownImage : Dropdown
{
    public Action<RectTransform> _onShown;

    public override void OnSubmit(BaseEventData eventData)
    {
        base.OnSubmit(eventData);
        if (null != _onShown)
            _onShown(template);
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        base.OnPointerClick(eventData);
        if (null != _onShown)
            _onShown(template);
    }
}
