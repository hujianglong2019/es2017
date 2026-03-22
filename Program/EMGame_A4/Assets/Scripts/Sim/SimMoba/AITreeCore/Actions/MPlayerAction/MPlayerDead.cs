using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Dead.")]
    [TaskCategory("MobaCorePlayer")]

    public class MPlayerDeadCore : MPlayerBaseActionCore
    {
       
        public override void OnStart()
        {
            int time = _player._game.RealTime;

            if (time <= 1)
            {
                _player._deadNeedTickCount = 0;
            }
            else
            {
                _player._deadNeedTickCount = MobaDataConfig._playerRespawnTimes[_player.GetLevel() - 1] / _player._game._perTickTime;
            }
        }

        public override TaskStatus OnUpdate()
        {
            if (_player._deadNeedTickCount <= 0)
            {
                _player.Respawn();
            }
            _player._deadNeedTickCount--;
            return TaskStatus.Running;
        }
    }
}
