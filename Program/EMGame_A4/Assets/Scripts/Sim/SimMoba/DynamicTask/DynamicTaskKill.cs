using UnityEngine;
using System.Collections;
using System.Collections.Generic;

//target 的 目标要加入 团战 和 any
public class DynamicTaskKill : MobaTask
{
    public DynamicTaskKill(MobaCoreTeam team) 
    {
        _team = team;
        _taskData = new MobaTaskData();
        _taskData.Reset();
        _taskData._excutePlayers = new List<MobaCorePlayer>();
    }

    public override bool NeedUpdate()
    {

        #region 任务执行中 任务目标死亡 目标消失在视野 目标到塔下 执行人全部死亡
        if (_taskData._assignStatValue == MobaTaskAssignStat.active)
        {
            //任务目标死亡
            if (_taskData._target.IsDead())
                return true;

            //任务目标消失在视野
            if (!_team._game._map.InVision(_taskData._target.Position, _team._side))
                return true;

            //任务目标到塔下
            if (_taskData._target is MobaCorePlayer)
            {
                if ((_taskData._target as MobaCorePlayer).IsDefenseTower())
                    return true;
            }

            bool excutorAlldead = true;
            foreach (var p in _taskData._mustExcutePlayers)
            {
                if (!p.IsDead())
                    excutorAlldead = false;
            }

            if (excutorAlldead)
                return true;
              
            return false;
        }
        #endregion


        #region 任务未分配 1.目标出现 2.执行人都可以执行该任务

        bool isCanUpdate = false;
        MobaCoreTeam enemyTeam = _team._game._teams[_team._sideD];

        MobaPlayerPosition targetPos = (MobaPlayerPosition)_taskData._targetIndex;
        switch (targetPos)
        {
            case MobaPlayerPosition.any:
                for (int i = 0; i < 5; ++i)
                {
                    if(_team._game._map.InVision(enemyTeam._players[i].Position,_team._side))
                    {
                        isCanUpdate = true;
                        break;
                    }
                }
                break;

            default:
                if(_team._game._map.InVision(enemyTeam._players[(int)targetPos].Position, _team._side))
                {
                    isCanUpdate = true;
                }
                break;
        }

        //现在得检查必须选手是否都在,是否已经有其它分配的任务在执行
        foreach (MobaCorePlayer p in _taskData._mustExcutePlayers)
        {
            if((p.HaveTask && p.CurrentTask._priority > this._priority) || p.bCombat || p.CurrentHp <= 0)
            {
                isCanUpdate = false;
                break;
            }
        }

        return isCanUpdate;

        #endregion
    }

    public override bool ComputeSuccessRate()
    {
        MobaCoreTeam enemyTeam = _team._game._teams[_team._sideD];

        bool isCanDo = false;
        MobaPlayerPosition targetPos = (MobaPlayerPosition)_taskData._targetIndex;
        switch (targetPos)
        {
            case MobaPlayerPosition.any:
                for (int i = 0; i < 5; ++i)
                {
                    _taskData._target = enemyTeam._players[i];
                    if (true == ComputeSuccessRateWithTarget(_taskData._target as MobaCorePlayer))
                    {
                        isCanDo = true;
                        break;
                    }
                }
                break;
            default:
                _taskData._target = enemyTeam._players[(int)targetPos];
                isCanDo = ComputeSuccessRateWithTarget(_taskData._target as MobaCorePlayer);
                break;
        }

        #region 分配执行人

        if (true == isCanDo)
        {
            this._taskData._excutePlayers = new List<MobaCorePlayer>();
            for (int j = 0; j < this._taskData._mustExcutePlayers.Count; j++)
            {
                this._taskData._excutePlayers.Add(this._taskData._mustExcutePlayers[j]);
            }
            return true;
        }

        #endregion

        return false;
    }

    public void KillTargetEnterSafeArea()
    {
        this._taskData._isBeEnemyKnowed = true;
    }

    bool ComputeSuccessRateWithTarget(MobaCorePlayer targetEnemy)
    {
        MobaCorePlayer enemy = targetEnemy;

        if (!_team._game._map.InVision(enemy.Position,_team._side))
            return false;

        if (enemy.IsDead())
            return false;

        //现在得检查必须选手是否都在,是否已经有其它分配的任务在执行
        foreach (MobaCorePlayer p in _taskData._mustExcutePlayers)
        {
            if ((p.HaveTask && p.CurrentTask._priority > this._priority) || p.bCombat || p.CurrentHp <= 0)
            {
                return false;
            }
        }

        float defenseV = _team._game._map.GetAroundPlayersDPS(enemy.Position, 1, enemy._side);

        //我方攻击力
        float offenseV = 0;
        for (int j = 0; j < _taskData._mustExcutePlayers.Count; j++)
        {
            offenseV += _taskData._mustExcutePlayers[j].GetDPS();
        }

        switch (_taskData._mannerType)
        {
            case MOBATaskExecuteMannerType.VeryLow:
                if (offenseV < defenseV * 3f)
                {
                    return false;
                }
                break;
            case MOBATaskExecuteMannerType.Low:
                if (offenseV < defenseV * 2f)
                {
                    return false;
                }
                break;
            case MOBATaskExecuteMannerType.Normal:
                if (offenseV < defenseV * 1.3f)
                {
                    return false;
                }
                break;
            case MOBATaskExecuteMannerType.High:
                if (offenseV < defenseV * 0.65f)
                {
                    return false;
                }
                break;
            case MOBATaskExecuteMannerType.VeryHigh:
                if (offenseV < defenseV * 0.5f)
                {
                    return false;
                }
                break;
        }
        return true;
    }
}
