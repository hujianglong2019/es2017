using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
using System;

public class UIHintCustom : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {

#if UNITY_EDITOR
    [SelectLocalization]
#endif
    public string _content;

    public CursorManager.CursorState _cursorState = CursorManager.CursorState.Normal;

    private bool _enable, _isOn;

    void Awake()
    {
        _enable = GameManager.Exists;
    }

    private void OnDisable()
    {
        _isOn = false;
        if (_enable && UIManager.Exists)
        {
            UIManager.Instance.ShowHint("", gameObject);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isOn = true;
        if (_enable)
        {
            UIManager.Instance.ShowHint(_content, gameObject);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isOn = false;
        if (_enable)
        {
            UIManager.Instance.ShowHint("", gameObject);
        }
    }

    void Update()
    {
        if(_isOn && _cursorState != CursorManager.CursorState.Normal)
        {
            UIManager.Instance.CursorManager.State = _cursorState;
        }
    }
}
