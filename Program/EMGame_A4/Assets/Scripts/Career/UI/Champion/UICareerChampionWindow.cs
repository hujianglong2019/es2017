using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UICareerChampionWindow : UIAnchoredPanel
{
    public UICareerChampionDetail _detail;

    protected override void Update()
    {
        if (null == _target || !_target.gameObject.activeInHierarchy)
        {
            gameObject.SetActive(false);
            return;
        }

        if (null != _target)
        {
            _self.SetParent(_target);
            Vector3 screenPos = UIManager.Instance._uiCamera.WorldToScreenPoint(_target.position);
            if (screenPos.y > Screen.height * 2 / 3)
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
            else if (screenPos.y < Screen.height / 3)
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
            else
            {
                if (screenPos.x < Screen.width / 2)
                {
                    _self.anchorMin = new Vector2(1, 0.5f);
                    _self.anchorMax = new Vector2(1, 0.5f);
                    _self.pivot = new Vector2(0, 0.5f);
                }
                else
                {
                    _self.anchorMin = new Vector2(0, 0.5f);
                    _self.anchorMax = new Vector2(0, 0.5f);
                    _self.pivot = new Vector2(1, 0.5f);
                }
                _self.anchoredPosition = Vector2.zero;
            }

            _self.SetParent(UIManager.Instance.GetCanvas(_canvas));
            _self.SetAsLastSibling();
        }
    }

    public void Show(uint hero, RectTransform target)
    {
        if (null == _self)
            _self = GetComponent<RectTransform>();

        _target = target;

        _detail.Show(hero);
    }
}
