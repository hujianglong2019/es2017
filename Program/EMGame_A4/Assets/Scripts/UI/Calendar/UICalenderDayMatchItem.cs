using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using System.Linq;
using XL.Game.Language;

public class UICalenderDayMatchItem : MonoBehaviour
{
    public Text _team1;
    public Text _team2;
    public Text _vs;
    public Color _winColor;
    public Color _loseColor;

    public UICompetitionIcon _competitionIcon;

    public void ShowMatch(EMMatch match)
    {
        _competitionIcon.Show(match);

        _team1.text = match.Team1.GetName();
        _team2.text = match.Team2.GetName();

        if (match.IsEnd)
        {
            _vs.text = match.Result.scroe[0].ToString() + " - " + match.Result.scroe[1].ToString();

            if(match.Result.scroe[0]> match.Result.scroe[1])
            {
                if(match.Team1.IsPlayerTeam())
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
    }
}
