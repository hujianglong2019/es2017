using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Base Action")]
    [TaskCategory("MobaCorePlayer")]

    public class MPlayerBaseActionCore : Action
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
            //在半途遇到我方参战的时候，直接进入团战，测试
            List<MobaCorePlayer> allies = _player._game._map.GetAroundPlayers(_player.Position, 3, _player._side);
            foreach (var a in allies)
            {
                if (!a.IsDead() && a.bCombat && a.CombatEvent != null)
                {
                    a.CombatEvent.JoinCombat(_player);
                    _player.Combat(a.CombatEvent.position, a.CombatEvent);
                }
            }

            if (_player._move.IsOnPosition())
                return TaskStatus.Failure;

            //在半途遇到敌人的时候，直接进入团战，测试
            //List<MobaCorePlayer> meetEnemys = _player._game._map.GetAroundPlayers(_player.Position, 0, _player._sideD);
            //if (meetEnemys.Count <= 0)
            //{
            //    return TaskStatus.Failure;
            //}

            //List<MobaCorePlayer> allies = _player._game._map.GetAroundPlayers(_player.Position, 1, _player._side);
            //List<MobaCorePlayer> enemys = _player._game._map.GetAroundPlayers(_player.Position, 1, _player._sideD);
            //_player._game.Combat(allies, enemys, _player.Position);



            return TaskStatus.Success;
        }
    }
}
 