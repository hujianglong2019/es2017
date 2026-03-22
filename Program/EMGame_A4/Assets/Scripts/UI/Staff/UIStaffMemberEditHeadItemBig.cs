using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using System.Collections.Generic;

public class UIStaffMemberEditHeadItemBig : MonoBehaviour {

    public UIStaffMemberEditHeadItem _head;
    public static int _headCount = 11;

    protected List<UIStaffMemberEditHeadItem> _headList;

    void Awake()
    {
        _headList = new List<UIStaffMemberEditHeadItem>();
        _headList.Add(_head);
        _head.name = "0";

        for (int i = 1; i < _headCount; i++)
        {
            UIStaffMemberEditHeadItem item = GameObject.Instantiate(_head);
            item.transform.SetParent(_head.transform.parent);
            item.GetComponent<RectTransform>().localScale = Vector3.one;
            item.GetComponent<RectTransform>().anchoredPosition = _head.GetComponent<RectTransform>().anchoredPosition + new Vector2(105 * i, 0);
            item.name = i.ToString();
            _headList.Add(item);
        }
    }

    public void Show(int index, List<Sprite> sprite)
    {
        for (int i = _headCount * index; i < _headCount * (index + 1); i++)
        {
            if (i < sprite.Count)
            {
                _headList[i - _headCount * index].gameObject.SetActive(true);
                _headList[i - _headCount * index].Show(sprite[i], i);
            }
            else
            {
                _headList[i - _headCount * index].gameObject.SetActive(false);
            }

        }
    }

    public void OnSelect(UnityAction<int> action)
    {
        foreach (var i in _headList)
        {
            i.OnSelected = action;
        }
    }
}
