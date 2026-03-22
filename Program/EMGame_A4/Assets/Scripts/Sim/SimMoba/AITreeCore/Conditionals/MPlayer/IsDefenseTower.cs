using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("PlayerAttacked.")]
    [TaskCategory("MobaCorePlayer")]

    public class IsDefenseTowerCore : Conditional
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
            if (_player.CurrentHp > 0)
            {
                if (_player._playerPosition != MobaPlayerPosition.jungle)
                {
                    return TaskStatus.Success;
                }
            }

            return TaskStatus.Failure;
        }
    }
}