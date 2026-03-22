using UnityEngine;
using UnityEngine.UI;
using System;
using XL.Game.Language;

public class UIECItemEndorsementResultItem : MonoBehaviour
{
    public Text description;
    public UIFacilityPeripheralItem _product;

    public Text resultTitle;
    public Text paybackTitle;
    public Text payback;

    protected LuaManager.CfgPeripheralProduct _cfgProduct;

    public void Show(PeripheralProductData product)
    {
        _product.Show(0,0,product);
        TimeSpan gap = GameManager.Instance._game.CurrentDate - product.startPeripheralTime;
        int weekCount = gap.Days / 7;

        if (product.teamMemberId > 0)
            description.text = string.Format(Language.Instance.GetText("STRINGS.UI.EMAIL.ENDORSEMENT.PRODUCTITEM"), GameManager.Instance._game.GetTeamMember(product.teamMemberId)._data.nickName, weekCount.ToString());
        else
            description.text = Language.Instance.GetText("STRINGS.UI.EMAIL.ENDORSEMENT.INVESTMENTCOMPLETE");

        _cfgProduct = LuaManager.Instance.GetPeripheralProduct(product.peripheralProductId);
      
        resultTitle.text = Language.Instance.GetText("STRINGS.UI.EMAIL.ENDORSEMENT.ENDORSEMENTRESULT");
        paybackTitle.text = Language.Instance.GetText("STRINGS.UI.BUSINESS.INCOMERETURN");
        payback.text = Utility.GetMoneyWithSymbol(product.results[product.results.Count - 1].addMoney, GameConst.CurrencyType());
    }
}
