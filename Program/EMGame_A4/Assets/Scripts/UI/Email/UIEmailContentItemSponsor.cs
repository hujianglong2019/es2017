using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentItemSponsor : UIEmailContentItem
{
    public Text _description;
    public GameObject _contractItem1;
    public GameObject _contractItem2;

    protected List<EmailData.SponsorData> _contracts;
    protected bool _sponsorSelected;
 
    private int _selectedIndex;

    public UITutorialSequence _tutorialSequence;

    public override void OnClickConfirm()
    {
        base.OnClickConfirm();

        if (_sponsorSelected)
            return;

        if (_selectedIndex < 0 || _selectedIndex >= _contracts.Count)
            return;

        LuaManager.CfgSponsorContract contract = LuaManager.Instance.GetSponsorContract(_contracts[_selectedIndex].level, _contracts[_selectedIndex].id);
        GameManager.Instance._game._sponsorManager._sponsorContractLevel = contract.level;
        GameManager.Instance._game._sponsorManager._leagueSponsorAttractive = _contracts[_selectedIndex].sponsorImpressionBonusAdd;
        GameManager.Instance._game._sponsorManager._sponsorContractId = contract.id;
        GameManager.Instance._game._sponsorManager._sponsorStartDate =new DateTime(GameManager.Instance._game.CurrentDate.Year, GameManager.Instance._game.CurrentDate.Month, GameManager.Instance._game.CurrentDate.Day);
        GameManager.Instance._game._sponsorManager._sponsorEndDate = GameManager.Instance._game._sponsorManager._sponsorStartDate.AddMonths(contract.seasonCount * EMDataFunctionLeague.gSeasonMonthLength);
        //GameManager.Instance._game._sponsorManager._sponsorEndDate = GameManager.Instance._game._sponsorManager._sponsorStartDate; 

        _contracts[_selectedIndex].selected = true;
        float sponsorWeight = LuaManager.Instance.sponsorWeight[GameManager.Instance._game._sponsorManager._sponsorWeightIndex];

        long money = Convert.ToInt64((sponsorWeight + _contracts[_selectedIndex].sponsorImpressionBonusAdd) * contract.money);
        GameManager.Instance._game._finance.Income(GameManager.Instance._game.CurrentDate, "STRINGS.UI.EMAIL.FINANCE.SPONSORNAME", money, TransactionItem.IncomeType.Sponsoring);

        LuaManager.CfgSponsor sponsor = LuaManager.Instance.GetSponsor(contract.sponsorId);
        string s = Language.Instance.GetText("STRINGS.UI.EMAIL.SPONSOR.NEWCONTRACT");
        s = string.Format(s, Language.Instance.GetText(sponsor.name), Utility.GetMoneyWithSymbol(money, GameConst.CurrencyType()));
        _description.text = s;
        ShowContent(_baseContent,_data);
    }

    public void Select(int index)
    {
        _selectedIndex = index;
    }

    void OnClickItem(GameObject item)
    {
        int index = int.Parse(item.name);

        _selectedIndex = index;

        if (!_sponsorSelected)
        {
            for (int i = 0; i < _contracts.Count; i++)
            {
                GameObject otheritem = _contractItem1.transform.GetChild(i % 3).gameObject;
                if (i >= 3)
                    otheritem = _contractItem2.transform.GetChild(i % 3).gameObject;

                otheritem.GetComponent<UIEmailContentItemSponsorItem>()._signedContractKuang.gameObject.SetActive(false);
            }
            item.GetComponent<UIEmailContentItemSponsorItem>()._signedContractKuang.gameObject.SetActive(true);
        }
    }

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);

        if (_tutorialSequence == null)
        {
            Transform tutorial = this.transform.Find("Tutorial");
            if (tutorial != null)
            {
                _tutorialSequence = tutorial.GetComponent<UITutorialSequence>();
            }
        }

        if (_tutorialSequence != null)
        {
            _tutorialSequence.StartTutorial(this.gameObject, UIManager.CanvasType.normal);
        }

        _contracts = _data.data as List<EmailData.SponsorData>;

        _description.text = Language.Instance.GetText("STRINGS.UI.EMAIL.SPONSOR.SPONSORSELECTDESC");


        for (int i = 0; i < _contractItem1.transform.childCount; i++)
        {
            _contractItem1.transform.GetChild(i).gameObject.SetActive(false);
        }

        for (int i = 0; i < _contractItem2.transform.childCount; i++)
        {
            _contractItem2.transform.GetChild(i).gameObject.SetActive(false);
        }

        _sponsorSelected = false;
        int selectIndex = 0;
        for (int i=0;i<_contracts.Count;i++)
        {
            if (_contracts[i].selected)
            {
                selectIndex = i;
                _sponsorSelected = true;
                break;   
            }   
        }

        for (int i = 0; i < _contracts.Count; i++)
        {
            GameObject item = null;
            if (i < 3)
                item = _contractItem1.transform.GetChild(i).gameObject;
            if (i>=3)
                item = _contractItem2.transform.GetChild(i - 3).gameObject;

            item.transform.Find("select").gameObject.SetActive(false);
            item.transform.Find("select").GetChild(0).gameObject.SetActive(false);

            item.SetActive(true);
            item.gameObject.name = i.ToString();

            item.GetComponent<Button>().onClick.RemoveAllListeners();
            if (_sponsorSelected)
            {
                item.GetComponent<Button>().interactable = false;
                if(i== selectIndex)
                {
                    item.transform.Find("select").gameObject.SetActive(true);
                    item.transform.Find("select").GetChild(0).gameObject.SetActive(true);
                }
            }
            else
            {
                if (i == 0)
                {
                    item.transform.Find("select").gameObject.SetActive(true);
                    OnClickItem(item);
                }
                   
                item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickItem(item); });
                item.GetComponent<Button>().interactable = true;
            }
            item.GetComponent<UIEmailContentItemSponsorItem>().Show(_contracts[i]);
        }

        if (_contracts.Count > 3)
        {
            _contractItem2.gameObject.SetActive(true);
        }
        else
        {
            _contractItem2.gameObject.SetActive(false);
        }
    }
}
