using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("it will return success when c4 installed.")]
    [TaskCategory("FPS Player Conditional")]

    public class IsC4Installed : BaseConditional
    {
        public override TaskStatus OnUpdate()
        {
            if (_player.IsC4Installed()) {
                return TaskStatus.Success;
            }
            return TaskStatus.Failure;
        }
    }
}