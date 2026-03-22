using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("it will return success when c4 Installing.")]
    [TaskCategory("FPS Player Conditional")]

    public class IsC4Installing : BaseConditional
    {
        public override TaskStatus OnUpdate()
        {
            if (_player.IsC4Installing()) {
                return TaskStatus.Success;
            }
            return TaskStatus.Failure;
        }
    }
}