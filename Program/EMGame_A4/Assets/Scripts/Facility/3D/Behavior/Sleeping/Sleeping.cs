using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Sleeping.")]
    [TaskCategory("Player Action")]

    public class Sleeping : Action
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