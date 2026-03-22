using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIPerGameOverviewMobaMap : MonoBehaviour
{
    protected EMTeam _team;

    public Text[] _name1;
    public Text[] _name2;

    void Awake()
    {
         
    }

    public void Show(EMTeam team1,EMTeam team2)
    {
        List<EMTeamMember> members1 =  team1.GetAllTeamMember();
        for(int i=0;i< _name1.Length;i++)
        {
            _name1[i].text = i < members1.Count ? members1[i]._data.nickName : "";
        }

        List<EMTeamMember> members2 = team2.GetAllTeamMember();
        for (int i = 0; i < _name2.Length; i++)
        {
            _name2[i].text = i < members1.Count ? members2[i]._data.nickName : "";
        }
    }
}
