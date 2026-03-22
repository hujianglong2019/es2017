using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Play Computer.")]
    [TaskCategory("Player Action")]

    public class PlayComputer : Action
    {
        public override void OnStart()
        {
             
        }

        public override TaskStatus OnUpdate()
        {
            return TaskStatus.Running;
        }
    }
}