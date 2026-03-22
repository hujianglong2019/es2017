using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("it will return success when player in the target position.")]
    [TaskCategory("FPS Player Conditional")]

    public class OnPosition : BaseConditional
    {
        public SharedVector2 _position;
        public SharedVector2 _targetPosition;

 
        public override TaskStatus OnUpdate()
        {
            if (this._targetPosition.Value == this._position.Value) {
                return TaskStatus.Success;
            }
            return TaskStatus.Failure;
        }

 
     
    }
}