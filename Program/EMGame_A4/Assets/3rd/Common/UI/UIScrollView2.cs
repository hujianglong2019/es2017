using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;


/// <summary>
/// 1.正常 item 数量小于 _itemCount
/// 2.优化 item 数量大于 _itemCount , 但确定最大多少个_totalItemCount,可以显示滑动条
/// 3.优化 item 数量大于 _itemCount, 但是不确定有多少个，无法正确显示滚动条。
/// </summary>


public class UIScrollView2 : MonoBehaviour {

	public GameObject _item;
    public int _itemCount = 3;//显示的条数
    public int _itemGap = 10;

    [HideInInspector]
    public int _maxItemCount = 100;//最大不超过100个，不然动态显示，并不显示滚动条

    [HideInInspector]
    public int _totalItemCount;//显示的总共条数

    [HideInInspector]
    public List<RectTransform> _items;

    public delegate bool ItemUpdateDeleget(bool init, int index, GameObject item);
    protected ItemUpdateDeleget OnItemUpdate;

    protected ScrollRect _scrollRect;
	protected RectTransform _scrollViewport;
	protected RectTransform _scrollContent;


    protected static Vector2 _itemPivot_Horizontal = new Vector2(0.0f, 0.0f);
    protected static Vector2 _itemAnchorMin_Horizontal = new Vector2(0.0f, 0.0f);
    protected static Vector2 _itemAnchorMax_Horizontal = new Vector2(0.0f, 0.0f);

    protected static Vector2 _itemPivot_Vertical = new Vector2(0.0f, 1.0f);
    protected static Vector2 _itemAnchorMin_Vertical = new Vector2(0.0f, 1.0f);
    protected static Vector2 _itemAnchorMax_Vertical = new Vector2(0.0f, 1.0f);

    protected static Vector2 _coefficient_Horizontal = new Vector2(1.0f, 0.0f);
    protected static Vector2 _coefficient_Vertical = new Vector2(0.0f, 1.0f);

    protected static Vector2 _coefficientSigned_Horizontal = new Vector2(1.0f, 0.0f);
    protected static Vector2 _coefficientSigned_Vertical = new Vector2(0.0f, -1.0f);

    protected Vector2 _itemPivot;
    protected Vector2 _itemAnchorMin;
    protected Vector2 _itemAnchorMax;

    protected Vector2 _positionCoefficient = Vector2.zero;
    protected Vector2 _positionCoefficientSigned = Vector2.zero;

    protected int _curId;
    protected bool _bInit = false;
    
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

            if (this._items == null || this._items.Count <= 0 || _totalItemCount<=0)
                return;

            if (this._item.GetComponent<UIScrollView2Item>()!=null)
            {
                foreach (var it in this._items)
                {
                    it.GetComponent<UIScrollView2Item>().Selected(false);
                }

                if(_selectedIndex>=0)
                {
                    int index = int.Parse(this._items[_selectedIndex % _itemCount].name);
                    if (index == _selectedIndex)
                        this._items[_selectedIndex % _itemCount].GetComponent<UIScrollView2Item>().Selected(true);
                }
            }
            
        }
    }

    public void Init(ItemUpdateDeleget onItemUpdate)
    {
        OnItemUpdate = onItemUpdate;

        if (_bInit)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (OnItemUpdate != null)
                {
                    if (OnItemUpdate(true, i, _items[i].gameObject))
                    {
                        _items[i].gameObject.SetActive(true);
                    }
                }
            }

            return;
        }

        _bInit = true;

        _scrollRect = this.GetComponent<ScrollRect>();
        _scrollViewport = _scrollRect.viewport;
        _scrollContent = _scrollRect.content;
        if (_scrollRect.movementType == ScrollRect.MovementType.Clamped)
        {
            _scrollRect.movementType = ScrollRect.MovementType.Elastic;
            _scrollRect.elasticity = 0;
        }

        _scrollRect.vertical = !_scrollRect.horizontal;
        _itemPivot = _scrollRect.horizontal ? _itemPivot_Horizontal : _itemPivot_Vertical;
        _itemAnchorMin = _scrollRect.horizontal ? _itemAnchorMin_Horizontal : _itemAnchorMin_Vertical;
        _itemAnchorMax = _scrollRect.horizontal ? _itemAnchorMax_Horizontal : _itemAnchorMax_Vertical;

        _positionCoefficient = _scrollRect.horizontal ? _coefficient_Horizontal : _coefficient_Vertical;
        _positionCoefficientSigned = _scrollRect.horizontal ? _coefficientSigned_Horizontal : _coefficientSigned_Vertical;

        _scrollRect.onValueChanged.RemoveAllListeners();
        _scrollRect.onValueChanged.AddListener(OnMove);

        
        InitItem();
    }

    public void Reload(int totalItemCount)
    {
        _totalItemCount = totalItemCount;
        _curId = 0;
        SelectedIndex = -1;
        UpdateItem();
        InitItemPos(Vector2.zero);
        _scrollRect.horizontalNormalizedPosition = 0;
        _scrollRect.verticalNormalizedPosition = 1;
        OnMove(new Vector2(_scrollRect.horizontalNormalizedPosition, _scrollRect.verticalNormalizedPosition));
    }

    public void ReloadView()
    {
        UpdateItem();
    }

    public void SetPosition(int index)
    {
        float x = 0;
        if (_totalItemCount>1)
            x = (float)(index) / (_totalItemCount-1);

        float y = 1;
        if (_totalItemCount > 1)
            y = (float)(_totalItemCount - index) / (_totalItemCount-1);

        _scrollRect.horizontalNormalizedPosition = x;
        _scrollRect.verticalNormalizedPosition = y;
        OnMove(new Vector2(_scrollRect.horizontalNormalizedPosition, _scrollRect.verticalNormalizedPosition));
    }

    public void SetPosition(Vector2 pos)
    {
        _scrollRect.horizontalNormalizedPosition = pos.x;
        _scrollRect.verticalNormalizedPosition = pos.y;
        OnMove(new Vector2(_scrollRect.horizontalNormalizedPosition, _scrollRect.verticalNormalizedPosition));
    }

    public Vector2 GetCurrentPosition()
    {
        return new Vector2(_scrollRect.horizontalNormalizedPosition, _scrollRect.verticalNormalizedPosition);
    }

    public Vector2 GetStartPosition(int index)
    {
        Vector2 height = _positionCoefficient.Multiple(new Vector2(_scrollViewport.rect.width, _scrollViewport.rect.height));
        Vector2 allHeight = _positionCoefficient.Multiple(new Vector2(_scrollContent.rect.width, _scrollContent.rect.height));

        Vector2 start= (allHeight - height);
        Vector2 rect = _positionCoefficient.Multiple(new Vector2(_items[0].rect.width +_itemGap, _items[0].rect.height + _itemGap));

        Vector2 pos = new Vector2(0, 0);
        if (_scrollRect.horizontal)
        {
            if(start.x>0)
                pos.x = (rect.x * index) / start.x;

            if (pos.x > 1)
                pos.x = 1;
        }
        else
        {
            if (start.y > 0)
                pos.y = 1.0f - (rect.y * index) / start.y;

            if (pos.y < 0)
                pos.y = 0;
        }

        return pos; 
    }

    public void Refresh()
    {
        OnMove(new Vector2(_scrollRect.horizontalNormalizedPosition, _scrollRect.verticalNormalizedPosition));
    }

    void OnMove(Vector2 position)
    {
        if (this._item.GetComponent<UIScrollView2Item>() != null && _selectedIndex >= 0)
        {
            int dex = int.Parse(this._items[_selectedIndex % _itemCount].name);
            if (dex != _selectedIndex)
                this._items[_selectedIndex % _itemCount].GetComponent<UIScrollView2Item>().Selected(false);
            else this._items[_selectedIndex % _itemCount].GetComponent<UIScrollView2Item>().Selected(true);
        }

        Vector2 height = _positionCoefficient.Multiple(new Vector2(_scrollViewport.rect.width, _scrollViewport.rect.height));
        Vector2 allHeight = _positionCoefficient.Multiple(new Vector2(_scrollContent.rect.width, _scrollContent.rect.height));

        Vector2 startY = (allHeight - height) * (1 - position.y);
        if (_scrollRect.horizontal)
        {
            startY = (allHeight - height) * (position.x);
        }

        
        Vector2 endY = startY + height;

        bool startFind= false;
        for(int i=0;i< _totalItemCount;i++)
        {
            Vector2 rect = new Vector2(_items[0].rect.width, _items[0].rect.height);

            Vector2 startPosy =(_positionCoefficient.Multiple(rect) + _positionCoefficient.Multiple(new Vector2(this._itemGap , this._itemGap))) * i;
            Vector2 endPosy = (_positionCoefficient.Multiple(rect) + _positionCoefficient.Multiple(new Vector2(this._itemGap, this._itemGap))) * (i+1);

            //上方
            if (_scrollRect.horizontal)
            {
                if (endPosy.x < startY.x)
                {
                    continue;
                }
            }
            else
            {
                if (endPosy.y < startY.y)
                {
                    continue;
                }
            }

            //下方
            if (_scrollRect.horizontal)
            {
                if (startPosy.x > endY.x  )
                {
                    continue;
                }
            }
            else
            {
                if (startPosy.y > endY.y)
                {
                    continue;
                }
            }

            //找到第一个显示的Item索引
            if (!startFind)
            {
                startFind = true;
                _curId = i;
            }

            int index = i % _itemCount;
            RectTransform currentItem = _items[index];
 
            Vector2 pos = Vector2.zero;
            pos =  _positionCoefficientSigned.Multiple(startPosy);

            currentItem.anchoredPosition = pos;

            OnItemUpdate(false, i, _items[index].gameObject);
        }      
    }

    void Update()
    {
        int curIndex = _curId % _itemCount;
        for(int i= curIndex+1; i < curIndex + _items.Count;i++)
        {
            if(i < _totalItemCount)
            {
                RectTransform lastItem = _items[(i - 1) % _itemCount];

                Vector2 pos = Vector2.zero;
                pos.x = lastItem.anchoredPosition.x + (lastItem.rect.width + _itemGap) * _positionCoefficientSigned.x;
                pos.y = lastItem.anchoredPosition.y + (lastItem.rect.height + _itemGap) * _positionCoefficientSigned.y;

                if (_scrollRect.horizontal)
                {
                    if(pos.x >= _scrollContent.sizeDelta.x)
                    {
                        pos.x += 10000;
                    }
                }
                else
                {
                    if(pos.y <= -_scrollContent.sizeDelta.y)
                    {
                        pos.y -= 10000;
                    }
                }

                _items[i % _itemCount].anchoredPosition = pos;
            }

        }
    }

    void LoadNextItem(int newItemId, RectTransform item)
    {
        Vector2 contentSize = _scrollContent.sizeDelta;

        RectTransform lastItem = _items[ (newItemId-1) % _itemCount];

        Vector2 pos = Vector2.zero;
        pos.x = lastItem.anchoredPosition.x + (lastItem.rect.width + _itemGap) * _positionCoefficientSigned.x;
        pos.y = lastItem.anchoredPosition.y + (lastItem.rect.height + _itemGap) * _positionCoefficientSigned.y;
        item.anchoredPosition = pos;

    }

    void LoadPreItem(int newItemId, RectTransform item)
    {
        Vector2 contentSize = _scrollContent.sizeDelta;

        RectTransform lastItem = _items[(newItemId + 1) % _itemCount];

        Vector2 pos = Vector2.zero;
        pos.x = lastItem.anchoredPosition.x - (lastItem.rect.width + _itemGap) * _positionCoefficientSigned.x;
        pos.y = lastItem.anchoredPosition.y - (lastItem.rect.height + _itemGap) * _positionCoefficientSigned.y;

        item.anchoredPosition = pos;
    }

    void InitItem()
    {
        _totalItemCount = _itemCount;

        _curId = 0;

        _items = new List<RectTransform>();

        for (int i = 0; i < _itemCount; i++)
        {
            RectTransform item = GameObject.Instantiate(_item).transform as RectTransform;

            Vector3 localScale = item.localScale;
            item.name = i.ToString();
            item.SetParent(_scrollContent);
            item.localScale = localScale;
            item.localRotation = Quaternion.identity;
            item.localPosition = Vector3.zero;
            item.gameObject.SetActive(false);

            if (OnItemUpdate != null)
            {
                if (OnItemUpdate(true, i, item.gameObject))
                {
                    item.gameObject.SetActive(true);
                }
            }

            _items.Add(item);

        }

        InitItemPos(Vector2.zero);
    }

    void InitItemPos(Vector2 startPos)
    {
        Vector2 pivot = _itemPivot;
        Vector2 coefficient = _positionCoefficientSigned;
        startPos = startPos.Multiple(_positionCoefficient);

        for (int i = 0; i < _items.Count; i++)
        {
            RectTransform item = _items[i];
            item.changePivot(_itemPivot);
            item.anchorMin = _itemAnchorMin;
            item.anchorMax = _itemAnchorMax;

            if (!item.gameObject.activeSelf)
                continue;

            item.anchoredPosition = startPos;
            startPos += coefficient.Multiple(item.sizeDelta);
            startPos += _itemGap * coefficient;
        }

        for(int i= _items.Count;i< _totalItemCount;i++)
        {
            RectTransform item = _items[0];
            startPos += coefficient.Multiple(item.sizeDelta);
            startPos += _itemGap * coefficient;
        }

        startPos -= _itemGap * coefficient;

        Vector2 oldSize = _scrollContent.sizeDelta;
        startPos = startPos.Multiple(coefficient);
        coefficient = coefficient.abs();
        coefficient = coefficient.reverse();
        oldSize = oldSize.Multiple(coefficient);

        _scrollContent.sizeDelta = oldSize + startPos;

    }

    void UpdateItem()
    {
        for (int i = 0; i < _items.Count; i++)
        {
            if (OnItemUpdate(false, i, _items[i].gameObject))
            {
                _items[i].gameObject.SetActive(true);
            }
            else
            {
                _items[i].gameObject.SetActive(false);
            }
        }
    }

}
