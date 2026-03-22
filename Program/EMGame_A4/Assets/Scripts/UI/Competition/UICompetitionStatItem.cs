using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class UICompetitionStatItem : MonoBehaviour {

    public Text _rank;
    public UIClubIcon _clubIcon;
    public UITeamMemberHead _head;
    public Text _name;
    public Text _point;

    public Image _bg;

    public Color _color1;
    public Color _color2;
    
    public Color _color1th;
    public Color _color2th;
    public Color _color3th;

    public Color _slefColor;


    public void Show(int rank, EMSeason.TeamMemberStatsType type, EMSeason.TeamMemberStatsData statsData)
    {
        EMTeamMember m = GameManager.Instance._game.GetTeamMember(statsData.teamMemberId);
        _head.Show(m);

        if(_clubIcon!=null)
        {
            if (null == m.GetClub()) //被开掉或者退役
            {
                _clubIcon.gameObject.SetActive(false);
            }
            else
            {
                _clubIcon.ShowIcon(m.GetClub());
                _clubIcon.gameObject.SetActive(true);
            }
        }

        if(_name!=null)
            _name.text = m._data.nickName;

        if (type == EMSeason.TeamMemberStatsType.kill)
            _point.text = statsData.kills.ToString();
        else if (type == EMSeason.TeamMemberStatsType.assist)
            _point.text = statsData.assists.ToString();
        else if (type == EMSeason.TeamMemberStatsType.rating)
            _point.text = statsData.rating.ToString("0.00");
        else if (type == EMSeason.TeamMemberStatsType.dead)
            _point.text = statsData.deads.ToString();

        EMTeam team = GameManager.Instance._game.GetPlayerTeam();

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
                if (playerMember._data.id == m._data.id)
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
