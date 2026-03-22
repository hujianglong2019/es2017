using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("it will return success when c4 defused.")]
    [TaskCategory("FPS Player Conditional")]

    public class IsC4Defused : BaseConditional
    {
        public override TaskStatus OnUpdate()
        {
            if (_player._game._stat._c4Defused) {
                return TaskStatus.Success;
            }
            return TaskStatus.Failure;
        }
    }
}