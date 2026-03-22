using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("it will return success when player is CT.")]
    [TaskCategory("FPS Player Conditional")]

    public class IsCT : BaseConditional
    {
        public bool _isCT;
 

        public override TaskStatus OnUpdate()
        {
            this._isCT = _player._team._side == CSTeamSide.CT;

            if (this._isCT) {
                return TaskStatus.Success;
            }
            return TaskStatus.Failure;
        }

 
    }
}