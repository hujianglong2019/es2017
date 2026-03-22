using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using XL.Game.Language;
using TMPro;
using System;

public class UIFinanceCostItem : MonoBehaviour
{
    public Text _title;
    public Text _value;
    public GameObject _image;
    public UICurrentFinance _currentFinance;

    public Color _red;
    public Color _green;

    public void Show(EMTeamMember member)
    {
        _value.ShowText("-" + Utility.GetMoneyWithSymbol(member.CurrentContract.salary, GameConst.CurrencyType(), false));
        _title.ShowText(member._data.fullname);

        Vector2 rect = _image.GetComponent<RectTransform>().sizeDelta;
        _image.GetComponent<RectTransform>().sizeDelta = new Vector2(rect.x * ((float) member.CurrentContract.salary / (float) _currentFinance._totalCost), rect.y);
    }

    public void Show(EMStaffCoach staff)
    {
        _value.ShowText("-" + Utility.GetMoneyWithSymbol(staff._data.salary, GameConst.CurrencyType(), false));
        _title.ShowText(staff._data.name);

        Vector2 rect = _image.GetComponent<RectTransform>().sizeDelta;
        _image.GetComponent<RectTransform>().sizeDelta = new Vector2(rect.x * ((float) staff._data.salary / (float)_currentFinance._totalCost), rect.y);
    }

    public void Show(EMStaffObserver staff)
    {
        _value.ShowText("-" + Utility.GetMoneyWithSymbol(staff._data.salary, GameConst.CurrencyType(), false));
        _title.ShowText(staff._data.name);

        Vector2 rect = _image.GetComponent<RectTransform>().sizeDelta;
        _image.GetComponent<RectTransform>().sizeDelta = new Vector2(rect.x * ((float)staff._data.salary / (float)_currentFinance._totalCost), rect.y);
    }

    public void Show(List<int> room)
    {
        int id = room[0];
        int level = room[1];

        LuaManager.CfgRoomData data = LuaManager.Instance.GetFacilityRoomData(id, level == 0 ? 1 : level);
        _title.ShowText(data.name);
        _value.ShowText("-" + Utility.GetMoneyWithSymbol(Convert.ToInt64(level == 0 ? 0 : data.cost3), GameConst.CurrencyType(), false));

        Vector2 rect = _image.GetComponent<RectTransform>().sizeDelta;
        _image.GetComponent<RectTransform>().sizeDelta = new Vector2(rect.x * ((float) level == 0 ? 0 : data.cost3 / (float)_currentFinance._totalCost), rect.y);
    }
}
