using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("if player have c4 set the target to the c4 site.")]
    [TaskCategory("FPS Player Conditional")]

    public class C4IsSafe : BaseConditional
    {
        public int _safeTicks = 20;
 

        public override TaskStatus OnUpdate()
        {
            if (_player._game._stat._c4ExplodeLeftTime > _safeTicks)
            {
                return TaskStatus.Success;
            }
            return TaskStatus.Failure;
        }

        

    }
}