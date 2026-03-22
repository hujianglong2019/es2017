using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class UICompetitionTeamRankItem : MonoBehaviour {

    public Text _rank;
    public UIClubIcon _teamIcon;
    public Image _nation;

    public Text _win;
    public Text _draw;
    public Text _lose;
    public Text _point;
    public Text _winRate;

    public Image _bg;
    public Color _color1;
    public Color _color2;

    public Color _upColor1;
    public Color _upColor2;
    public Color _upColor3;

    public Color _downColor1;
    public Color _downColor2;
    public Color _downColor3;

    public Color _slefColor;
    public Color _slefColorNormal;

    public void ShowRankData(int index, EMSeason.RankData rankData,CfgCompetition cpConst)
    {
        EMTeam team = GameManager.Instance._game.GetTeam(rankData.teamId);
        EMClub club = GameManager.Instance._game.GetClub(team._data.clubId);
        _rank.text = rankData.rank.ToString();
        //_teamIcon.ShowIcon(club);

        _win.text = rankData.win.ToString();
        _draw.text = rankData.lose.ToString();
        _lose.text = rankData.lose.ToString();
        _point.text = rankData.points.ToString();

        if(_winRate!=null)
        {
            float rate = 0;
            if(rankData.win + rankData.lose>0)
                rate = ((float)rankData.win) / (rankData.win + rankData.lose) * 100;
            _winRate.text = ((int)rate).ToString() + "%";
        }
        
        _teamIcon.ShowIcon(club);

        if(rankData.rank==0)
        {
            _rank.text = "1st";
        }
        else if (rankData.rank == 1)
        {
            _rank.text = "2nd";
        }
        else if (rankData.rank == 2)
        {
            _rank.text = "3rd";
        }
        else
        {
            _rank.text = (rankData.rank + 1).ToString()+"th";
        }

        if(_bg!=null)
        {
            if (index % 2 == 0)
            {
                _bg.color = _color1;
            }
            else
            {
                _bg.color = _color2;
            }
        }


        if (rankData.teamId == GameManager.Instance._game.GetPlayerTeam()._data.id)
        {
            _rank.color = _slefColor;
            _win.color = _slefColor;
            _lose.color = _slefColor;
            _point.color = _slefColor;
        }
        else
        {
            _rank.color = _slefColorNormal;
            _win.color = _slefColorNormal;
            _lose.color = _slefColorNormal;
            _point.color = _slefColorNormal;
        }

        if(cpConst!=null)
        {
            if (cpConst.relegationGame == 1)
            {
                if (cpConst.teamCount - rankData.rank <= cpConst.relegationGameTeam.Length+ cpConst.relegationTeam.Length)
                {
                    if (cpConst.teamCount - rankData.rank == 1)
                        _bg.color = _downColor1;
                    else if (cpConst.teamCount - rankData.rank == 2)
                        _bg.color = _downColor2;
                    else if (cpConst.teamCount - rankData.rank == 3)
                        _bg.color = _downColor3;
                }

            }

            if (cpConst.promotionGame == 1)
            {
                if (rankData.rank < cpConst.promotionTeam.Length + cpConst.promotionGameTeam.Length)
                {
                    if (rankData.rank == 0)
                        _bg.color = _upColor1;
                    else if (rankData.rank == 1)
                        _bg.color = _upColor2;
                    else if (rankData.rank == 2)
                        _bg.color = _upColor3;
                }
            }
        }

      
    }

}
