using UnityEngine;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Defense Nexus.")]
    [TaskCategory("MobaCorePlayer")]

    public class MPlayerDefenseNexusCore : MPlayerPushLaneCore
    {
        protected MobaCoreTower _nexus;

        public override void OnAwake()
        {
            base.OnAwake();

            _nexus = _player._game._map._towers[_player._side][MobaCoreTowerType.Nexus];
        }

        public override TaskStatus OnUpdate()
        {

            if(_player._game._map._towers[_player._side][MobaCoreTowerType.InhibTowerTop].IsDead())
            {
                _pushLane = MobaCoreLane.TopLane;
            }
            else if (_player._game._map._towers[_player._side][MobaCoreTowerType.InhibTowerBot].IsDead())
            {
                _pushLane = MobaCoreLane.BotLane;
            }
            else
            {
                _pushLane = MobaCoreLane.MidLane;
            }

            _player._move.TargetPosition = _nexus.Position;

            if (Consume())
            {
                return TaskStatus.Running;
            }

            AttackCreep(1);

            return TaskStatus.Running;
        }
    }
}