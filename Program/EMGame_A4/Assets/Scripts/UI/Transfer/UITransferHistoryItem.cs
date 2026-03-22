using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;
using System.Collections.Generic;
using System;

public class UITransferHistoryItem : MonoBehaviour
{
    public Text _date;
    public TMPro.TextMeshProUGUI _name;
    //public Text _playerName;
    public UIClubIcon _clubIcon;
    //public Text _clubName;
    public Text _cost;
    public Text _freeAgent;
 
    public void Show(TransferHistoryData data,bool isIn)
    {
        EMTeam team = GameManager.Instance._game.GetTeam(data.outTeamId);

        if(isIn)
        {
            team = GameManager.Instance._game.GetTeam(data.inTeamId);
        }

        if (null != team)
        {
            _freeAgent.gameObject.SetActive(false);
            _clubIcon.gameObject.SetActive(true);
            _clubIcon.ShowIcon(team.GetClub());
        }
        else
        {
            _freeAgent.gameObject.SetActive(true);
            _clubIcon.gameObject.SetActive(false);
        }

        EMTeamMember member = GameManager.Instance._game.GetTeamMember(data.memberId);
        _name.text = "<link=\"ai_teammember:" + member._data.id.ToString() + "\">" + member._data.nickName + "</link>";

        _cost.text = Utility.GetMoneyWithSymbol(Convert.ToInt64(data.price), GameConst.CurrencyType(), false);

        _date.text = GameConst.CurrentTimeFormat(data.date);
    }
}
