using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Linq;
using XL.Game.Language;

public class UICompetitionScheduleItem : MonoBehaviour {

    public Text _matchCompetitionName;
    public Text _matchCompetitionPhase;
    public Text _matchCompetitionRound;

    public UIClubIcon _team1Icon;
    public UIClubIcon _team2Icon;
    public Text _team1Rank;
    public Text _team2Rank;

    public Text _team1Name;
    public Text _team2Name;
    public Text _cp1Name;
    public Text _cp2Name;

    public Text _matchCount;
    public Text _vs;
    public Text _score;
    public Text _dateTime;
    public Text _dateHour;
    public Text _holdType;

    public UICupIcon _cupIcon;
    public Text[] _cupScore;

    public Image _bg;
    public Color _slefColor;
    public Color _normalColor;

    public Color[] _rankColor;

    public void ShowTeam(EMClub team1, EMClub team2)
    {
        if (null != _team1Icon && team1!=null)
            _team1Icon.ShowIcon(team1);
        if (null != _team2Icon && team2 != null)
            _team2Icon.ShowIcon(team2);

        if (null != _team1Name && team1 != null)
            _team1Name.text = team1._data.name;
        if (null != _team2Name && team2 != null)
            _team2Name.text = team2._data.name;
    }

    public void ShowMatch(EMSeason competitionData, EMMatch match)
    {
        ShowBaseInfo(match);

        if (null != _cupIcon)
            _cupIcon.gameObject.SetActive(false);

        if(null != _cupScore)
        {
            foreach (var item in _cupScore)
            {
                item.text = "";
            }
        }

        if (match._isCup)
            ShowCup(match);
        else if (match.IsFriendMatch)
            ShowFriendly(match);

        if (!match.IsFriendMatch && match._phase == CompetitionPhase.Regular)
            ShowRegular(competitionData, match);

        if (!match.IsFriendMatch && match._phase == CompetitionPhase.Relegation)
            ShowRelegation(competitionData,match);
    }

    void ShowBaseInfo(EMMatch match)
    {
        if (_score != null)
        {
            if (match.Result!=null)
            {
                _score.text = match.Result.scroe[0] + " : " + match.Result.scroe[1];
            }
            else
            {
                _score.text = "0 : 0";
            }
        }

        if (_matchCount != null)
        {
            string text = Language.Instance.GetText("STRINGS.UI.PREGAME.COMMON.GAMECOUNT");
            if(match.Result==null)
            {
                text = string.Format(text, "1/" + ((int)match._gameSystem).ToString());
            }
            else
            {
                text = string.Format(text, (match.Result.history.Count + 1).ToString() + "/" + ((int)match._gameSystem).ToString());
            }

            _matchCount.text = text;
        }

        if (_vs != null && match.IsFriendMatch)
        {
            _vs.text = "VS";
        }

        if (_dateTime != null)
        {
            _dateTime.text = GameConst.CurrentTimeFormat(match._date);
        }

        if (_dateHour != null)
        {
            if (match._date.Hour < 12)
                _dateHour.text = "AM " + match._date.Hour.ToString() + ":00";
            else _dateHour.text = "PM " + (match._date.Hour - 12).ToString() + ":00";
        }

        if (_holdType != null)
        {
            _holdType.text = match.holdTypeText;
        }
    }

    void ShowCup(EMMatch match)
    {
        if (_team1Name != null)
            _team1Name.text = match.Team1.GetName();

        if (_team1Name != null)
            _team2Name.text = match.Team2.GetName();

        if (_team1Icon != null)
            _team1Icon.ShowIcon(match.Club1);

        if (_team2Icon != null)
            _team2Icon.ShowIcon(match.Club2);

        if (_team1Rank != null)
        {
            _team1Rank.text = "";
        }

        if (_team2Rank != null)
        {
            _team2Rank.text = "";
        }

        if (_matchCompetitionName != null)
        {
            _matchCompetitionName.ShowText("");
        }

        if (_matchCompetitionPhase != null)
        {
            _matchCompetitionPhase.text = "";
        }

        if (_matchCompetitionRound != null)
        {
            _matchCompetitionRound.text = "";
        }

        if(null != _cupIcon)
        {
            _cupIcon.Show(match._cupID);
        }

        if(null != _cupScore && _cupScore.Length == 2)
        {
            if(null == match.Result)
            {
                _cupScore[0].text = "0";
                _cupScore[1].text = "0";
            }
            else
            {
                _cupScore[0].text = match.Result.scroe[0].ToString();
                _cupScore[1].text = match.Result.scroe[1].ToString();
            }
        }
    }

    void ShowFriendly(EMMatch match)
    {

        if (_team1Name != null)
            _team1Name.text = match.Team1.GetName();

        if (_team1Name != null)
            _team2Name.text = match.Team2.GetName();

        if (_team1Icon != null)
            _team1Icon.ShowIcon(match.Club1);

        if (_team2Icon != null)
            _team2Icon.ShowIcon(match.Club2);

        if (_team1Rank != null)
        {
            _team1Rank.text = "";
        }

        if (_team2Rank != null)
        {
            _team2Rank.text = "";
        }

        if (_matchCompetitionName != null)
        {
            _matchCompetitionName.ShowText("STRINGS.UI.PREGAME.COMMON.FRIENDLYMATCH");
        }

        if (_matchCompetitionPhase != null)
        {
            _matchCompetitionPhase.text = "";
        }

        if (_matchCompetitionRound != null)
        {
            _matchCompetitionRound.text = "";
        }
    }

    void ShowRegular(EMSeason season,EMMatch match)
    {
        if (_cp1Name != null && _cp2Name != null)
        {
            _cp1Name.gameObject.SetActive(false);
            _cp2Name.gameObject.SetActive(false);
        }
           
        if (_team1Name != null)
            _team1Name.text = match.Team1.GetName();

        if (_team2Name != null)
            _team2Name.text = match.Team2.GetName();

        if (_team1Icon != null)
            _team1Icon.ShowIcon(match.Club1);

        if (_team2Icon != null)
            _team2Icon.ShowIcon(match.Club2);

        if (_bg != null)
        {
            if (GameManager.Instance._game.IsPlayerMatch(match))
            {
                _bg.color = _slefColor;
            }
            else _bg.color = _normalColor;
        }

        if (season == null)
        {
            season = GameManager.Instance._game.GetSeason(match._seasonId);
        }

        if (_team1Rank != null)
        {
           EMSeason.RankData rankData =  season.GetTeamRankData(match.Team1Id);
           _team1Rank.text = EMUtility.GetRankStr(rankData.rank);

            if (rankData.rank < 3)
            {
                _team1Rank.color = _rankColor[rankData.rank];
            }
 
        }

        if (_team2Rank != null)
        {
            EMSeason.RankData rankData = season.GetTeamRankData(match.Team2Id);
            _team2Rank.text = EMUtility.GetRankStr(rankData.rank);

            if (rankData.rank < 3)
            {
                _team2Rank.color = _rankColor[rankData.rank];
            }
        }

        if (_matchCompetitionName != null)
        {
            _matchCompetitionName.ShowText(season.GetCompetitionConst().name);
        }

        if (_matchCompetitionPhase != null)
        {
            _matchCompetitionPhase.text = match.phaseText;
        }

        if (_matchCompetitionRound != null)
        {
            _matchCompetitionRound.text = match.roundText;
        }
    }

    void ShowRelegation(EMSeason season, EMMatch match)
    {

        if (_cp1Name != null && _cp2Name != null)
        {
            if (match._phase != CompetitionPhase.Relegation)
            {
                _cp1Name.gameObject.SetActive(false);
                _cp2Name.gameObject.SetActive(false);
                return;
            }

            _cp1Name.gameObject.SetActive(true);
            _cp2Name.gameObject.SetActive(true);
        }


        EMSeason cpData = GameManager.Instance._game.GetSeason(match._seasonId);

        EMSeason lowCpData;
        EMSeason highCpData;

        if (season == null)
        {
            season = GameManager.Instance._game.GetSeason(match._seasonId);
        }

        if (cpData.EMSeasonId == season.EMSeasonId)
        {
            lowCpData = season.GetLowLevelCompetitionSeason();
            highCpData = season;
        }
        else
        {
            lowCpData = season;
            highCpData = cpData;
        }


        //保级赛显示
        EMSeason t1;
        if (match.Team1.GetCurrentLeagueRank() > highCpData._teams.Count / 2)
        {
            t1 = highCpData;
        }
        else
        {
            t1 = lowCpData;
        }


        if(_team1Name!=null)
            _team1Name.ShowText("");

        if(_cp1Name!=null)
            _cp1Name.ShowText(t1.GetCompetitionConst().name);

        if(_team1Rank!=null)
            _team1Rank.text = EMUtility.GetRankStr(match.Team1.GetCurrentLeagueRank());

        if (_team1Icon != null)
        {
            _team1Icon.ShowCompetitionLogo();
            if(null == _team1Icon._logo.sprite)
            {
                _team1Icon._logo.sprite = ResourceManager.FindSprite("UI/common", "question"); //没有队标的显示问号
            }
        }

        if (t1.IsRegularEnd())
        {
            EMTeam team = GameManager.Instance._game.GetTeam(match.Team1Id);//GameManager.Instance._game.GetTeam(t1._rankData[match._team1IdIndex].teamId);
            if (_team1Name != null)
                _team1Name.ShowText(team.GetName());
            if (_team1Icon != null)
                _team1Icon.ShowIcon(team.GetClub());
        }

        EMSeason t2;
        if (match.Team2.GetCurrentLeagueRank() > highCpData._teams.Count / 2)
        {
            t2 = highCpData;
        }
        else
        {
            t2 = lowCpData;
        }

        if (_team2Icon != null)
        {
            _team2Icon.ShowCompetitionLogo();
            if (null == _team2Icon._logo.sprite)
            {
                _team2Icon._logo.sprite = ResourceManager.FindSprite("UI/common", "question"); //没有队标的显示问号
            }
        }

        if(_team2Name!=null)
            _team2Name.ShowText("");
        if(_cp2Name!=null)
            _cp2Name.ShowText(t2.GetCompetitionConst().name);
        if(_team2Rank!=null)
            _team2Rank.text = EMUtility.GetRankStr(match.Team2.GetCurrentLeagueRank());
        if (t2.IsRegularEnd())
        {
            EMTeam team = GameManager.Instance._game.GetTeam(match.Team2Id);//GameManager.Instance._game.GetTeam(t2._rankData[match._team2IdIndex].teamId);
            if (_team2Name != null)
                _team2Name.ShowText(team.GetName());
            if (_team2Icon != null)
                _team2Icon.ShowIcon(team.GetClub());
        }

        if (_matchCompetitionName != null)
        {
            _matchCompetitionName.ShowText(season.GetCompetitionConst().name);
        }

        if (_matchCompetitionPhase != null)
        {
            _matchCompetitionPhase.text = match.phaseText;
        }

        if (_matchCompetitionRound != null)
        {
            _matchCompetitionRound.text = match.roundText;
        }
    }

}
