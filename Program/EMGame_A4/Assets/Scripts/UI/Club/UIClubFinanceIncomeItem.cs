using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using XL.Game.Language;
using TMPro;

public class UIClubFinanceIncomeItem : MonoBehaviour
{
    public Text _title;
    public Text _value;

    public Color _red;
    public Color _green;

    public void Show(TransactionItem item)
    {
        _title.ShowText(item.title);
            
        if (item.cost > 0)
        {
            _value.color = _green;
        }
        else if(item.cost < 0)
        {
            _value.color = _red;
        }
        else
        {
            //_value.ShowTextMesh("");
        }

        _value.ShowText(Utility.GetMoneyWithSymbol(item.cost, GameConst.CurrencyType()));
    }

    public void Show(string title,List<TransactionItem> list,int seasonID)
    {
        long cost = 0;
        _title.ShowText(title);
        for (int i = 0; i < list.Count; i++)
        {
            if(list[i].seasonId == seasonID)
                cost += list[i].cost;
        }
        if (cost > 0)
        {
            _value.color = _green;
            //_value.text = "";
        }
        else if (cost < 0)
        {
            _value.color = _red;
           // _value.text = "";
        }
        else
        {
            //_value.text = "";
        }

        _value.ShowText(Utility.GetMoneyWithSymbol(cost, GameConst.CurrencyType()));
    }
}
