using UnityEngine;
using System.Collections.Generic;

public class UICupOverView : MonoBehaviour
{
    public UICup _uiCup;

    public UICupIcon _cupIcon;
    public UIScrollView2 _scorll;

    private bool _init;
    private List<int> _teams;

    void Init()
    {
        if(!_init)
        {
            _init = true;
            _scorll.Init(new UIScrollView2.ItemUpdateDeleget( OnScorllUpdate));
        }
    }

	public void Show()
    {
        Init();

        _cupIcon.Show(_uiCup.id);

        _teams = new List<int>();
        EMCup cup = EMCup.GetCup(_uiCup.id);
        LuaManager.CfgCup cfgCup = cup.Const;
        int teamCount = 0;
        for (int i = 0; i < cfgCup.phase[0].Length; i++)
        {
            LuaManager.CfgCupPhase cfgGroupPhase = cup.PhaseConst(cfgCup.phase[0][i]);
            teamCount += cfgGroupPhase.teamCount;
        }

        if(cup.locked) //未开始 参赛队伍待定
        {
            for (int i = 0; i < teamCount; i++)
            {
                _teams.Add(0);
            }
        }
        else //开始或已完成 参赛队伍显示
        {
            for (int i = 0; i < cup.phases[0]._group.Count; i++)
            {
                for (int j = 0; j < cup.phases[0]._group[i]._team.Count; j++)
                {
                    _teams.Add(cup.phases[0]._group[i]._team[j]._teamId);
                }
            }

            while (_teams.Count < teamCount)
                _teams.Add(0);

            if (_teams.Count < teamCount)
                Utility.LogError("Cup " + _uiCup.id + " doesn't have enough teams !!!");
        }

        _scorll.Reload(_teams.Count);
    }

    public bool OnScorllUpdate(bool init, int index, GameObject item)
    {
        if(init)
        {
            return false;
        }

        if (index >= _teams.Count)
        {
            return false;
        }

        item.GetComponent<UICupOverViewTeamItem>().Show(_teams[index], index);
        return true;
    }
}
