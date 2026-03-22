using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class UIEnduranceBar : MonoBehaviour
{
    public int _itemTotalCount;
    public GridLayoutGroup _front;
    public GridLayoutGroup _bg;
    public GameObject _frontItem;
    public GameObject _bgItem;

    public bool _colorChange = true;

    public RectTransform _shine;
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

            while (i >= _front.transform.childCount)
            {
                RectTransform frontChild = Instantiate(_frontItem.GetComponent<RectTransform>(), Vector3.zero, Quaternion.identity) as RectTransform;
                frontChild.SetParent(_front.transform);
                frontChild.localScale = Vector3.one;
                frontChild.localPosition = Vector3.zero;
            }

            GameObject go1 = _bg.transform.GetChild(i).gameObject;
            Utility.SetActive(go1, true);
        }
    }

    public void ShowBar(int currentEndurance, int total)
    {
        if (currentEndurance > total)
            currentEndurance = total;

        _itemTotalCount = total;
        ShowBg();

        Color frontColor = LuaManager.Instance.GetEnduranceCfg(currentEndurance).GetColor();
        for (int i = 0; i < _front.transform.childCount; i++)
        {
            Utility.SetActive(_front.transform.GetChild(i).gameObject, false);
            if(_colorChange)
                _front.transform.GetChild(i).GetComponent<Image>().color = frontColor;
        }

        for (int i = 0; i < currentEndurance; i++)
        {
            GameObject go = _front.transform.GetChild(i).gameObject;
            Color c = go.GetComponent<Image>().color;
            c.a = 1;
            go.GetComponent<Image>().color = c;

            Utility.SetActive(go, true);
        }

        if (_shine != null)
            _shine.gameObject.SetActive(false);

        if (_shineList != null)
        {
            foreach (var item in _shineList)
            {
                Utility.SetActive(item.gameObject, false);
            }
        }
    }

    public void ShowCostBar(int currentEndurance, int total, int cost)
    {
        if (currentEndurance > total)
            currentEndurance = total;

        ShowBar(currentEndurance, total);

        bool reduce = cost < 0;

        if (_shine == null)
        {
            return;
        }

        if (_shineList == null)
            _shineList = new List<RectTransform>();

        foreach (var item in _shineList)
        {
            Utility.SetActive(item.gameObject, false);
        }

        cost = Mathf.Abs(cost);
        for (int i = 0; i < cost; i++)
        {
            while (i >= _shineList.Count)
            {
                RectTransform shine = Instantiate(_shine, Vector3.zero, Quaternion.identity) as RectTransform;
                shine.SetParent(_shine.transform);
                shine.localScale = Vector3.one;
                shine.localPosition = Vector3.zero;
                _shineList.Add(shine);
            }

            if (currentEndurance - i - 1 >= 0)
            {
                GameObject go = _shineList[i].gameObject;
                Utility.SetActive(go, true);

                float itemWidth = _front.cellSize.x;
                float itemHeight = _front.cellSize.y;

                Transform parent = _front.transform.GetChild(reduce ? currentEndurance - i - 1 : currentEndurance + i);

                _shineList[i].sizeDelta = new Vector2(itemWidth, itemHeight);
                _shineList[i].SetParent(parent);
                _shineList[i].localScale = Vector3.one;
                _shineList[i].anchoredPosition = Vector2.zero;

                Color c = parent.GetComponent<Image>().color;
                c.a = 0;
                parent.GetComponent<Image>().color = c;
                parent.gameObject.SetActive(true);
            }
        }
    }
}
