using UnityEngine;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Kill Monster")]
    [TaskCategory("MobaCorePlayer")]

    public class MPlayerKillMonsterCore : MPlayerBaseActionCore
    {
        public MobaCoreMonster _target;
        protected List<MobaCorePlayer> _excutes;

        public override TaskStatus OnUpdate()
        {
            _target = _player.CurrentTask._taskData._target as MobaCoreMonster;
            _excutes = _player.CurrentTask._taskData._excutePlayers;
            _player._move.TargetPosition = _target.Position;

            _player._move._bMove = _player.NeedWaitAllies(_excutes, _target.Position);
            foreach (var p in _player.CurrentTask._taskData._excutePlayers)
            {
                if (!p._move.IsOnPosition())
                {
                    return TaskStatus.Running;
                }
            }

            if(!MeetEnemy())
            {
                _player.CurrentTask._taskData._actionStat = MobaTaskActionStat.action;
                _player.CurrentTask.Lock();
                _target.Damage(_player, _player.GetATK());
            }

            if(_target.IsDead())
            {
                _player.CurrentTask.UnLock();
            }

            return TaskStatus.Running;
        }

        protected bool MeetEnemy()
        {
            List<MobaCorePlayer> meetEnemys = _player._game._map.GetAroundPlayers(_player.Position, 1, _player._sideD);
            if (meetEnemys.Count <= 0)
            {
                return false;
            }

            List<MobaCorePlayer> allies = _player._game._map.GetAroundPlayers(_player.Position, 1, _player._side);
            List<MobaCorePlayer> enemys = _player._game._map.GetAroundPlayers(_player.Position, 1, _player._sideD);
            _player._game.Combat(allies, enemys, _player.Position);
            return true;
        }

    }
}