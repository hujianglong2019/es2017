using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
using System;

public class UIEmotionHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public CursorManager.CursorState _cursorState = CursorManager.CursorState.Normal;

    private bool _enable, _isOn;

    private EMTeamMember _member;
    private RectTransform _target;
    private Sprite _icon;
    private string _text;

    void Awake()
    {
        _enable = GameManager.Exists;
    }

    public void Init(EMTeamMember member, RectTransform target, Sprite icon, string text)
    {
        _member = member;
        _target = target;
        _icon = icon;
        _text = text;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isOn = true;
        if (_enable)
        {
            UIManager.Instance.ShowEmotionHint(_member, _target, _icon, _text);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isOn = false;
        if (_enable)
        {
            UIManager.Instance.HideEmotionHint();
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
