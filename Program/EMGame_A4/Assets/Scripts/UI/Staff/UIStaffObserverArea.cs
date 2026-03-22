using UnityEngine;
using System.Collections.Generic;

public class UIStaffObserverArea : MonoBehaviour
{
    public List<UIStaffObserverAreaItem> _items;
    public int _itemHeight = 103;
    public UIScalePanel _scalePanel;

    private RectTransform _rectTransform;

    public void Show(EMStaff staff)
    {
        if (null == _rectTransform)
            _rectTransform = GetComponent<RectTransform>();

        for (int i = 0; i < _items.Count; i++)
        {
            _items[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < staff._data.skillPool.Length; i++)
        {
            if (i >= _items.Count)
            {
                GenerateNewItem();
            }
   
            _items[i].gameObject.SetActive(true);
            _items[i].Show(staff);
        }

        _rectTransform.sizeDelta = new Vector2(_rectTransform.sizeDelta.x, 67 + _itemHeight * staff._data.skillPool.Length);
        _scalePanel._heightShow = (int)_rectTransform.sizeDelta.y;
        _scalePanel.ReSetPanel();
    }

    public void SendTutorialEmail()
    {
        GameManager.Instance._game._emailManager.SendTutorialSearch();
        (UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal) as UIGameMain).OpenEmail();
    }

    void GenerateNewItem()
    {
        UIStaffObserverAreaItem newItem = Instantiate(_items[0]);
        RectTransform rect = newItem.GetComponent<RectTransform>();
        rect.SetParent(_items[0].transform.parent);
        rect.localScale = Vector3.one;
        rect.localPosition = Vector3.zero;
        newItem._index = _items.Count;
        _items.Add(newItem);
    }
}