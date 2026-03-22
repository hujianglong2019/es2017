using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;


/// <summary>
/// 确定个数的 ScrollView ,条目不宜太多
/// </summary>


public class UIScrollViewFixed : MonoBehaviour {

	public GameObject _item;
    public int _itemGap = 10;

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


    public void Init(ItemUpdateDeleget onItemUpdate)
    {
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

        /*_scrollRect.onValueChanged.RemoveAllListeners();
        _scrollRect.onValueChanged.AddListener(OnMove);*/

        _items = new List<RectTransform>();
        OnItemUpdate = onItemUpdate;
    }

    public void SetPosition(Vector2 pos)
    {
        _scrollRect.horizontalNormalizedPosition = pos.x;
        _scrollRect.verticalNormalizedPosition = pos.y;
    }

    public void Reload(int totalItemCount)
    {
        _totalItemCount = totalItemCount;
 
        InitItem();
        UpdateItem();

        _scrollRect.horizontalNormalizedPosition = 0;
        _scrollRect.verticalNormalizedPosition = 1;
    }

    public void Refresh()
    {
        UpdateItem();
    }

    void Update()
    {
        for(int i= 0 ; i < _items.Count;i++)
        {
            Vector2 pos = Vector2.zero;
            if (i>0)
            {
                RectTransform lastItem = _items[i - 1];
                pos.x = lastItem.anchoredPosition.x + (lastItem.rect.width + _itemGap) * _positionCoefficientSigned.x;
                pos.y = lastItem.anchoredPosition.y + (lastItem.rect.height + _itemGap) * _positionCoefficientSigned.y;
            }
            _items[i].anchoredPosition = pos;
        }

        Vector2 startPos = Vector2.zero;
        Vector2 pivot = _itemPivot;
        Vector2 coefficient = _positionCoefficientSigned;
        startPos = startPos.Multiple(_positionCoefficient);

        for (int i = 0; i < _items.Count; i++)
        {
            RectTransform item = _items[i];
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

    void InitItem()
    {
        foreach(var it in _items)
        {
            it.gameObject.SetActive(false);
        }
        
        for (int i = 0; i < _totalItemCount; i++)
        {
            RectTransform item = null;
            if (i<_items.Count)
            {
                item = _items[i];
            }
            else
            {
                item = GameObject.Instantiate(_item).transform as RectTransform;
                Vector3 localScale = item.localScale;
                item.name = i.ToString();
                item.SetParent(_scrollContent);
                item.localScale = localScale;
                item.localRotation = Quaternion.identity;
                item.localPosition = Vector3.zero;
                item.gameObject.SetActive(false);
                _items.Add(item);
            }

            item.changePivot(_itemPivot);
            item.anchorMin = _itemAnchorMin;
            item.anchorMax = _itemAnchorMax;

            if (OnItemUpdate != null)
            {
                if (OnItemUpdate(true, i, item.gameObject))
                {
                    item.gameObject.SetActive(true);
                }
            }
        }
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
