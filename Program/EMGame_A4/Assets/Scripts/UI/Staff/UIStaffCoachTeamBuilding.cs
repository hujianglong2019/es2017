using UnityEngine;
using System.Collections.Generic;

public class UIStaffCoachTeamBuilding : MonoBehaviour
{
    public List<UITeamRelationActivity> _items;
    public UIScalePanel _scalePanel;
    public int _itemHeight = 105;

    private RectTransform _rectTransform;

    public void Show(EMStaff staff)
    {
        if (null == _rectTransform)
            _rectTransform = GetComponent<RectTransform>();

        foreach (var item in _items)
        {
            item.gameObject.SetActive(false);
        }

        for (int i = 0; i < staff._data.functionPool.Length; i++)
        {
            UITeamRelationActivity item = GetItem();
            item.Show(staff._data.functionPool[i]);
        }

        _rectTransform.sizeDelta = new Vector2(_rectTransform.sizeDelta.x, 37 + _itemHeight * staff._data.functionPool.Length);
        _scalePanel._heightShow = (int)_rectTransform.sizeDelta.y;
        _scalePanel.ReSetPanel();
    }

    UITeamRelationActivity GetItem()
    {
        for (int i = 0; i < _items.Count; i++)
        {
            if (!_items[i].gameObject.activeSelf)
                return _items[i];
        }

        UITeamRelationActivity item = Instantiate(_items[0]);
        item.transform.SetParent(_items[0].transform.parent);
        item.transform.localScale = Vector3.one;
        item.transform.localPosition = Vector3.zero;
        _items.Add(item);
        return item;
    }
}
