using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("BaseConditional")]
    [TaskCategory("FPS Player Conditional")]

    public class BaseConditional : Conditional
    {
        protected CSPlayer _player;
        public override void OnAwake()
        {
            SharedInt teamSide = (SharedInt)this.Owner.GetVariable("_teamIndex");
            SharedInt position = (SharedInt)this.Owner.GetVariable("_ingamePosition");
            _player = CSGameManager.Instance.GetPlayer(teamSide.Value, position.Value);
        }
    }
}