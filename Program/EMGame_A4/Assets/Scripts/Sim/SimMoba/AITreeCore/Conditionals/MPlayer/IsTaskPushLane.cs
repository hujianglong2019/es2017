using UnityEngine;
using System.Collections;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Is Task PushLane")]
    [TaskCategory("MobaCorePlayer")]

    public class IsTaskPushLaneCore : Conditional
    {
        protected MobaCorePlayer _player;

        public override void OnAwake()
        {
            SharedInt teamSide = (SharedInt)this.Owner.GetVariable("_team");
            SharedInt position = (SharedInt)this.Owner.GetVariable("_position");
            _player = MobaGame.Instance.GetPlayer(teamSide.Value, position.Value);
        }

        public override TaskStatus OnUpdate()
        {
            if (_player.CurrentHp > 0 && _player.HaveTask && _player.CurrentTask is DynamicTaskPushLane)
                return TaskStatus.Success;
            return TaskStatus.Failure;
        }
    }
}