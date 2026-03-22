using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("it will return success when player is stimulated.")]
    [TaskCategory("FPS Player Conditional")]

    public class IsStimulated : BaseConditional
    {
 
        public override TaskStatus OnUpdate()
        {
            if (_player._isStimulated != CSStimulationType.None)
            {
                return TaskStatus.Success;
            }

            return TaskStatus.Failure;
        }
 

    }
}