using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System;
using XL.Game.Language;

public class UIEmailContentItemSponsorItem : UIScrollView2Item
{
    public Image _icon;
    public Text _name;
    public Text _money;
    public Text _bonus;
    public Text _seasonCount;
    public Image _signedContractKuang;
    public GameObject _trueSponser;

    public void Show(EmailData.SponsorData emailData)
    {
        LuaManager.CfgSponsorContract contractData = LuaManager.Instance.GetSponsorContract(emailData.level, emailData.id);
        LuaManager.CfgSponsor sponsor = LuaManager.Instance.GetSponsor(contractData.sponsorId);

        _icon.sprite = ResourceManager.FindSprite("UI/UISponsorLogo/SponsorLogo" , sponsor.icon);
        _name.ShowText(sponsor.name);

        if (null != _trueSponser)
        {
            if (sponsor.id > 100)
                Utility.SetActive(_trueSponser, true);
            else Utility.SetActive(_trueSponser, false);
        }

        float sponsorWeight = LuaManager.Instance.sponsorWeight[GameManager.Instance._game._sponsorManager._sponsorWeightIndex];

        float money = sponsorWeight * contractData.money;
        _money.text = Utility.GetMoneyWithSymbol(Convert.ToInt64(money), GameConst.CurrencyType());

        float bonus = sponsorWeight * contractData.promotionBonus;
        _bonus.text = Utility.GetMoneyWithSymbol(Convert.ToInt64(bonus), GameConst.CurrencyType());

        if (emailData.sponsorImpressionBonusAdd > 0)
        {
            _money.text += "(+" + ((int)(contractData.money * emailData.sponsorImpressionBonusAdd)).ToString() + ")";

            if (_money.gameObject.GetComponent<UIHintCustom>() == null)
                _money.gameObject.AddComponent<UIHintCustom>();

            _money.gameObject.GetComponent<UIHintCustom>()._content = Language.Instance.GetText("STRINGS.UI.BUSINESS.INFLUENCE_SPONSOR") + "(" + Utility.GetMoneyWithSymbol(Convert.ToInt64(contractData.money * emailData.sponsorImpressionBonusAdd), GameConst.CurrencyType()) + ")";
        }
        else
        {
            if (_money.gameObject.GetComponent<UIHintCustom>() != null)
                _money.gameObject.GetComponent<UIHintCustom>()._content = "";
        }

        _seasonCount.text = contractData.seasonCount.ToString() + " " + Language.Instance.GetText("STRINGS.UI.FINANCE.SEASON");
    }
}
