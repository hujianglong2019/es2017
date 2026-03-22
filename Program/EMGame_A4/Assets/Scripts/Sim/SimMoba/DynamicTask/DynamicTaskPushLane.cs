using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DynamicTaskPushLane : MobaTask
{
    public MobaCoreLane TargetLaneType
    {
        get
        {
            return (MobaCoreLane)_taskData._targetIndex;
        }
    }

    public DynamicTaskPushLane(MobaCoreTeam team)
    {
        _team = team;
        _taskData = new MobaTaskData();
        _taskData.Reset();
        _taskData._excutePlayers = new List<MobaCorePlayer>();
    }

    public override bool NeedUpdate()
    {
        //not in _mustExcutePlayers
        foreach (MobaCorePlayer p in _team._players)
        {
            if (p.HaveTask && p.CurrentTask == this && !_taskData._mustExcutePlayers.Contains(p))
            {
                this._taskData._excutePlayers.Remove(p);
                p.ClearTask();
            }
        }

        //not in excutor
        for(int i=this._taskData._excutePlayers.Count-1;i>=0;i--)
        {
            MobaCorePlayer p = this._taskData._excutePlayers[i];
            if(!p.HaveTask)
            {
                this._taskData._excutePlayers.Remove(p);
                continue;
            }

            if (p.HaveTask && p.CurrentTask!= this)
            {
                this._taskData._excutePlayers.Remove(p);
                continue;
            }
        }

        foreach (MobaCorePlayer p in _taskData._mustExcutePlayers)
        {
            if (!p.HaveTask && !p.bCombat && p.CurrentHp > 0)
            {
                return true;
            }

            //task priority higher
            if (p.HaveTask && p.CurrentTask!=this && p.CurrentTask._priority < this._priority)
            {
                return true;
            }
        }

        //no excutor need update
        if (this._taskData._excutePlayers.Count == 0)
            return true;

        return false;
    }

    public override bool ComputeSuccessRate()
    {
        this._taskData._excutePlayers = new List<MobaCorePlayer>();

        foreach (MobaCorePlayer p in _taskData._mustExcutePlayers)
        {
            if (!p.HaveTask && !p.bCombat && p.CurrentHp > 0)
            {
                this._taskData._excutePlayers.Add(p);
            }

            //task priority higher
            if (p.HaveTask && p.CurrentTask != this && p.CurrentTask._priority < this._priority)
            {
                this._taskData._excutePlayers.Add(p);
            }
        }

        if (this._taskData._excutePlayers.Count == 0)
            return false;

        return true;
    }

}

