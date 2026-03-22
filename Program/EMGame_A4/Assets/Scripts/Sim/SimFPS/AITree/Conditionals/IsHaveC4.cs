using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("if player have c4 set the target to the c4 site.")]
    [TaskCategory("FPS Player Conditional")]

    public class IsHaveC4 : BaseConditional
    {
        public override TaskStatus OnUpdate()
        {
            if (_player.IsHaveC4())
            {
                return TaskStatus.Success;
            }
            return TaskStatus.Failure;
        }
    }
}