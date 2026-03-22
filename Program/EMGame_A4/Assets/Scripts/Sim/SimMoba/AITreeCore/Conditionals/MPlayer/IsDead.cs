using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("IsDead")]
    [TaskCategory("MobaCorePlayer")]

    public class IsDeadCore: Conditional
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
            if (_player.CurrentHp <= 0)
                return TaskStatus.Success;
            return TaskStatus.Failure;
        }
    }
}