using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using XL.Game.Language;

public class UITeamRank : MonoBehaviour
{
    protected EMTeam _team;

    public UIScrollView2 _rank;
    protected List<EMTeam> _rankTeams;
 
    void Awake()
    {
        _rank.Init(new UIScrollView2.ItemUpdateDeleget(this.OnRankItem));
    }

    bool OnRankItem(bool init,int index,GameObject item)
    {
        if (init)
            return false;

        if (index >= _rankTeams.Count)
            return false;

        if(_team._data.id == _rankTeams[index]._data.id)
            item.GetComponent<UITeamRankItem>().Show(index, _rankTeams[index],true);
        else item.GetComponent<UITeamRankItem>().Show(index,_rankTeams[index]);

        return true;
    }

    public void Show(EMTeam team)
    {
        _team = team;
        _rankTeams =  GameManager.Instance._game.GetTeamRank(_team._data.game);
        _rank.Reload(_rankTeams.Count);

        for(int i=0;i<_rankTeams.Count;i++)
        {
            if(_rankTeams[i]._data.id == _team._data.id)
            {
                _rank.SetPosition(i + 1);
                break;
            }
        }
    }
}
