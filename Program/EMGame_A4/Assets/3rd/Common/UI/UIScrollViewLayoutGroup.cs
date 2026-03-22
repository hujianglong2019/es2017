using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// LayoutGroup 列表组
/// </summary>
public class UIScrollViewLayoutGroup : MonoBehaviour {

	public GameObject _item;
     
    [HideInInspector]
    public List<RectTransform> _items = new List<RectTransform>();

    public delegate bool ItemUpdateDeleget(int index, GameObject item);
    protected ItemUpdateDeleget OnItemUpdate;

    protected int _totalItemCount = 0;
    
    protected int _selectedIndex;
    public int SelectedIndex
    {
        get
        {
            return _selectedIndex;
        }

        set
        {
            _selectedIndex = value;

            if (this._items == null || this._items.Count <= 0)
                return;

            if (this._item.GetComponent<UIScrollViewLayoutGroupItem>()!=null)
            {
                foreach (var it in this._items)
                {
                    it.GetComponent<UIScrollViewLayoutGroupItem>().Selected(false);
                }

                if(_selectedIndex>=0)
                {
                    this._items[_selectedIndex].GetComponent<UIScrollViewLayoutGroupItem>().Selected(true);
                }
            }
        }
    }

    bool _inited;

    void Awake()
    {
        if (!_inited)
            Initialize();
    }

    void Initialize()
    {
        _inited = true;
        _items = new List<RectTransform>();
    }

    public RectTransform GetItem(int index)
    {
        if (index >= 0 && index < _items.Count)
            return _items[index];
        return null;
    }

    public void Init(ItemUpdateDeleget onItemUpdate,int totalItemCount)
    {
        if (!_inited)
            Initialize();

        OnItemUpdate = onItemUpdate;
        _totalItemCount = totalItemCount;
        UpdateItem();
        SelectedIndex = -1;
    }

    public void Refresh()
    {
        UpdateItem();
    }

    void UpdateItem()
    {
        if (_items == null)
            _items = new List<RectTransform>();

        while (_totalItemCount >= _items.Count)
        {
            GameObject item = GameObject.Instantiate(_item);
            item.transform.SetParent(this.transform);
            item.transform.localPosition = _item.transform.localPosition;
            item.transform.localScale = _item.transform.localScale;
            item.transform.localRotation = _item.transform.localRotation;
            _items.Add(item.GetComponent<RectTransform>());
        }

        for (int i = 0; i < _items.Count; i++)
        {
            if (_totalItemCount > i)
            {
                Utility.SetActive(_items[i].gameObject, true);
                OnItemUpdate(i, _items[i].gameObject);
            }
            else
            {
                Utility.SetActive(_items[i].gameObject, false);
            }
        }
    }

}
