using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using XL.Game.Language;

public class UITeamRankItem : MonoBehaviour
{
    public Image _bg;
    public Text _rank;
    public Text _point;
    public UIClubIcon _icon;

    public Color color1;
    public Color color2;
    public Color selfColor;

    public void Show(int index,EMTeam team,bool self= false)
    {
        _rank.text = EMUtility.GetRankStr(index);
        _point.text = team._data.points.ToString();
        _icon.ShowIcon(team.GetClub());

        if(index % 2 == 0)
        {
            _bg.color = color1;
        }
        else
        {
            _bg.color = color2;
        }

        if(self)
        {
            _bg.color = selfColor;
        }
    }
}
