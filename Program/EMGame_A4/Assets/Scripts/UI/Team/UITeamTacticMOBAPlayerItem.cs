using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UITeamTacticMOBAPlayerItem : MonoBehaviour
{
    protected EMTeam _team;
    protected EMTeamMember _teamMember;
    protected int _currentPlayerIndex;

    public UITeamMemberItem _uiTeamMember;
    public Dropdown _teammemberMental;
    public Text _playerPosition;
    public Button _btnChange;
    public GameObject _noRegister;
    public List<UITeamBPSettingMobaHeroItem> _pickHeroes;
    public GameObject _shine;
    public GameObject _shineText;

    private UIScrollView2 _scroll;


    public void Show(int index,EMTeam team,EMTeamMember member, UIScrollView2 scroll, bool checkRegister = false)
    {
        _currentPlayerIndex = index;
        _team = team;
        _scroll = scroll;
        _teamMember = member;
        _uiTeamMember.Show(_teamMember);
        if(null != _shine)
            CheakPosition();
        bool noRegister = false;

        _noRegister.SetActive(noRegister);

        if(null != _pickHeroes)
        {
            //if (_currentPlayerIndex < 5)//首发
            {
                List<int> temp = GameManager.Instance._game.GetPlayerTeam()._data.GetPosHerosPick(_currentPlayerIndex);
                for (int i = 0; i < temp.Count; i++)
                {
                    if(i < _pickHeroes.Count)
                    {
                        _pickHeroes[i].Show(temp[i]);
                        _pickHeroes[i]._currentPlayerIndex = _currentPlayerIndex;
                    }
                }
                for (int i = temp.Count; i < _pickHeroes.Count; i++)
                {
                    _pickHeroes[i].Show(0);
                    _pickHeroes[i]._currentPlayerIndex = _currentPlayerIndex;
                }
            }
        }
    }

    public void ShowMemberDetail()
    {
        _scroll.SelectedIndex = int.Parse(gameObject.name);

        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _teamMember._data.id);
    }

    public void Pickorder()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.HeroSelectPick, UIManager.CanvasType.top, false, _currentPlayerIndex);
    }

    void CheakPosition()
    {
        if (_currentPlayerIndex < 5)
        {
            if (((EMGamePositionMoba)_currentPlayerIndex).ToString() != _teamMember._data.position[0])
            {
                _shine.SetActive(true);
                if (!_shineText.activeSelf)
                    _shineText.SetActive(true);
            }
            else
            {
                _shine.SetActive(false);
            }
        }
    }
}
