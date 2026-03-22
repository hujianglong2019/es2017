using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using UnityEngine.EventSystems;

public class UIScrollBar : Scrollbar
{
    private Action _onPointerDown, _onBeginDrag, _onDrag, _onEndDrag;

    public void RegisterPointerDownEvent(Action callback)
    {
        _onPointerDown = callback;
    }

    public void RegisterBeginDragEvent(Action callback)
    {
        _onBeginDrag = callback;
    }

    public void RegisterDragEvent(Action callback)
    {
        _onDrag = callback;
    }

    public void RegisterEndDragEvent(Action callback)
    {
        _onEndDrag = callback;
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        base.OnBeginDrag(eventData);

        if (null != _onBeginDrag)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(handleRect, eventData.position, eventData.enterEventCamera))
            {
                Vector2 localMousePos;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(handleRect, eventData.position, eventData.pressEventCamera, out localMousePos))
                {
                    _onBeginDrag();
                }
            }
        }
    }

    public override void OnDrag(PointerEventData eventData)
    {
        base.OnDrag(eventData);

        if (null != _onDrag)
            _onDrag();
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        base.OnPointerUp(eventData);

        if (null != _onEndDrag)
            _onEndDrag();
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        base.OnPointerDown(eventData);

        if (null != _onPointerDown)
            _onPointerDown();
    }
}
