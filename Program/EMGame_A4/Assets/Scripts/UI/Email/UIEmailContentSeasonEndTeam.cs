using UnityEngine;
using System;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentSeasonEndTeam : UIEmailContentItem
{
    protected EmailData.SeasonEndTeamData _myData;
   
    private EMSeason _season;
    public Text _Dialog;

    public Image[] _cupIcon;
    public UIClubIcon[] _clubIcon;
    public Text[] _rankPrize;

    public Text _prizeTitle, _leagueText, _leaguePrize;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);

        _myData = _data.data as EmailData.SeasonEndTeamData;
        _season = GameManager.Instance._game.GetSeason(_myData._seasonID);
        for (int i = 0; i < _myData._teamRank.Length; i++)
        {
            _clubIcon[i].ShowIcon(GameManager.Instance._game.GetTeam(_myData._teamRank[i]).GetClub());
            _cupIcon[i].sprite = ResourceManager.FindSprite("UI/common",(GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level-1).ToString()+"-cup"+(3-i).ToString());

            long value = (long)LuaManager.Instance.GetRankBounes(_season._competitionId, i);
            _rankPrize[i].text = Utility.GetMoneyWithSymbol(value, GameConst.CurrencyType(), false);
        }
        string s = Language.Instance.GetText("STRINGS.UI.EMAIL.LEAGUE.SEASONRESULT");
        s = string.Format(s,EMUtility.GetRankStr(_myData._rank));
        if (_myData._promotion)
            s += Language.Instance.GetText("STRINGS.UI.EMAIL.LEAGUE.PROMOTIONSUCCESS");
        else
        {
            if (_myData._rank <= 2)
            {
                if (_myData._rank == 0)
                    s += Language.Instance.GetText("STRINGS.UI.EMAIL.LEAGUE.SUPERFIRST");
                else if(_season.GetCompetitionConst().level < 4)
                    s += Language.Instance.GetText("STRINGS.UI.EMAIL.LEAGUE.PROMOTIONFAILED");
            }

        }
        if (_myData._relegation)
            s += Language.Instance.GetText("STRINGS.UI.EMAIL.LEAGUE.DEMOTED");
        else
        {
            if (_myData._rank >= _season._teams.Count - 3)
            {
                if (_myData._rank == _season._teams.Count - 1)
                    s += Language.Instance.GetText("STRINGS.UI.EMAIL.LEAGUE.LOSERLAST");
                else
                    s += Language.Instance.GetText("STRINGS.UI.EMAIL.LEAGUE.KEEPRELEGATION");

            }
        }
        float sl = (float)_myData._winGame / _myData._totleGame;
        s += string.Format(Language.Instance.GetText("STRINGS.UI.EMAIL.LEAGUE.HOWMANYWIN"), _myData._totleGame, _myData._winGame, (sl*100).ToString("0.0")+"%");
        _Dialog.text = s;


        _prizeTitle.text = Language.Instance.GetText("STRINGS.UI.EMAIL.LEAGUE.PRIZE");
        long prize = (long)LuaManager.Instance.GetRankBounes(_season._competitionId, _myData._rank);
        _leaguePrize.text = Utility.GetMoneyWithSymbol(prize, GameConst.CurrencyType(), false);
        _leagueText.text = Language.Instance.GetText("STRINGS.UI.EMAIL.LEAGUE.TOURNEMENTBONUS");

    }

    public override void OnClickConfirm()
    {
        base.OnClickConfirm();
        GameManager.Instance._game._finance.Income(GameManager.Instance._game.CurrentDate, "STRINGS.UI.EMAIL.LEAGUE.TOURNEMENTBONUS", Convert.ToInt64(LuaManager.Instance.GetRankBounes(_season._competitionId, _myData._rank)), TransactionItem.IncomeType.TournamentBonus);
    }
}
