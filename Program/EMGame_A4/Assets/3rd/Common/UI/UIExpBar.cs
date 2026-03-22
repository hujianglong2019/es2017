using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class UIExpBar : MonoBehaviour
{
    public int _itemTotalCount;
    public Color _useColor;
    public RectTransform _mask, _bgMask;
    public GridLayoutGroup _front;
    public GridLayoutGroup _bg;
    public GameObject _frontItem;
    public GameObject _bgItem;
    public RectTransform _shine;
    public bool _showHint = false;
    private UIHintCustom _hint;
    protected List<RectTransform> _shineList;

    void ShowBg()
    {
        for (int i = 0; i < _bg.transform.childCount; i++)
        {
            Utility.SetActive(_bg.transform.GetChild(i).gameObject, false);
        }

        for (int i = 0; i < _itemTotalCount; i++)
        {
            while (i >= _bg.transform.childCount)
            {
                RectTransform bgChild = Instantiate(_bgItem.GetComponent<RectTransform>(), Vector3.zero, Quaternion.identity) as RectTransform;
                bgChild.SetParent(_bg.transform);
                bgChild.localScale = Vector3.one;
                bgChild.localPosition = Vector3.zero;
            }
            GameObject go1 = _bg.transform.GetChild(i).gameObject;
            Utility.SetActive(go1, true);
        }

    }

    public void ShowBar(float currentCellCount, float totalCellCount)
    {
        if (currentCellCount < 0)
            currentCellCount = 0;

        bool totalIsInt = int.TryParse(totalCellCount.ToString(), out _itemTotalCount);
        if(!totalIsInt)
            _itemTotalCount = (int)totalCellCount + 1;
        ShowBg();

        int currentIntCount =(int)(currentCellCount);
        float currentFloatLeft = currentCellCount - currentIntCount;
        currentIntCount += 1;

        if (currentCellCount >= 0)
        {
            for (int i = 0; i < currentIntCount; i++)
            {
                while (i >= _front.transform.childCount)
                {
                    RectTransform frontChild = Instantiate(_frontItem.GetComponent<RectTransform>(), Vector3.zero, Quaternion.identity) as RectTransform;
                    frontChild.SetParent(_front.transform);
                    frontChild.localScale = Vector3.one;
                    frontChild.localPosition = Vector3.zero;
                }

                GameObject go = _front.transform.GetChild(i).gameObject;
                Utility.SetActive(go, true);
            }
        }
   
        float itemWidth = _front.cellSize.x;
        float itemSpace = _front.spacing.x;

        float showLength = (itemWidth + itemSpace) * (currentIntCount - 1)+ itemWidth* currentFloatLeft;
        _mask.sizeDelta = new Vector2(showLength, _mask.sizeDelta.y);

        float totalFloatLeft = totalCellCount - _itemTotalCount;
        showLength = (itemWidth + itemSpace) * (_itemTotalCount - (totalIsInt ? 0 : 1)) + itemWidth * totalFloatLeft - itemSpace;
        if(null != _bgMask)
            _bgMask.sizeDelta = new Vector2(showLength, _bgMask.sizeDelta.y);

        if (_shine != null)
            _shine.gameObject.SetActive(false);

        if(_shineList !=null)
        {
            foreach (var item in _shineList)
            {
                Utility.SetActive(item.gameObject, false);
            }
        }
    }

    public void ShowCostBar(float currentCellCount, int totalCellCount, float costCellCount)
    {
        ShowBar(currentCellCount, totalCellCount);

        if (_shine == null)
        {
            return;
        }

        costCellCount = Mathf.Abs(costCellCount);

        //消耗 大于 当前，显示消耗全部当前
        if (costCellCount > currentCellCount)
            costCellCount = currentCellCount;

        int currentIntCount = (int)(currentCellCount);
        float currentFloatLeft = currentCellCount - currentIntCount;
        currentIntCount += 1;


        float itemWidth = _front.cellSize.x;
 
        List<float> shineWidths = new List<float>();
        if(currentFloatLeft >= costCellCount)
        {
            //小于尾部
            shineWidths.Add(costCellCount);
        }
        else if(currentFloatLeft < costCellCount)
        {
            //尾部
            shineWidths.Add(currentFloatLeft);

            //整体
            float de = costCellCount - currentFloatLeft;
            int count = (int)(de);
            for(int i=0;i<count;i++)
            {
                shineWidths.Add(1);
            }

            float deLeft = de - count;
            if(deLeft>=0)
            {
                shineWidths.Add(deLeft);
            }
        }
       
        if (_shine != null)
        {
            if (_shineList == null)
                _shineList = new List<RectTransform>();

            foreach(var item in _shineList)
            {
                Utility.SetActive(item.gameObject, false);
            }

            for (int i=0;i< shineWidths.Count;i++)
            {
                while (i >= _shineList.Count)
                {
                    RectTransform shine = Instantiate(_shine, Vector3.zero, Quaternion.identity) as RectTransform;
                    shine.SetParent(_shine.transform);
                    shine.localScale = Vector3.one;
                    shine.localPosition = Vector3.zero;
                    _shineList.Add(shine);
                }
                if (currentIntCount - i - 1 >= 0)
                {
                    GameObject go = _shineList[i].gameObject;
                    Utility.SetActive(go, true);

                    _shineList[i].sizeDelta = new Vector2(shineWidths[i] * itemWidth, _shine.sizeDelta.y);
                    _shineList[i].SetParent(_front.transform.GetChild(currentIntCount - i - 1));
                    _shineList[i].localScale = Vector3.one;
                    _shineList[i].localPosition = Vector3.zero;

                    if (i == 0)
                    {
                        float dx = (currentFloatLeft - shineWidths[i]) * itemWidth;
                        _shineList[i].anchoredPosition = new Vector2(dx, 0);
                    }

                    if (i > 0 && i == shineWidths.Count - 1)
                    {
                        float dx = (1 - shineWidths[i]) * itemWidth;
                        _shineList[i].anchoredPosition = new Vector2(dx, 0);
                    }
                }
            }
        }
    }

    public void SetHint(string hint)
    {
        if (_showHint)
        {
            if (null == _hint)
                _hint = GetComponent<UIHintCustom>();
            if (null == _hint)
                _hint = gameObject.AddComponent<UIHintCustom>();

            _hint._content = hint;
        }
    }
}
