using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UITeamTacticFPSLineupItem : MonoBehaviour
{
    protected EMTeamMember _teamMember;
    protected int _index;

    public UITeamMemberHead _head;
    public Text _nickname;
    public Text _position;
    public Button _btnChangeLineup;

    public Image _playerIndexBg;
    public Text _playerIndex;
    public Color _tColor;
    public Color _ctColor;

    public GameObject _noRegister;

    public bool Show(int index, EMTeamMember teamMember, bool ist, bool selected)
    {
        _index = index;
        _teamMember = teamMember;
        _head.Show(teamMember);
        _head.Selected(selected);
        _nickname.text = teamMember._data.nickName;

        EMGamePositionFPS pos = (EMGamePositionFPS)_index;
        _position.ShowText("STRINGS.CONFIG.POSITION_FPS." + pos.ToString().ToUpper());

        if (ist)
        {
            _playerIndexBg.color = _tColor;
        }
        else
        {
            _playerIndexBg.color = _ctColor;
        }

        _playerIndex.text = (index + 1).ToString();

        bool positionNotMatch = true;
        foreach (var p in teamMember.FpsPositon)
        {
            if (p == pos)
            {
                positionNotMatch = false;
                break;
            }
        }
        _noRegister.SetActive(positionNotMatch);
        return positionNotMatch;
    }
}
