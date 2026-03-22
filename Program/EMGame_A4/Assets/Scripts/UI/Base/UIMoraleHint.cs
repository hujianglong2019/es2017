using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
using System;

public class UIMoraleHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public CursorManager.CursorState _cursorState = CursorManager.CursorState.Normal;

    private bool _enable, _isOn;

    private EMTeamMember _member;
    private RectTransform _target;

    void Awake()
    {
        _enable = GameManager.Exists;
    }

    public void Init(EMTeamMember member, RectTransform target)
    {
        _member = member;
        _target = target;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isOn = true;
        if (_enable)
        {
            UIManager.Instance.ShowMoraleHint(_member, _target);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isOn = false;
        if (_enable)
        {
            UIManager.Instance.HideMoraleHint();
        }
    }

    void Update()
    {
        if (_isOn && _cursorState != CursorManager.CursorState.Normal)
        {
            UIManager.Instance.CursorManager.State = _cursorState;
        }
    }
}
