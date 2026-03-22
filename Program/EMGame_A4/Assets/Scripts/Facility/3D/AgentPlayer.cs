using UnityEngine;
using System;
#if UNITY_5_6_OR_NEWER
using UnityEngine.AI;
#endif
using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;

public enum AgentPlayerActionType
{
    PlayComputer,
    Sleeping,
    Running,
    Reading,
    PlayBilliards,
    PlayConsoleGame,
    Count
}

[Serializable]
public class AgentPlayerActionTime
{
    public int hour;
    public int minute;

    public AgentPlayerActionTime(int h,int m)
    {
        this.hour = h;
        this.minute = m;
    }

    public int GetTime()
    {
        return this.hour * 60 * 60 + this.minute * 60;
    }
}

[Serializable]
public class AgentPlayerAction
{
    public AgentPlayerActionType actionType;
    public AgentPlayerActionTime endTime;

    public AgentPlayerAction(AgentPlayerActionType acType,AgentPlayerActionTime end)
    {
        this.actionType = acType;
        this.endTime = end;
    }
}

public class AgentPlayer : MonoBehaviour {

    public int _playerIndex;
    public List<AgentPlayerAction> _actions;
    public AgentPlayerAction _currentAction;
    public AgentPlayerAction _lastAction;
    public NavMeshAgent _navAgent;

    private int _bodyType;
    public int BodyType
    {
        get { return _bodyType; }
        set
        {
            _bodyType = value;
            foreach (var item in _animatorType)
            {
                item.gameObject.SetActive(false);
            }
            _animatorType[_bodyType].gameObject.SetActive(true);
        }
    }

    public Animator[] _animatorType;
    public Animator _animator
    {
        get
        {
            return _animatorType[_bodyType];
        }
    }

    public BehaviorTree _behaviorUpdateActionTree;
    public BehaviorTree _behaviorTree;

    public FacilityBuild3D GetBuild()
    {
        return FacilityManager3D.Instance._currentBuild;
     }

    void Awake () {

        _navAgent.updateRotation = false;

        _actions = new List<AgentPlayerAction>();
        AgentPlayerAction acSleep = new AgentPlayerAction(AgentPlayerActionType.Sleeping,new AgentPlayerActionTime(8,0));
        _actions.Add(acSleep);
        AgentPlayerAction acPlayComputer = new AgentPlayerAction(AgentPlayerActionType.PlayComputer, new AgentPlayerActionTime(18, 0));
        _actions.Add(acPlayComputer);

        AgentPlayerAction acRuning = new AgentPlayerAction(AgentPlayerActionType.Running, new AgentPlayerActionTime(19, 0));
        _actions.Add(acRuning);

        AgentPlayerAction acReading = new AgentPlayerAction(AgentPlayerActionType.Reading, new AgentPlayerActionTime(20, 0));
        _actions.Add(acReading);

        AgentPlayerAction acPlayBilliards = new AgentPlayerAction(AgentPlayerActionType.PlayBilliards, new AgentPlayerActionTime(21, 0));
        _actions.Add(acPlayBilliards);

        AgentPlayerAction acPlayConsoleGame = new AgentPlayerAction(AgentPlayerActionType.PlayConsoleGame, new AgentPlayerActionTime(22, 0));
        _actions.Add(acPlayConsoleGame);

        AgentPlayerAction acSleep2 = new AgentPlayerAction(AgentPlayerActionType.Sleeping, new AgentPlayerActionTime(23, 59));
        _actions.Add(acSleep2);

        //_currentAction = null;
    }

    void Update()
    {
        BehaviorManager.instance.Tick(_behaviorTree);
    }

    public void Tick()
    {
        BehaviorManager.instance.Tick(_behaviorUpdateActionTree);
    }

    public bool AgentDone()
    {
        return !_navAgent.pathPending && AgentStopping();
    }

    protected bool AgentStopping()
    {
        return _navAgent.remainingDistance <= _navAgent.stoppingDistance;
    }
}
