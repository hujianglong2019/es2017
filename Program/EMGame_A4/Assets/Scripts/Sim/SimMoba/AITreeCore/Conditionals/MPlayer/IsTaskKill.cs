using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Is Task Kill")]
    [TaskCategory("MobaCorePlayer")]

    public class IsTaskKillCore : Conditional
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
            if (_player.CurrentHp > 0 && _player.HaveTask && _player.CurrentTask is DynamicTaskKill)
                return TaskStatus.Success;
            return TaskStatus.Failure;
        }

    }
}