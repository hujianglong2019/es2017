using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public enum MobaTaskAssignStat
{
    inactive,
    active,
}

public enum MobaTaskActionStat
{
    action,
    wait,
}

public class MobaTaskData
{
    //edit QiYe
    public List<MobaCorePlayer> _mustExcutePlayers;//执行者
    public MOBATaskExecuteMannerType _mannerType;
    public int _targetIndex;
    public bool _isArrivePreTargetPos;
    public bool _isBeEnemyKnowed;
    //edit QiYe

    public List<MobaCorePlayer> _excutePlayers;//执行者
    public MobaCoreActor _target;//目标

    public MobaTaskAssignStat _assignStat//任务分配状态
    {
        get { return _assignStatValue; }
    }
    public MobaTaskAssignStat _assignStatValue;
    public MobaTaskActionStat _actionStat;//任务执行状态

    public void Reset()
    {
        _assignStatValue = MobaTaskAssignStat.inactive;
        _actionStat = MobaTaskActionStat.wait;
        //edit QiYe
        _isArrivePreTargetPos = false;
        _isBeEnemyKnowed = false;
        //edit QiYe
    }

    public void AssginTask()
    {
        _assignStatValue = MobaTaskAssignStat.active;
    }
}

public class MobaTask
{
    public MobaCoreTeam _team;

    public int _priority;

    protected bool _bLocked;

    public MobaTaskData _taskData;

    [Obsolete("not used in current moba task")]
    public float _currentSuccessRate;

    /// <summary>
    /// If the task can do,will return true,and set the successRate to _currentSuccessRate. 
    /// </summary>
    public virtual bool ComputeSuccessRate()
    {
        return false;
    }

    public virtual bool NeedUpdate()
    {
        return false;
    }

    public virtual bool AssginTask()
    {
        this._taskData.AssginTask();

        for (int i = 0; i < this._taskData._excutePlayers.Count; i++)
        {
            if(_taskData._excutePlayers[i].mobaEvent == null)
                this._taskData._excutePlayers[i].AssignTask(this);
        }

        return true;
    }

    /// <summary>
    /// Determines the task will not release until unlock the task  
    /// </summary>
    public bool IsLocked()
    {
        return _bLocked;
    }

    public virtual void UnLock()
    {
        _bLocked = false;
    }

    public virtual void Lock()
    {
        _bLocked = true;
    }


    /// <summary>
    /// Finish the task,if the not be locked.
    /// </summary>
    public virtual bool Done()
    {
        if (_bLocked)
            return false;

        _taskData.Reset();

        for (int i = _taskData._excutePlayers.Count - 1; i >= 0; i--)
        {
            if (_taskData._excutePlayers[i].CurrentTask == this)
            {
                _taskData._excutePlayers[i].ClearTask();
            }
        }
        _taskData._excutePlayers.Clear();

        return true;
    }
}
