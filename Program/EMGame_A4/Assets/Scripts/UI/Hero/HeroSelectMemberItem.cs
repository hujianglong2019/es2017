using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class HeroSelectMemberItem : MonoBehaviour
{
    protected EMTeamMember _teamMember;
    protected int _currentPlayerIndex;

    public UITeamMemberHead _head;
    public Text _playerPosition;



    void Awake()
    {

    }

    public void Show(EMTeamMember member,int index)
    {
        _teamMember = member;
        transform.name = index.ToString();
        _head.Show(_teamMember);
        _playerPosition.text = ((EMGamePositionMoba)index).ToString();
    }

    public void ShowMemberDetail()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _teamMember._data.id);
    }
}
