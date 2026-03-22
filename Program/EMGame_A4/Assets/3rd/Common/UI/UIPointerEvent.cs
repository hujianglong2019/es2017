using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class UIPointerEvent : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public UnityEvent _onPionterEnter;

    public UnityEvent _onPionterExit;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (null != _onPionterEnter)
            _onPionterEnter.Invoke();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (null != _onPionterExit)
            _onPionterExit.Invoke();
    }
}
