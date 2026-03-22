using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("it will return success when player Is Combat")]
    [TaskCategory("FPS Player Conditional")]

    public class IsCombat : BaseConditional
    {
        public SharedVector2 _position;
        public SharedVector2 _targetPosition;

        public override TaskStatus OnUpdate()
        {
            if (_player.IsCombat())
                return TaskStatus.Success;

            return TaskStatus.Failure;
        }
    }
}