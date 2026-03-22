using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIPerGameOverviewFpsMap : MonoBehaviour
{
    protected EMTeam _team;

    public UIPerGameOverviewFpsMapPlayer[] _T;
    public UIPerGameOverviewFpsMapPlayer[] _CT;
    public int _dragPlayerIndex;

    void Awake()
    {
        for(int i=0;i<_T.Length;i++)
        {
            _T[i]._index = i;
            _T[i]._isT = true;
        }
    }

    public void Show(EMTeam team,bool isT)
    {
        List<EMTeamMember> members1 =  team.GetAllTeamMember();

        if(isT)
        {
            for (int i = 0; i < _T.Length; i++)
            {
                _T[i]._name.text = members1[i]._data.nickName;
                _T[i].gameObject.SetActive(true);
                _CT[i].gameObject.SetActive(false);
            }
        }
        else
        {
            for (int i = 0; i < _CT.Length; i++)
            {
                _CT[i]._name.text = members1[i]._data.nickName;
                _CT[i].gameObject.SetActive(true);
                _T[i].gameObject.SetActive(false);
            }
        }
    }
}
