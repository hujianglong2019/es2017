using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EMMobaWarChessPlayerItem : MonoBehaviour
{
    public Text _k, _d, _a;
    public Text _stress, _spirite;
    public Text _position;
    public UITeamMemberHead _head;

    public void Show(EMMobaWarChessRole role)
    {
        _k.text = role._player._playerStatistics.kill.ToString();
        _d.text = role._player._playerStatistics.dead.ToString();
        _a.text = role._player._playerStatistics.assist.ToString();

        _stress.text = "40/100";
        _spirite.text = "90/100";
        _position.text = role._player._playerPositionStr;
        _head.Show(role._player._teamMember);

        gameObject.SetActive(true);
    }
}
