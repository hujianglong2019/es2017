using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UITeamTacticsDevelopInfoDetailItem : MonoBehaviour
{
    public UIClubIcon _club;
    public Text _rank;
    public Image _bg;

    public Color _oddColor, _evenColor, _playerColor;

    public void Show(EMTeam team, int index, int realRank)
    {
        _club.ShowIcon(team.GetClub());
        _rank.text = realRank.ToString();

        if (team.IsPlayerTeam())
            _bg.color = _playerColor;
        else if (index % 2 == 1)
            _bg.color = _oddColor;
        else
            _bg.color = _evenColor;
    }
}
