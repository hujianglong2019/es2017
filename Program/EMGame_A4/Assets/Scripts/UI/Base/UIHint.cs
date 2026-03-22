using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;


public class UIHint : MonoBehaviour {

    public RectTransform _hint;
    public Text  _content;
    public Image _arrow;
    public Camera _camera;
    protected GameObject _point;

    public void Show(string content,GameObject point)
    {
        if (_content != null)
        {
            _content.ShowText(content);
            //_content.GetComponent<ContentSizeFitter>().SetLayoutHorizontal();
            //LayoutRebuilder.ForceRebuildLayoutImmediate();
        }
        
        _point = point;
        UpdatePosition(_point);
    }

    void Update()
    {
        if(_point!=null)
            UpdatePosition(_point);
    }

    void UpdatePosition(GameObject point)
    {
        Vector2 contentSize = _content.GetComponent<RectTransform>().sizeDelta;
        //Vector2 contentSize = new UnityEngine.Vector2(_content.preferredWidth, _content.preferredHeight);
        _hint.sizeDelta = new Vector2(contentSize.x + 50, contentSize.y + 50);

        Vector3 showPos = Vector3.zero;
        if (point != null)
            showPos = point.transform.position;

        Vector3 ScreenPos = _camera.WorldToScreenPoint(showPos);
        CanvasScaler scaler = GetComponentInParent<CanvasScaler>();
        Vector3 pos = new Vector2(ScreenPos.x * scaler.referenceResolution.x / Screen.width, ScreenPos.y * scaler.referenceResolution.y / Screen.height);


        int dx = 1;
        int dy = -1;

        Vector3 testPos = pos;
        testPos.x += _hint.sizeDelta.x;
        testPos.y -= _hint.sizeDelta.y;

        float disX = 0;

        if(testPos.x > scaler.referenceResolution.x)
        {
            disX = testPos.x - scaler.referenceResolution.x;
        }
        
        if(testPos.y < 0)
        {
            dy = 1;
        }

        pos.x -= scaler.referenceResolution.x / 2;
        pos.y -= scaler.referenceResolution.y / 2;

        pos.x += dx * _hint.sizeDelta.x / 2 - disX;
        pos.y += dy * _hint.sizeDelta.y / 2;

        this._hint.anchoredPosition = pos;
    }
}
