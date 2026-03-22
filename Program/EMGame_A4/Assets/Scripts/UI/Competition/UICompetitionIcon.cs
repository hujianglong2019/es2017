using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using TMPro;
using XL.Game.Language;

public class UICompetitionIcon : MonoBehaviour {

    public Image _logo;
    public TMPro.TextMeshProUGUI _textMeshName;
    public TMPro.TextMeshProUGUI _textMeshNameShort;

    public Text _textName;
    public Text _textNameShort;

    public Text _phase;
    public Text _teamCount;
    public Text _bonus;
    public Text _championshipBonus;
    public Text _time;
    public Text _desc;

    public static Sprite GetLogSprite(string icon)
    {
        Sprite sp = ResourceManager.GetCompetitionIcon(icon);
        return sp;
    }

    public void Show(int competitionID)
    {
        CfgCompetition com = LuaManager.Instance._cfgEMSeason[competitionID];

        if (_logo != null)
        {
            _logo.sprite = GetLogSprite(com.icon);
        }

        if (_textMeshName != null)
        {
            _textMeshName.text = Language.Instance.GetText(com.name);
        }

        if (_textMeshNameShort != null)
        {
            _textMeshNameShort.text = com.abbreviation;
        }

        if (_textName != null)
        {
            _textName.text = Language.Instance.GetText(com.name);
        }

        if (_textNameShort != null)
        {
            _textNameShort.text = com.abbreviation;
        }

        if (null != _teamCount)
        {
            _teamCount.text = com.teamCount.ToString();
        }

        if (null != _bonus)
        {
            _bonus.text = Utility.GetMoneyWithSymbol((long)com.bonus, GameConst.CurrencyType(),false);
        }

        if(null != _championshipBonus)
        {
            _championshipBonus.text = Utility.GetMoneyWithSymbol((int)(com.bonus * com.bonusRate[0]), GameConst.CurrencyType(), false);
        }

        if(null != _time)
        {
            int year = GameManager.Instance._game.CurrentDate.Year;
            _time.text = year + " , S1     " + GameConst.CurrentTimeFormat((new DateTime(year, 1, 1)).AddDays(com.startDay[0] - 1)) + " - " +
                GameConst.CurrentTimeFormat((new DateTime(year, 1, 1)).AddDays(com.endDay[0] - 1));
        }

        if(null != _desc)
        {
            _desc.ShowText(com.descriptionRule);
        }
    }

    public void Show(EMCompetition cp)
    {
        if(_logo != null)
        {
            _logo.sprite = GetLogSprite(cp.Const.icon);
        }
       
        if (_textMeshName != null)
        {
            _textMeshName.text = "<link=\"league:" + cp.GetCurrentSeason().EMSeasonId.ToString() + "\">" + Language.Instance.GetText(cp.Const.name) + "</link>";
        }

        if (_textMeshNameShort != null)
        {
            _textMeshNameShort.text = "<link=\"league:" + cp.GetCurrentSeason().EMSeasonId.ToString() + "\">" + cp.Const.abbreviation + "</link>";
        }

        if (_textName != null)
        {
            _textName.text = Language.Instance.GetText(cp.Const.name);
        }

        if (_textNameShort != null)
        {
            _textNameShort.text = cp.Const.abbreviation;
        }

        if (null != _teamCount)
        {
            _teamCount.text = cp.Const.teamCount.ToString();
        }

        if(null != _bonus)
        {
            _bonus.text = cp.Const.bonus.ToString();
        }
    }

    public void Show(DCompetition cp)
    {
        if (_logo != null)
        {
            CfgCompetition Const = GameManager.Instance._game.GetCompetition(cp.competitionId).Const;
            _logo.sprite = GetLogSprite(Const.icon);
        }
    }

    public void Show(EMMatch match)
    {
        _logo.enabled = true;

        if (_phase != null)
            _phase.text = "";

        if (match.IsFriendMatch)
        {
            _logo.enabled = false;

            if (_textMeshName!=null)
            {
                _textMeshName.text = Language.Instance.GetText("STRINGS.UI.CALENDAR.FRIENDLYMATCH");
            }

            if (_textMeshNameShort != null)
            {
                _textMeshNameShort.text = Language.Instance.GetText("STRINGS.UI.CALENDAR.FRIENDLYMATCH");
            }
        }
        else
        {
            EMCompetition cp = GameManager.Instance._game.GetCompetition(match.CompetitionId);
            Show(cp);

            if (_phase != null)
            {
                _phase.text = match.phaseText + " " + match.roundText;
            }
        }
        

    }

}
