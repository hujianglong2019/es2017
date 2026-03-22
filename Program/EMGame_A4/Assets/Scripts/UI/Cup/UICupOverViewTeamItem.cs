using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UICupOverViewTeamItem : MonoBehaviour
{
    public UIClubIcon _clubIcon;
    public UICompetitionIcon _league;
    public GameObject _undetermined;
    public Image _bg;

    public Color _color1, _color2;

    public void Show(int teamID, int index)
    {
        if (teamID > 0)
        {
            EMTeam team = GameManager.Instance._game.GetTeam(teamID);

            _clubIcon.ShowIcon(team.GetClub());
            _clubIcon.gameObject.SetActive(true);
            _league.Show(team.GetCurrentLeague());
            _league.gameObject.SetActive(true);
            _undetermined.SetActive(false);
        }
        else
        {
            _clubIcon.gameObject.SetActive(false);
            _league.gameObject.SetActive(false);
            _undetermined.SetActive(true);
        }

        _bg.color = index % 2 == 0 ? _color1 : _color2;
    }
}
