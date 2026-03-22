using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;

public class UITips : MonoBehaviour {

    public Image _icon;
    public Text _title;
    public Text _content;
    public Camera _camera;

    public RectTransform _hint;
    protected GameObject _point;

    public float _showSpeed = 1;

    public void Show(LuaManager.UITipsStruct tip, GameObject point)
    {
        if (_content != null)
            _content.ShowText(tip.content);

        if (_title != null)
            _title.ShowText(tip.title);

        if (_icon != null)
            _icon.sprite = ResourceManager.FindSprite("UI/common", tip.icon);

        _point = point;

        _hint.localScale = new Vector3(0.5f,0.5f,1f);

        UpdatePosition(_point);       
    }

    void Update()
    {
        if(_point!=null)
            UpdatePosition(_point);
    }

    void UpdatePosition(GameObject point)
    {
        _hint.localScale = Vector3.MoveTowards(_hint.localScale, Vector3.one, _showSpeed);

        Vector2 contentSize = _content.GetComponent<RectTransform>().sizeDelta;
        _hint.sizeDelta = new Vector2(_hint.sizeDelta.x, contentSize.y + 100);

        Vector3 showPos = Vector3.zero;
        Vector2 showPosRect = Vector2.zero;
        if (point != null)
        {
            showPos = point.transform.position;
            showPosRect = new Vector2( point.GetComponent<RectTransform>().rect.width, point.GetComponent<RectTransform>().rect.height);
        }
           

        Vector3 ScreenPos = _camera.WorldToScreenPoint(showPos);
        CanvasScaler scaler = GetComponentInParent<CanvasScaler>();
        Vector3 pos = new Vector2(ScreenPos.x * scaler.referenceResolution.x / Screen.width, ScreenPos.y * scaler.referenceResolution.y / Screen.height);


        int dx = 1;
        int dy = -1;

        Vector3 testPos = pos;
        testPos.x += _hint.sizeDelta.x + showPosRect.x;
        testPos.y -= _hint.sizeDelta.y + showPosRect.y;

        if(testPos.x > scaler.referenceResolution.x)
        {
            dx = -1;
        }
        
        if(testPos.y < 0)
        {
            dy = 1;
        }

        pos.x -= scaler.referenceResolution.x / 2;
        pos.y -= scaler.referenceResolution.y / 2;

        pos.x += (dx) * (_hint.sizeDelta.x + +showPosRect.x) / 2;
        pos.y += (dy) * _hint.sizeDelta.y / 2;

        this._hint.anchoredPosition = pos;
    }
}
