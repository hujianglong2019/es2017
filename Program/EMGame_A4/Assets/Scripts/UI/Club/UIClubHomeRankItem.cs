using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;

public class UIClubHomeRankItem : MonoBehaviour
{
    public Text _rank;
    public UIClubIcon _icon;
    public Text _reputation;
    public Image _bg;

    public void Show(int rank,EMClub club,bool bgEnable)
    {
        _rank.text = (rank+1).ToString();
        _icon.ShowIcon(club);
        _reputation.text = club._data.reputation.ToString();
        _bg.enabled = bgEnable;
    }
}
