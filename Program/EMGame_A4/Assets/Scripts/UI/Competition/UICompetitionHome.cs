using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UICompetitionHome : MonoBehaviour
{
    private EMSeason _season;
    protected List<EMSeason.RankData> _teamRankData;

    public UICompetitionIcon _cpIcon;
    public Text _cpDate;

    public UIScrollView2 _teamRankView;

    public Text _round;
    public int _currentRound;
    public Button _nextRound;
    public Button _lastRound;
    public UIScrollView2 _matches;
    protected List<EMMatch> _matchesData;

    public UICompetitionStat[] _stats;

    void Awake()
    {
        _nextRound.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, NextRound);
        _lastRound.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, LastRound);
    }

    public void Show(EMSeason season)
    {
        _season = season;

        _cpIcon.Show(_season.GetCompetition());
        _cpDate.ShowText(_season.Season + "  " + _season.StartEndDate);

        //联赛排名
        _teamRankData = _season._rankData;
        _teamRankView.Init(new UIScrollView2.ItemUpdateDeleget(this.OnTeamRankItem));
        _teamRankView.Reload(_teamRankData.Count);

        //比赛
        _matchesData = _season.GetCurrentRoundMatchs();
        _matches.Init(new UIScrollView2.ItemUpdateDeleget(this.OnMatchesItem));
        _matches.Reload(_matchesData.Count);
        _currentRound = _season.CurrentRound;

        string round = Language.Instance.GetText("STRINGS.UI.LEAGUE_DETAIL.ROUND_0D");
        string roundtext = string.Format(round, _currentRound + 1);
        _round.text = roundtext;

        //统计
        foreach (var s in _stats)
        {
            s.Show(_season);
        }

    }

    bool OnTeamRankItem(bool init, int index, GameObject item)
    {
        if (_teamRankData == null || index >= _teamRankData.Count)
            return false;

        EMSeason.RankData rankData = _teamRankData[index];
        UICompetitionTeamRankItem rankItem = item.GetComponent<UICompetitionTeamRankItem>();
        rankItem.ShowRankData(index,rankData, _season.GetCompetitionConst());

        return true;
    }

    bool OnMatchesItem(bool init, int index, GameObject item)
    {
        if (_matchesData == null || index >= _matchesData.Count)
            return false;

        EMMatch data = _matchesData[index];
        UICompetitionScheduleItem schedule = item.GetComponent<UICompetitionScheduleItem>();
        schedule.ShowMatch(_season, data);

        return true;
    }

    void NextRound()
    {
        if (_currentRound >= _season._regularRoundDayOfYear.Count - 1) return;

        _matchesData = _season.GetMatchs(CompetitionPhase.Regular, _currentRound+1);
        if(_matchesData.Count  > 0)
        {
            _currentRound++;
            _matches.Reload(_matchesData.Count);
        }

        string round = Language.Instance.GetText("STRINGS.UI.LEAGUE_DETAIL.ROUND_0D");
        string roundtext = string.Format(round, _currentRound + 1);
        _round.text = roundtext;


        _teamRankData = _season._rankData;
        _teamRankView.Reload(_teamRankData.Count);

    }

    void LastRound()
    {
        if (_currentRound <= 0) return;

        _matchesData = _season.GetMatchs(CompetitionPhase.Regular, _currentRound - 1);
        if (_matchesData.Count > 0)
        {
            _currentRound--;
            _matches.Reload(_matchesData.Count);
        }

        string round = Language.Instance.GetText("STRINGS.UI.LEAGUE_DETAIL.ROUND_0D");
        string roundtext = string.Format(round, _currentRound + 1);
        _round.text = roundtext;
    }
}
