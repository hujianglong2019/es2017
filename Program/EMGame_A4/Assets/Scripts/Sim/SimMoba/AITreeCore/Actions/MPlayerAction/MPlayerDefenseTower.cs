using UnityEngine;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Defense Tower.")]
    [TaskCategory("MobaCorePlayer")]

    public class MPlayerDefenseTowerCore : MPlayerPushLaneCore
    {
        protected MobaCoreTower _defenseTower;

        public override TaskStatus OnUpdate()
        {
            _defenseTower = GetDefaultProtectTower();
           
            if (_defenseTower == null)
            {
                return TaskStatus.Failure;
            }

            _pushLane = _defenseTower._lane;
            _player._move.TargetPosition = _player._game._map._creepManager.GetLaneCreepPosition(_player._side, _pushLane);
 
            #region safe position to push lane

            //防止推线过于深入，形成双方各自在对方塔下互杀,退到兵线后面一格，只有经验，没有金钱
            float factor = MobaDataConfig._pushLaneMannerSaveFactor[(int)MOBATaskExecuteMannerType.Normal];
            int saveDistance = SafePositionDistance(_player, _player._move.TargetPosition, factor);
            _stayPos = _player._move.TargetPosition;
            if (saveDistance > 0)
                _player._move.TargetPosition = _player._game._map.GetSaveDefencePosition(_player._side, saveDistance, _player._move.TargetPosition, _pushLane);
            _savePos = _player._move.TargetPosition;

            #endregion

            float killFactor = MobaDataConfig._pushLaneMannerTryKillFactor[(int)MOBATaskExecuteMannerType.Normal];
            if (TryKill(killFactor))
            {
                return TaskStatus.Running;
            }

            if (Consume())
            {
                return TaskStatus.Running;
            }

            AttackTower();

            //float killCreepFactor = MobaDataConfig._pushLaneMannerCreepDamageFactor[(int)MOBATaskExecuteMannerType.Normal];
            AttackCreep(1);

            return TaskStatus.Running;
        }

        MobaCoreTower GetDefaultProtectTower()
        {
            if (_player._playerPosition == MobaPlayerPosition.top)
            {
                return _player._game._map.GetLaneFirstLiveTower(_player._side, MobaCoreLane.TopLane);
            }

            if (_player._playerPosition == MobaPlayerPosition.mid)
            {
                return _player._game._map.GetLaneFirstLiveTower(_player._side, MobaCoreLane.MidLane);
            }

            if (_player._playerPosition == MobaPlayerPosition.adc || _player._playerPosition == MobaPlayerPosition.support)
            {
                return _player._game._map.GetLaneFirstLiveTower(_player._side, MobaCoreLane.BotLane);
            }

            return null;
        }

        protected override bool AttackTower(float factor = 1)
        {
            MobaCoreTower tower = _player._game._map.GetTower(_player._posX, _player._posY);
            if (tower != null && !tower.IsDead() && tower._side == _player._sideD)
            {
                _player.AttackTower(tower);
                return true;
            }
            return false;
        }
    }
}