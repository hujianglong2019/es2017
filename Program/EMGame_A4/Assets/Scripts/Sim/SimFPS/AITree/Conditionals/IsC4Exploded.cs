using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("it will return success when c4 explode.")]
    [TaskCategory("FPS Player Conditional")]

    public class IsC4Exploded : BaseConditional
    {
        public override TaskStatus OnUpdate()
        {
            if (_player._game._stat._c4Exploded) {
                return TaskStatus.Success;
            }
            return TaskStatus.Failure;
        }
    }
}