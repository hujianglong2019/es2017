using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class DynamicTaskKillMonstor : MobaTask
{
    public DynamicTaskKillMonstor(MobaCoreTeam team) 
    {
        _team = team;
        _taskData = new MobaTaskData();
        _taskData.Reset();
        _taskData._excutePlayers = new List<MobaCorePlayer>();
    }

    public override bool NeedUpdate()
    {
        MobaCoreMonsterType monsterType = (MobaCoreMonsterType)_taskData._targetIndex;
        _taskData._target = _team._game._map._monsters[0][monsterType];

        if (_taskData._assignStatValue == MobaTaskAssignStat.active)
        {
            if (_taskData._target.IsDead())
            {
                return true;
            }
        }

        if (_taskData._assignStatValue == MobaTaskAssignStat.inactive)
        {
            if (!_taskData._target.IsDead())
            {
                return true;
            }
        }

        return false;
    }

    public override bool ComputeSuccessRate()
    {
        MobaCoreMonster monstor = _taskData._target as MobaCoreMonster;

        if (monstor.IsDead())
            return false;

        if(monstor._monsterType == MobaCoreMonsterType.Dragon)
        {
            if (!_team._game._teams[_team._sideD]._players[(int)MobaPlayerPosition.adc].IsDead())
                return false;
        }
        else if (monstor._monsterType == MobaCoreMonsterType.RiftHerald)
        {
            if (!_team._game._teams[_team._sideD]._players[(int)MobaPlayerPosition.adc].IsDead())
                return false;

            if (!_team._game._teams[_team._sideD]._players[(int)MobaPlayerPosition.mid].IsDead())
                return false;
        }
        else if (monstor._monsterType == MobaCoreMonsterType.BaronNashor)
        {
            if (!_team._game._teams[_team._sideD]._players[(int)MobaPlayerPosition.adc].IsDead())
                return false;

            if (!_team._game._teams[_team._sideD]._players[(int)MobaPlayerPosition.mid].IsDead())
                return false;

            if (!_team._game._teams[_team._sideD]._players[(int)MobaPlayerPosition.jungle].IsDead())
                return false;
        }

        float offenseValue = 0;
        List<MobaCorePlayer> excutors = new List<MobaCorePlayer>();
        foreach (MobaCorePlayer mp in _taskData._mustExcutePlayers)
        {
            if (mp.bCombat || mp.IsDead() || (mp.HaveTask && mp.CurrentTask._priority > this._priority))
                return false;

            offenseValue += mp.GetDPS();
            excutors.Add(mp);
        }

        float defenseValue = monstor.GetDPS();
        if (offenseValue > defenseValue)
        {
            _taskData._excutePlayers = excutors;
            return true;
        }

        return false;
    }
}
