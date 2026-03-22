using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("it will return success when player finished the tactic action.")]
    [TaskCategory("FPS Player Conditional")]

    public class IsTacticDone : BaseConditional
    {
        public SharedVector2 _position;
        public SharedVector2 _targetPosition;

        public SharedBool _tacticDone; //战术执行完毕
        public TacticsActionGroup _actionList;
        public int _actionIndex = 0;
        public TacticsAction _action;
        public int _currentActionTime;

 

        public override TaskStatus OnUpdate()
        {
            CSTeamTactic tactic = _player._team._currentTactic;

            if (_actionIndex >= tactic._playerActionGroupList.Count)
                _tacticDone = true;

            if (this._targetPosition.Value == this._position.Value) {
                return TaskStatus.Success;
            }
            return TaskStatus.Failure;
        }
 
     
    }
}