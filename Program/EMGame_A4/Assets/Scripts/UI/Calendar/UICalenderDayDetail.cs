using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using System.Linq;
using XL.Game.Language;

public class UICalenderDayDetail : MonoBehaviour
{
    public UICompetitionIcon _competitionIcon;
    public UIClubIcon _team1;
    public UIClubIcon _team2;
    public Text _vs;
    public Color _winColor;
    public Color _loseColor;

    public UIScrollView2 _fightHistory;

    private List<EMMatch> _historyMatches = new List<EMMatch>();

    void Awake()
    {
        _fightHistory.Init(new UIScrollView2.ItemUpdateDeleget(OnFightHistoryUpdate));
    }

    bool OnFightHistoryUpdate(bool init,int index,GameObject item)
    {
        if (init)
            return false;

        if (index >= _historyMatches.Count)
            return false;

        item.GetComponent<UICalenderDayMatchItem>().ShowMatch(_historyMatches[index]);
        return true;
    }

    public void ShowDetail(EMMatch match)
    {
        _competitionIcon.Show(match);
        _team1.ShowIcon(match.Club1);
        _team2.ShowIcon(match.Club2);

        if (match.IsEnd)
        {
            _vs.text = match.Result.scroe[0].ToString() + " - " + match.Result.scroe[1].ToString();

            if (match.Result.scroe[0] > match.Result.scroe[1])
            {
                if (match.Team1.IsPlayerTeam())
                {
                    _vs.color = _winColor;
                }
                else
                {
                    _vs.color = _loseColor;
                }
            }
            else
            {
                if (match.Team1.IsPlayerTeam())
                {
                    _vs.color = _loseColor;
                }
                else
                {
                    _vs.color = _winColor;
                }
            }
        }
        else
        {
            _vs.text = "VS";
        }

        if (match.Team1.IsPlayerTeam())
        {
            _historyMatches = match.Team1.GetPastRecordMatch(match.Team2._data.id);
        }

        if (match.Team2.IsPlayerTeam())
        {
            _historyMatches = match.Team2.GetPastRecordMatch(match.Team1._data.id);
        }

        _fightHistory.Reload(_historyMatches.Count);

    }
}
