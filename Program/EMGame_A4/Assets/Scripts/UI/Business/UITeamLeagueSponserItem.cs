using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;
using System;

public class UITeamLeagueSponserItem : MonoBehaviour
{
    public Image _icon;
    public Text _name;
    public UIOverallStar _itemStar;
    public Text _text1;
    public Text _text2;
    public Text _text3;
    public GameObject _item;
    public GameObject _select;
    public GameObject _trueSponser;

    // Use this for initialization
    void Start()
    {

    }

    public void ShowItem(LuaManager.CfgSponsorContract contract)
    {
        LuaManager.CfgSponsor sponsor = LuaManager.Instance.GetSponsor(contract.sponsorId);
        _icon.sprite = ResourceManager.FindSprite("UI/UISponsorLogo/SponsorLogo", sponsor.icon);
        _name.ShowText(sponsor.name);

        if (null != _trueSponser)
        {
            if (sponsor.id > 100)
                Utility.SetActive(_trueSponser, true);
            else Utility.SetActive(_trueSponser, false);
        }

        float sponsorWeight = LuaManager.Instance.sponsorWeight[GameManager.Instance._game._sponsorManager._sponsorWeightIndex];

        float money = sponsorWeight * contract.money;
        _text1.text = Utility.GetMoneyWithSymbol(Convert.ToInt64(money), GameConst.CurrencyType());

        float bonus = sponsorWeight * contract.promotionBonus;
        _text2.text = Utility.GetMoneyWithSymbol(Convert.ToInt64(bonus), GameConst.CurrencyType());

        _text3.text = contract.seasonCount.ToString() + " " + Language.Instance.GetText("STRINGS.UI.SPONSOR.SEASON");
        _itemStar.Show(1,contract.attractive/5,5);
    }
}
