using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class UICompetitionPastWinnerItem : MonoBehaviour {

    public Text _season;
    public UIClubIcon _teamIcon;
    public Text _teamName;
    
    public Image _bg;
    public Color _color1;
    public Color _color2;

    public Color _slefColor;
    public Color _slefColorNormal;

    public void Show(int index,UICompetitionAbout.PastWinner pastWinner)
    {
        EMTeam team = GameManager.Instance._game.GetTeam(pastWinner.teamId);
        EMClub club = GameManager.Instance._game.GetClub(team._data.clubId);
 
        _teamName.text = team.GetName();
        _teamIcon.ShowIcon(club._data.figure);
        _season.text = pastWinner.date;

        if (index % 2 == 0)
        {
            _bg.color = _color1;
        }
        else
        {
            _bg.color = _color2;
        }

        if (pastWinner.teamId == GameManager.Instance._game.GetPlayerTeam()._data.id)
        {
            _teamName.color = _slefColor;
            _season.color = _slefColor;
        }
        else
        {
            _teamName.color = _slefColorNormal;
            _season.color = _slefColorNormal;
        }
         
    }

}
