using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class UICalenderWeekTitle : MonoBehaviour
{

    protected RectTransform[] _titles;

    void Awake()
    {
        _titles = new RectTransform[this.GetComponent<RectTransform>().childCount];

        for(int i=0;i< this.GetComponent<RectTransform>().childCount;i++)
        {
            _titles[i] = this.GetComponent<RectTransform>().GetChild(i).GetComponent<RectTransform>();
        }

        RectTransform rect = this.GetComponent<RectTransform>();
        float w = rect.rect.width / this.GetComponent<RectTransform>().childCount;

        for (int i = 0; i < this.GetComponent<RectTransform>().childCount; i++)
        {
            _titles[i].sizeDelta = new Vector2(w, _titles[i].sizeDelta.y);
            _titles[i].anchoredPosition = new Vector2(w / 2 + w * i, 0);
        }
    }

}
