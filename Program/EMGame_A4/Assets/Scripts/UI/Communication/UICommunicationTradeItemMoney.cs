using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UICommunicationTradeItemMoney : UICommunicationTradeItemBase
{
    public Text _moneyText;
    
    public override void Show(UICommunicationTrade.TradeData data)
    {
        base.Show(data);
 
        if (null != data)
        {
            _moneyText.text = Utility.GetMoneyWithSymbol(data.money, GameConst.CurrencyType(), false);
        }
    }
}
