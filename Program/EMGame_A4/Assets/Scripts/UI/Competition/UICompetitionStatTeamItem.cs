using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class UICompetitionStatTeamItem : MonoBehaviour {

    public Text _rank;
    public UIClubIcon _clubIcon;
    public Text _clubName;
    public Text _point;

    public Image _bg;

    public Color _color1;
    public Color _color2;
    
    public Color _color1th;
    public Color _color2th;
    public Color _color3th;

    public Color _slefColor;


    public void Show(int rank, EMSeason.TeamStatsType type, EMSeason.TeamStatsData statsData)
    {
        EMTeam team = GameManager.Instance._game.GetTeam(statsData.teamId);
        if(_clubName!=null)
            _clubName.text = team.GetClub()._data.name;

        _clubIcon.ShowIcon(team.GetClub());
 
        if (type == EMSeason.TeamStatsType.teamWinRating)
            _point.text = statsData.WinRating.ToString("0%");

        if(_rank != null)
        {
            if (rank == 0)
            {
                _rank.text = (rank + 1).ToString() + "st";
            }
            else if (rank == 1)
            {
                _rank.text = (rank + 1).ToString() + "nd";
            }
            else if (rank == 2)
            {
                _rank.text = (rank + 1).ToString() + "rd";
            }
            else
            {
                _rank.text = (rank + 1).ToString() + "th";
            }

        }

        if(_bg!=null)
        {
            if (rank % 2 == 0)
            {
                _bg.color = _color1;
            }
            else
            {
                _bg.color = _color2;
            }

            foreach (var playerMember in team.GetAllTeamMember())
            {
                if (GameManager.Instance._game.IsPlayerTeam(team._data.id))
                {
                    _bg.color = _slefColor;
                    break;
                }
            }
        }


        if(_color1.a != 0)
        {
            if (rank == 0)
            {
                _point.color = _color1th;
            }
            else if (rank == 1)
            {
                _point.color = _color2th;
            }
            else if (rank == 2)
            {
                _point.color = _color3th;
            }
            else
            {
                _point.color = Color.white;
            }
        }

    }
}
