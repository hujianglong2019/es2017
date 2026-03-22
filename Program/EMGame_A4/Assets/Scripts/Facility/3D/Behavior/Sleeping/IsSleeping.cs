using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Is Sleeping .")]
    [TaskCategory("Player Conditional")]

    public class IsSleeping : Conditional
    {
        public AgentPlayer _agentPlayer;

        public override void OnStart()
        {
            _agentPlayer = this.transform.parent.GetComponent<AgentPlayer>();
        }

        public override TaskStatus OnUpdate()
        {
            if (_agentPlayer._currentAction != null && _agentPlayer._currentAction.actionType == AgentPlayerActionType.Sleeping)
            {
                return TaskStatus.Success;
            }
                
            return TaskStatus.Failure;
        }
    }
}