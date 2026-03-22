using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Collections;
using XL.Game.Language;
using TMPro;

public class UIEmailContentPreGameAnelyze : UIEmailContentItem
{
    private int NextTeamId;
    private int CompetitionId;
    private List<int> _statsData;
    public Text _nextMatch;
    public UIClubIcon _nextClub;
    public Text _keyPlayer;
    public UICompetitionKDA KDA;
    public Text _rencentPerformence;
    public List<UITeamMemberHead> _playerHeadList;
    public Text _forecast;
    public Text _plan;

    public UIScrollViewLayoutGroup _fightHistory;
    private List<EMMatch> myMatch;
 
    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);
 
        EmailData.PreGameData myData = _data.data as EmailData.PreGameData;
        CompetitionId = myData._seasonID;
        NextTeamId = myData._nextTeamID;
        _nextMatch.text = Language.Instance.GetText("STRINGS.UI.TEAM.NEXTGAME")+" " + GameManager.Instance._game.GetTeam(NextTeamId).GetName();
        if(myData._isPromotion)
            _nextMatch.text = Language.Instance.GetText("STRINGS.UI.TEAM.NEXTMATCHPROMOTION") + " " + GameManager.Instance._game.GetTeam(NextTeamId).GetName();
        if (myData._isRelegation)
            _nextMatch.text = Language.Instance.GetText("STRINGS.UI.TEAM.NEXTMATCHRELEGATION") + " " + GameManager.Instance._game.GetTeam(NextTeamId).GetName();
        _nextClub.ShowIcon(GameManager.Instance._game.GetTeam(NextTeamId).GetClub());
        //_keyPlayer.text = Language.Instance.GetText("word.keyplayer");
        string description = "";
        EMTeam nextTeam = GameManager.Instance._game.GetTeam(NextTeamId);
        EMTeamMember keyPlayer = nextTeam.GetKeyPlayer(out description);

        EMSeason _season = GameManager.Instance._game.GetSeason(CompetitionId);
        _statsData = _season.GetTeamMemberStatsRank(EMSeason.TeamMemberStatsType.kill);
        EMMatch.DMatchResultPerson person = new EMMatch.DMatchResultPerson();
        person.teamMemberId = keyPlayer._data.id;
        person.teamId = keyPlayer._data.teamId;
        for (int i = 0; i < _statsData.Count; i++)
        {
            if (_season._teamMemberStatsData[_statsData[i]].teamMemberId == keyPlayer._data.id)
            {
                person.kill = _season._teamMemberStatsData[_statsData[i]].kills/ _season._teamMemberStatsData[_statsData[i]].totalGame;
                person.dead = _season._teamMemberStatsData[_statsData[i]].deads/_season._teamMemberStatsData[_statsData[i]].totalGame;
                person.assist = _season._teamMemberStatsData[_statsData[i]].assists/_season._teamMemberStatsData[_statsData[i]].totalGame;
            }
        }
        if (person != null && person.teamMemberId != 0)
            KDA.showInfo(person);

        //_rencentPerformence.text = Language.Instance.GetText("word.recentperformence");
        myMatch = new List<EMMatch>();
        myMatch = GameManager.Instance._game.GetPlayerTeam().GetPastRecordMatch();

        _fightHistory.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnFightHistoryUpdate), myMatch.Count);
 
        //_forecast.text = Language.Instance.GetText("word.Forecaststart");
        _plan.text = Language.Instance.GetText("STRINGS.UI.EMAIL.PREGAME.GOODTACTICS");
        List<EMTeamMember> teamMembers = keyPlayer.GetTeam().GetAllTeamMember();
        for (int i = 0; i < 5; i++)
        {
            _playerHeadList[i].Show(teamMembers[i]);
        }

    }

    bool OnFightHistoryUpdate(int index, GameObject item)
    {
        if (index >= myMatch.Count)
            return false;

        item.GetComponent<UICalenderDayMatchItem>().ShowMatch(myMatch[myMatch.Count - 1 - index]);
        return true;
    }
 
}


