using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("it will return success when any ct is defusing the c4.")]
    [TaskCategory("FPS Player Conditional")]

    public class IsC4Defusing : BaseConditional
    {
        public override TaskStatus OnUpdate()
        {
            if (_player.IsC4Defusing())
            {
                return TaskStatus.Success;
            }
            return TaskStatus.Failure;
        }
    }
}