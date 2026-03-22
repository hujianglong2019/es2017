using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;

public class UIClubHomeTransferItem : MonoBehaviour
{
    public UITeamMemberHead _head;
    public Text _gameType;
    public UIMultilayerTag _position;
    public Image[] _transferStat;

    public Color _red;
    public Color _green;

    protected EMTeamMember _member;

    public void Show(TransferHistoryData data)
    {
        _member = GameManager.Instance._game.GetTeamMember(data.memberId);

        bool transferIn = false;
        //if (GameManager.Instance._game.IsPlayerTeam(data.inTeamId))
        //    transferIn = true;
        if (data.inTeamId != 0)
            transferIn = true;

        if (transferIn)
        {
            for (int i = 0; i < _transferStat.Length; i++)
            {
                _transferStat[i].color = _green - new Color(0, 0, 0, 0.4f * i);
                _transferStat[i].GetComponent<RectTransform>().localEulerAngles = new Vector3(0, 0, 0);
            }
        }
        else
        {
            for (int i = 0; i < _transferStat.Length; i++)
            {
                _transferStat[_transferStat.Length - 1 - i].color = _red - new Color(0, 0, 0, 0.4f * i);
                _transferStat[i].GetComponent<RectTransform>().localEulerAngles = new Vector3(0, 0, 180);
            }
        }

        _head.Show(_member);

        if (_position != null)
        {
            _position.text = _member._data.position;
        }

        _gameType.text = _member._data.game.ToString();
    }
}
