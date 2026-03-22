using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Is Play Computer")]
    [TaskCategory("Player Conditional")]

    public class IsPlayComputer : Conditional
    {
        public AgentPlayer _agentPlayer;

        public override void OnStart()
        {
            _agentPlayer = GetComponent<AgentPlayer>();
        }

        public override TaskStatus OnUpdate()
        {
            if (_agentPlayer._currentAction != null && _agentPlayer._currentAction.actionType == AgentPlayerActionType.PlayComputer)
            {
                return TaskStatus.Success;
            }
            return TaskStatus.Failure;
        }
    }
}