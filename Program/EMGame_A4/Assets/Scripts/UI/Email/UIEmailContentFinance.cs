using UnityEngine;
using System;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;
using System.Collections.Generic;

public class UIEmailContentFinance : UIEmailContentItem
{
    protected List<TransactionItem> _transactionItems;

    public Text _describe;
    public Text _title;
    public UIScrollViewLayoutGroup _transactionScrollView;

    protected virtual bool OnContractItem( int index, GameObject item)
    {
        if (index >= _transactionItems.Count)
            return false;

        item.gameObject.name = index.ToString();
        item.transform.GetChild(0).GetComponent<Text>().ShowText(_transactionItems[index].title);
        Text vlueText = item.transform.GetChild(1).GetComponent<Text>();
        vlueText.ShowText(Utility.GetMoneyWithSymbol(_transactionItems[index].cost, GameConst.CurrencyType()));

        if (_transactionItems[index].cost > 0)
        {
            vlueText.color = new Color(166f / 255f, 240f / 255f, 101f / 255f);
        }
        else
        {
            vlueText.color = new Color(253f / 255f, 110f / 255f, 110f / 255f);
        }

        return true;
    }
    
    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);
        ShowContentCustom();
    }

    public virtual void ShowContentCustom()
    {
        _transactionItems = _data.data as List<TransactionItem>;
        _transactionScrollView.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnContractItem), _transactionItems.Count);
    }

}