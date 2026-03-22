using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using XL.Game.Language;

public class UITeamMemberItemContract : MonoBehaviour
{
    private EMTeamMember _member;

    public UIClubIcon _teamIcon;
    public TMPro.TMP_Text _teamNamePro;
    public Text _contractSalaryLimit;
    public Text _playervalue;
    public Text _listingTip;

    public Button _btnContract;
    public Button _btnTransfer;

    public Text _freeAgent, _freeAgentValue;

    public GameObject _bg;

    void Awake()
    {
        //_btnTransfer.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickTransfer);
        //_btnContract.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickContract);
    }

    void OnClickContract()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.ContractPlayer, UIManager.CanvasType.normal, _member);
    }

    void OnClickTransfer()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.ContractTransfer, UIManager.CanvasType.normal, _member);
    }

    
    public void Show(EMTeamMember member)
    {
        if (null == member)
            return;

        _member = member;

        if (null != _bg)
            _bg.SetActive(_member.CurrentContract != null);

        bool clear = member.Knowledge == 1;

        if (_member.CurrentContract != null)
        {
            EMClub club = _member.GetClub();
            if (null == club)
            {
                return;
            }

            _teamIcon.gameObject.SetActive(true);
            _teamIcon.ShowIcon(club._data.figure);
            _teamNamePro.text = "<link=\"ai_club:" + club._data.id.ToString() + "\">" + club._data.name + "</link>";
            _freeAgent.gameObject.SetActive(false);

            if (clear)
            {
                DateTime e = _member.CurrentContract.EndDate;
                string salaryAndLimit = Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.SALARYUNTIL");
                salaryAndLimit = string.Format(salaryAndLimit, Utility.GetMoneyWithSymbol(_member.CurrentContract.salary, GameConst.CurrencyType(), false), GameConst.CurrentTimeFormat(e));
                _contractSalaryLimit.text = salaryAndLimit;
                _playervalue.text = Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.PLAYERVALUE") + " " + Utility.GetMoneyWithSymbol(_member.PlayerValue, GameConst.CurrencyType(), false);
            }
            else
            {
                _contractSalaryLimit.text = Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.UNKNOWNCONTRACT");
                _playervalue.text = Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.PLAYERVALUE") + " " + Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.UNKNOWN");
            }

            if(_member.ContractStatus== ContractStatus.Listing)
            {
                _listingTip.gameObject.SetActive(true);
                _listingTip.ShowText("STRINGS.UI.TRANSFER.CONTRACTSTATUS.LISTING");
            }
            else if(_member.ContractStatus == ContractStatus.Traded)
            {
                _listingTip.gameObject.SetActive(true);
                _listingTip.ShowText("STRINGS.UI.TRANSFER.CONTRACTSTATUS.TRADED");
            }
        }
        else
        {
            _teamIcon.gameObject.SetActive(false);
            _listingTip.gameObject.SetActive(false);
            _teamNamePro.text = "";
            _playervalue.text = "";
            _contractSalaryLimit.text = "";

            _freeAgent.gameObject.SetActive(true);
            _freeAgentValue.text = Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.PLAYERVALUE") + " " + (clear ? Utility.GetMoneyWithSymbol(_member.PlayerValue, GameConst.CurrencyType(), false) : Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.UNKNOWN"));
        }

        if (GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember().Count >= EMClub.GetPlayerNumber()) //已满员
        {
            _btnTransfer.interactable = false;
        }
        else
        {
            _btnTransfer.interactable = true;
        }
    }
}
