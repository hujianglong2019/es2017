using UnityEngine;
using System.Collections;

public class UICupKnockOutWinner : MonoBehaviour {

    public UIClubIcon _icon;
    public GameObject _no;
    public GameObject _isPlayer;

    public void Show(int team)
    {
        if(team > 0)
        {
            _icon.ShowIcon(GameManager.Instance._game.GetTeam(team).GetClub());
            _icon.gameObject.SetActive(true);
            _no.SetActive(false);
        }
        else
        {
            _icon.gameObject.SetActive(false);
            _no.SetActive(true);
        }

        _isPlayer.SetActive(GameManager.Instance._game.IsPlayerTeam(team));
    }
}
