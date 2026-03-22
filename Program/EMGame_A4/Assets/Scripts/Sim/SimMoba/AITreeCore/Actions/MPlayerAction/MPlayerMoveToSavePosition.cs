using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Move To Save Position")]
    [TaskCategory("MobaCorePlayer")]

    public class MPlayerMoveToSavePositionCore : MPlayerBaseActionCore
    {
        public int _rangeDistance = 2;

        public override TaskStatus OnUpdate()
        {
            if (_player.Position == new Vector2(1, 1) || _player.Position == new Vector2(16, 16))
                return TaskStatus.Success;

            List<MobaCorePlayer> enemy = _player._game._map.GetAroundPlayers(_player.Position, _rangeDistance, _player._sideD);
            if (enemy.Count > 0)
            {
                _player._move.TargetPosition = _player._game._map._fountains[_player._side].Position;
                _player._move._bMove = true;
                return TaskStatus.Running;
            }
            else
            {
                _player.bCombat = false;
               return TaskStatus.Success;
            }
        }
    }
}
