using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("it will return success when c4 explode in the last ticks.")]
    [TaskCategory("FPS Player Conditional")]

    public class C4ExplodeLast : BaseConditional
    {
        public override TaskStatus OnUpdate()
        {
            if (_player._game._stat._c4ExplodeLeftTime <= CSGameCfg._c4DefuseTime*2) {
                return TaskStatus.Success;
            }
            return TaskStatus.Failure;
        }
    }
}