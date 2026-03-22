using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Running.")]
    [TaskCategory("Player Action")]

    public class PlayerAnimation : Action
    {
        public AgentPlayer _agentPlayer;
        public string _animationParameter;


        public override void OnStart()
        {
            _agentPlayer = this.transform.parent.GetComponent<AgentPlayer>();
            _agentPlayer._animator.SetBool("Idle", false);
            _agentPlayer._animator.SetBool(_animationParameter, true);
        }

        public override TaskStatus OnUpdate()
        {
            return TaskStatus.Running;
        }

        public override void OnEnd()
        {
            _agentPlayer._animator.SetBool("Idle", true);
            _agentPlayer._animator.SetBool(_animationParameter, false);
        }
    }
}