using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("it will return success when player is in Clutch Attack.")]
    [TaskCategory("FPS Player Conditional")]

    public class IsClutchAttack : BaseConditional
    {
        public override TaskStatus OnUpdate()
        {
            if (_player.IsClutchAttack())
            {
                return TaskStatus.Success;
            }

            return TaskStatus.Failure;
        }
 
    }
}