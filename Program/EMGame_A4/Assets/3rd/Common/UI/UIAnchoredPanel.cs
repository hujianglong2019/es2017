using UnityEngine;
using System.Collections;

public class UIAnchoredPanel : MonoBehaviour {

    public UIManager.CanvasType _canvas = UIManager.CanvasType.normal;

    protected RectTransform _self, _target;

    protected RectTransform _canvasTrans;
    protected Camera _targetCamera;

    void Awake()
    {
        _canvasTrans = UIManager.Instance.GetCanvas(_canvas);
        if(null != _canvasTrans)
            _targetCamera = _canvasTrans.GetComponent<Canvas>().worldCamera;
    }

    protected virtual void OnEnable()
    {
        Update();
    }

    protected virtual void Update()
    {
        if (null == _self)
            _self = GetComponent<RectTransform>();

        if (null == _target || !_target.gameObject.activeInHierarchy)
        {
            gameObject.SetActive(false);
            return;
        }

        if(null == _canvasTrans)
        {
            _canvasTrans = UIManager.Instance.GetCanvas(_canvas);
            if (null != _canvasTrans)
                _targetCamera = _canvasTrans.GetComponent<Canvas>().worldCamera;
        }

        if (null != _target)
        {
            _self.SetParent(_target);
            Vector3 screenPos = _targetCamera.WorldToScreenPoint(_target.position);
            if (screenPos.y > Screen.height / 2)
            {
                if (screenPos.x < Screen.width / 2)
                {
                    _self.anchorMin = Vector2.one;
                    _self.anchorMax = Vector2.one;
                    _self.pivot = Vector2.up;
                }
                else
                {
                    _self.anchorMin = Vector2.up;
                    _self.anchorMax = Vector2.up;
                    _self.pivot = Vector2.one;
                }
                _self.anchoredPosition = Vector2.zero;
            }
            else
            {
                if (screenPos.x < Screen.width / 2)
                {
                    _self.anchorMin = Vector2.right;
                    _self.anchorMax = Vector2.right;
                    _self.pivot = Vector2.zero;
                }
                else
                {
                    _self.anchorMin = Vector2.zero;
                    _self.anchorMax = Vector2.zero;
                    _self.pivot = Vector2.right;
                }
                _self.anchoredPosition = Vector2.zero;
            }
            _self.SetParent(_canvasTrans);
            _self.SetAsLastSibling();
        }
    }
}
