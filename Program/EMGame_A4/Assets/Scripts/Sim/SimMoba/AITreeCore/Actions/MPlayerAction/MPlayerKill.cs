using UnityEngine;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("AI化身 击杀行为")]
    [TaskCategory("MobaCorePlayer")]

    public class MPlayerKillCore : MPlayerBaseActionCore
    {
        public MobaCorePlayer _target;
        public List<MobaCorePlayer> _excutes;


        public override TaskStatus OnUpdate()
        {
            _target = _player.CurrentTask._taskData._target as MobaCorePlayer;
            _excutes = _player.CurrentTask._taskData._excutePlayers;

            if (_target.CurrentHp <= 0)
            {
                return TaskStatus.Running;
            }

            #region move for kill
            Vector2 targetPositon = _target.Position;
            //先tick,移动到目标下一个位置
            if (_player._game._tickCount > _target._game._tickCount)
            {
                targetPositon = _target._move._nextPosition;
            }
            _player._move.TargetPosition = targetPositon;
            _player._move._bMove = _player.NeedWaitAllies(_excutes, targetPositon);
            #endregion

            //在等待
            if (_player._move._bMove == false)
            {

            }

            else if (_player.Position == _target.Position)
            {
                List<MobaCorePlayer> enemys = _player._game._map.GetAroundPlayers(_player.Position, 1, _player._sideD);
                List<MobaCorePlayer> allies = _player._game._map.GetAroundPlayers(_player.Position, 1, _player._side);
                _player._game.Combat(allies, enemys, _player.Position);
                _player.CurrentTask._taskData._actionStat = MobaTaskActionStat.action;
                return TaskStatus.Running;
            }



            return TaskStatus.Running;
        }

      
    }
}