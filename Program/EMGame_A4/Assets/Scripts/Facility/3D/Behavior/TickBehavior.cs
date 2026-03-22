using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Tick Behavior.")]
    [TaskCategory("Player Action")]

    public class TickBehavior : Action
    {
        public AgentPlayer _agentPlayer;
        public AgentPlayerActionType _actionType;

        public override void OnStart()
        {
            _agentPlayer = this.transform.parent.GetComponent<AgentPlayer>();
            _actionType = AgentPlayerActionType.Count;
            _agentPlayer._animator.gameObject.SetActive(false);
        }

        public override TaskStatus OnUpdate()
        {
            for(int i=0;i< _agentPlayer._actions.Count;i++)
            {
                AgentPlayerAction action = _agentPlayer._actions[i];
                if(action.endTime.GetTime() > FacilityManager3D.Instance.RealTime)
                {
                    _agentPlayer._lastAction = _agentPlayer._currentAction;
                    _agentPlayer._currentAction = action;
                    return TaskStatus.Running;
                }

               /* if (_agentPlayer._actions[i].actionType == _actionType)
                {
                    _agentPlayer._currentAction = _agentPlayer._actions[i];
                }*/
            }

            return TaskStatus.Running;
        }
    }
}