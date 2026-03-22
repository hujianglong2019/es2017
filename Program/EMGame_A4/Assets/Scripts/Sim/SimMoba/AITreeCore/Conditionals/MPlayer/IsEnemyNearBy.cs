using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Is enemy nearby.")]
    [TaskCategory("MobaCorePlayer")]

    public class IsEnemyNearByCore : Conditional
    {
        public int _rangeDistance = 2;
        protected MobaCorePlayer _player;

        public override void OnAwake()
        {
            SharedInt teamSide = (SharedInt)this.Owner.GetVariable("_team");
            SharedInt position = (SharedInt)this.Owner.GetVariable("_position");
            _player = MobaGame.Instance.GetPlayer(teamSide.Value, position.Value);
        }

        public override TaskStatus OnUpdate()
        {
            if (_player._game._map.GetAroundPlayers(_player.Position,_rangeDistance,_player._sideD).Count > 0)
            {
                return TaskStatus.Success;
            }

            return TaskStatus.Failure;
        }
    }
}