using UnityEngine;
using System.Collections.Generic;

public class UICommunicationTradeItemBase : MonoBehaviour
{
    public UICommunicationTrade.TradeData _data;

    public virtual void Show(UICommunicationTrade.TradeData data)
    {
        _data = data;
        Utility.SetActive(gameObject, true);
    }
}
