using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Collections;
using XL.Game.Language;
using TMPro;


public class UIEmailContentThisRoundResult : UIEmailContentItem
{
    protected EmailData.RoundResult _roundData;
    private EMSeason _season;
    protected List<EMSeason.RankData> _teamRankData;
    protected List<EMMatch> _matchesData;

    public UICompetitionIcon _cpIcon;
    public UIScrollViewLayoutGroup _teamRankView;
    public UIScrollViewLayoutGroup _matches;
    public Text _dialog;
    public Text _round;
    private int _currentRound;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);

            _roundData = _data.data as EmailData.RoundResult;
            _season = GameManager.Instance._game.GetSeason(_roundData._seasonId);
            Show(_season);

            string s = Language.Instance.GetText("STRINGS.UI.EMAIL.ROUNDRESULT.LEAGUEROUNDFRONT");
            s = string.Format(s,_currentRound);
            
            for (int i = 0; i < _matchesData.Count; i++)
            {
                string p = "";
                //if (_matchesData[i].Result.winType == EMMatch.WinType.winBig)
                {
                    //if (_matchesData[i].Result.scroe[0] > _matchesData[i].Result.scroe[1])
                    {
                        p = Language.Instance.GetText(LuaManager.Instance.GetwinBigDesc(_matchesData[i], _matchesData[i].Result.winType));
                        p = string.Format(p, _matchesData[i].Team1.GetName(), _matchesData[i].Team2.GetName(), _matchesData[i].Result.scroe[0], _matchesData[i].Result.scroe[1]);
                    }
                    //else
                    //{
                    //    p = Language.Instance.GetText(LuaManager.Instance.GetwinBigDesc(_matchesData[i]));
                    //    p = string.Format(p, _matchesData[i].Team2.GetName(), _matchesData[i].Team1.GetName(),_matchesData[i].Result.scroe[0], _matchesData[i].Result.scroe[1]);
                    //}
                    s += "\n"+ Utility.FormatDateTime(_matchesData[i]._date) + " " + p;
                }
            }
            //int streak = _roundData._strakaNum;
            //if (streak >= 2)
            //{
            //    string y = "";
            //    if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.MOBA)
            //    {
            //        y = Language.Instance.GetText("email.mobamatchkeepwon{0:S}{1:D}");
            //        y = string.Format(y, GameManager.Instance._game.GetPlayerTeam().GetName(), streak);
            //    }
            //    else
            //    {
            //        y = Language.Instance.GetText("email.fpsmatchkeepwon{0:S}{1:D}");
            //        y = string.Format(y, GameManager.Instance._game.GetPlayerTeam().GetName(), streak);
            //    }
            //    s += "\n" + Utility.FormatDateTime(_roundData._dateTime) + " " + y;
            //}
            _dialog.text = s;
             _baseContent._sender.Show(_data.GetTitle(), Language.Instance.GetText(_season.GetCompetitionConst().name), UICompetitionIcon.GetLogSprite(_season.GetCompetitionConst().icon));
 
    }

    //void Update()
    //{
    //    if (_dialog.transform.parent.GetComponent<RectTransform>().sizeDelta.y != _dialog.transform.GetComponent<RectTransform>().sizeDelta.y)
    //        _dialog.transform.parent.GetComponent<RectTransform>().sizeDelta = new Vector2(_dialog.transform.parent.transform.GetComponent<RectTransform>().sizeDelta.x, _dialog.transform.GetComponent<RectTransform>().sizeDelta.y);
    //}

    public void Show(EMSeason season)
    {
        _season = season;
        
        _cpIcon.Show(_season.GetCompetition());

        //联赛排名
        _teamRankData = _roundData._rankData;
        _teamRankView.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(this.OnTeamRankItem), _teamRankData.Count);

        //比赛
        _matchesData = _season.GetMatchs(CompetitionPhase.Regular, _roundData._round);
        _matches.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(this.OnMatchesItem), _matchesData.Count);
 

        _currentRound = _roundData ._round+ 1;
        string round = Language.Instance.GetText("STRINGS.UI.EMAIL.ROUNDRESULT.ROUND");
        string roundtext = string.Format(round, _currentRound);
        _round.text = roundtext;
    }

    bool OnTeamRankItem(int index, GameObject item)
    {
        if (_teamRankData == null || index >= _teamRankData.Count)
            return false;

        EMSeason.RankData rankData = _teamRankData[index];
        UICompetitionTeamRankItem rankItem = item.GetComponent<UICompetitionTeamRankItem>();
        rankItem.ShowRankData(index, rankData, _season.GetCompetitionConst());

        return true;
    }

    bool OnMatchesItem( int index, GameObject item)
    {
        if (_matchesData == null || index >= _matchesData.Count)
            return false;

        EMMatch data = _matchesData[index];
        UICompetitionScheduleItem schedule = item.GetComponent<UICompetitionScheduleItem>();
        schedule.ShowMatch(_season, data);

        return true;
    }
}
