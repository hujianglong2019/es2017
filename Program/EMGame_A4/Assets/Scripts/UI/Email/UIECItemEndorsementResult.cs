using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIECItemEndorsementResult : UIEmailContentItem
{
    protected List<PeripheralProductData> _productDatas;
    public Text _describe;
    public UIScrollViewLayoutGroup _resultScrollView;

    bool OnResultItem(int index, GameObject item)
    {
        if (index >= _productDatas.Count)
            return false;

        item.GetComponent<UIECItemEndorsementResultItem>().Show(_productDatas[index]);
        return true;
    }

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);
        _productDatas = _data.data as List<PeripheralProductData>;
        _resultScrollView.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnResultItem), _productDatas.Count);
        _baseContent._sender.Show(_data.GetTitle(), _data.sender);
        _describe.text = Language.Instance.GetText(_data.content);
    }

    public override void OnClickConfirm()
    {
        base.OnClickConfirm();

        long addMoney = 0;
        for (int i = 0; i < _productDatas.Count; i++)
        {
            addMoney += _productDatas[i].results[_productDatas[i].results.Count - 1].addMoney;
        }

        GameManager.Instance._game._finance.Income(GameManager.Instance._game.CurrentDate, "STRINGS.UI.EMAIL.ENDORSEMENT.PRODUCT", addMoney, TransactionItem.IncomeType.EndorseProduct);//如有多个代言，金钱一起结算
    }
}
