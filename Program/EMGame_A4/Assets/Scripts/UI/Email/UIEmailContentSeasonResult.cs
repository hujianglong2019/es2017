using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using XL.Game.Language;
using TMPro;

public class UIEmailContentSeasonResult : UIEmailContentItem
{
    protected EmailData.SeasonResult _seasonData;
    private EMSeason _season;
    private List<int> _statsData;
    public UICompetitionIcon _leagueIcon;
    public GameObject[] _promotedTeam;
    public GameObject[] _relegatedTeam;
    public GameObject[] _seasonStars;
    public Text _seasonReprot;
    public Text _bestOf5;
    public Text _title;
    public List<UITeamMemberHead> _playerHeadList;
    public TextMeshProUGUI _competitionDetail;
    public GameObject _promotionEmpty, _relegationEmpty;


    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);
 
        _seasonData = _data.data as EmailData.SeasonResult;
        _season = GameManager.Instance._game.GetSeason(_seasonData._seasonId);
        _title.text = string.Format(Language.Instance.GetText(_data.content), Language.Instance.GetText(_season.GetCompetitionConst().name)) ;
        _leagueIcon.Show(_season.GetCompetition());
        int m = 0;
        foreach (var item in _seasonData._promotionRank)
        {
            _promotedTeam[m].gameObject.SetActive(true);
            _promotedTeam[m].transform.Find("clubicon").GetComponent<UIClubIcon>().ShowIcon(GameManager.Instance._game.GetTeam(item.Key).GetClub());
            _promotedTeam[m].transform.Find("Rank").GetComponent<Text>().text = EMUtility.GetRankStr(item.Value);
            m++;
        }
        if (_seasonData._promotionRank.Count == 0)
            _promotionEmpty.SetActive(true);
        else
            _promotionEmpty.SetActive(false);

        int n = 0;
        foreach (var item in _seasonData._relegationRank)
        {
            _relegatedTeam[n].gameObject.SetActive(true);
            _relegatedTeam[n].transform.Find("clubicon").GetComponent<UIClubIcon>().ShowIcon(GameManager.Instance._game.GetTeam(item.Key).GetClub());
            _relegatedTeam[n].transform.Find("Rank").GetComponent<Text>().text = EMUtility.GetRankStr(item.Value);
            n++;
        }
        if (_seasonData._relegationRank.Count == 0)
            _relegationEmpty.SetActive(true);
        else
            _relegationEmpty.SetActive(false);

        _statsData = _season.GetTeamMemberStatsRank(EMSeason.TeamMemberStatsType.kill);
        _seasonStars[0].transform.Find("Name").GetComponent<Text>().text = GameManager.Instance._game.GetTeamMember(_season._teamMemberStatsData[_statsData[0]].teamMemberId)._data.name;
        string s = Language.Instance.GetText("STRINGS.UI.EMAIL.LEAGUE.PERMATCH");
        s = string.Format(s, (_season._teamMemberStatsData[_statsData[0]].kills / _season._teamMemberStatsData[_statsData[0]].totalGame).ToString("0.0") + " Kills");
        _seasonStars[0].transform.Find("points").GetComponent<Text>().text = s;
        _seasonStars[0].transform.Find("Head").GetComponent<UITeamMemberHead>().Show(GameManager.Instance._game.GetTeamMember(_season._teamMemberStatsData[_statsData[0]].teamMemberId));

        _statsData = _season.GetTeamMemberStatsRank(EMSeason.TeamMemberStatsType.assist);
        _seasonStars[1].transform.Find("Name").GetComponent<Text>().text = GameManager.Instance._game.GetTeamMember(_season._teamMemberStatsData[_statsData[0]].teamMemberId)._data.name;
        string str = Language.Instance.GetText("STRINGS.UI.EMAIL.LEAGUE.PERMATCH");
        str = string.Format(str, (_season._teamMemberStatsData[_statsData[0]].assists / _season._teamMemberStatsData[_statsData[0]].totalGame).ToString("0.0") + " Assists");
        _seasonStars[1].transform.Find("points").GetComponent<Text>().text = str;
        _seasonStars[1].transform.Find("Head").GetComponent<UITeamMemberHead>().Show(GameManager.Instance._game.GetTeamMember(_season._teamMemberStatsData[_statsData[0]].teamMemberId));

        ////////////////////////////////////////////////计算比赛场次，胜利场次
        int myMatchCount = 0;
        int myWinCount = 0;
        for (int i = 0; i < _season._matches.Count; i++)
        {
            if (_season._matches[i].Team1.IsPlayerTeam() || _season._matches[i].Team2.IsPlayerTeam())
            {
                myMatchCount++;
                if (_season._matches[i].Team1.IsPlayerTeam())
                {
                    if (_season._matches[i].Result.scroe[0] > _season._matches[i].Result.scroe[1])
                        myWinCount++;
                }
                else
                {
                    if (_season._matches[i].Result.scroe[0] < _season._matches[i].Result.scroe[1])
                        myWinCount++;
                }
            }
        }

        Dictionary<EMSeason.TeamMemberStatsData,float> list = new Dictionary<EMSeason.TeamMemberStatsData,float>();
        for (int i = 0; i < _statsData.Count; i++)
        {
            list.Add(_season._teamMemberStatsData[_statsData[i]],CalculateKDA(_season._teamMemberStatsData[_statsData[i]]));
        }
        var disSort = from objDic in list orderby objDic.Value descending select objDic;
        int j = 0;
        string _mvpName = "";
        float _mvpKDA = 0;
        int _mvpMatchCount = 0;
        foreach (KeyValuePair<EMSeason.TeamMemberStatsData, float> kvp in disSort)
        {
            if (j < 5)
            {
                if (j == 0)
                {
                    _mvpName = GameManager.Instance._game.GetTeamMember(kvp.Key.teamMemberId)._data.nickName;
                    _mvpKDA = kvp.Value;
                    _mvpMatchCount = kvp.Key.totalGame;
                }
                _playerHeadList[j].Show(GameManager.Instance._game.GetTeamMember(kvp.Key.teamMemberId));
                j++;
            }
        }
        _bestOf5.text = Language.Instance.GetText("STRINGS.UI.EMAIL.LEAGUE.BESTFIVE");
        _competitionDetail.text = "<link=\"league:" + _season.EMSeasonId.ToString() + "\">" + Language.Instance.GetText("STRINGS.UI.EMAIL.LEAGUE.LEAGUEDETAIL") + "</link>";



        string c = Language.Instance.GetText("STRINGS.UI.EMAIL.LEAGUE.LEAGUEOVER");
        c = string.Format(c,myMatchCount,myWinCount,_mvpName,_mvpKDA,myMatchCount);
        _seasonReprot.text =  c;

        _baseContent._sender.Show(_data.GetTitle(), Language.Instance.GetText(_season.GetCompetitionConst().name), UICompetitionIcon.GetLogSprite(_season.GetCompetitionConst().icon));
    
    }

    float CalculateKDA(EMSeason.TeamMemberStatsData person)
    {
        float KDA = 0;
        if (person.deads == 0)
            KDA = (person.kills + 0.3f * person.assists) / 1;
        else
            KDA = (person.kills + 0.3f * person.assists) / person.deads;
        return KDA;
    }
}
