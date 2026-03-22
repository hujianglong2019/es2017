using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Action Type .")]
    [TaskCategory("Player Conditional")]

    public class IsPlayerActionType : Conditional
    {
        public AgentPlayer _agentPlayer;
        public AgentPlayerActionType _actionType;

        public override void OnStart()
        {
            _agentPlayer = this.transform.parent.GetComponent<AgentPlayer>();
        }

        public override TaskStatus OnUpdate()
        {
            if (_agentPlayer._currentAction == null || _agentPlayer._currentAction.actionType == AgentPlayerActionType.Count)
            { 
                return TaskStatus.Running;
            }

            if (_agentPlayer._currentAction.actionType == _actionType)
            {
                return TaskStatus.Success;
            }

            return TaskStatus.Failure;
        }
    }
}