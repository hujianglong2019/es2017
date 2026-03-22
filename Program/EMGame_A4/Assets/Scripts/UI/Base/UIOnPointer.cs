using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections;
using System;

public class UIOnPointer : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    public UnityEvent _enterEvent;
    [SerializeField]
    public UnityEvent _exitEvent;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (null != _enterEvent)
            _enterEvent.Invoke();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (null != _exitEvent)
            _exitEvent.Invoke();
    }
}
