using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Play Computer Animation.")]
    [TaskCategory("Player Action")]

    public class PlayComputerAnimation : Action
    {
        public AgentPlayer _agentPlayer;
        public override void OnStart()
        {
            _agentPlayer = this.transform.parent.GetComponent<AgentPlayer>();
            _agentPlayer._animator.SetBool("Idle", false);
            _agentPlayer._animator.SetBool("PlayComputer", true);
        }

        public override TaskStatus OnUpdate()
        {
            return TaskStatus.Running;
        }

        public override void OnEnd()
        {
            _agentPlayer._animator.SetBool("Idle", true);
            _agentPlayer._animator.SetBool("PlayComputer", false);
        }
    }
}