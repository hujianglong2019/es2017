using UnityEngine;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Protect Tower.")]
    [TaskCategory("MobaCorePlayer")]

    public class MPlayerProtectTowerCore : MPlayerPushLaneCore
    {
        protected MobaCoreTower _defenseTower;
        public List<MobaCorePlayer> _excutes;

        public override TaskStatus OnUpdate()
        {
            _defenseTower = _player._protectTower;
            _excutes = _player._protectTowerExcutor;

            _pushLane = _defenseTower._lane;

            if(_defenseTower._towType == MobaCoreTowerType.Nexus)
            {
                _pushLane = _player._protectLane;
            }

            if (_defenseTower.IsDead())
            {
                _defenseTower = _player._game._map.GetLaneFirstLiveTower(_player._side, _pushLane);
            }

            _player._move.TargetPosition = _player._game._map._creepManager.GetLaneCreepPosition(_player._side, _pushLane);
            _player._move._bMove = true;

            ///兵线位置到防御塔外5个位置
            if (MobaCoreMap.Distance(_defenseTower.Position,_player._move.TargetPosition) >5)
            {
                _player.ProtectTower(null, MobaCoreLane.None, null);
            }

            #region safe position to push lane

            //防止推线过于深入，形成双方各自在对方塔下互杀,退到兵线后面一格，只有经验，没有金钱
            //float factor = MobaDataConfig._pushLaneMannerSaveFactor[(int)MOBATaskExecuteMannerType.Normal];
            //int saveDistance = SafePositionDistance(_player, _player._move._targetPosition, factor);
            //_stayPos = _player._move._targetPosition;
            //if (saveDistance > 0)
            //    _player._move._targetPosition = _player._game._map.GetSaveDefencePosition(_player._side, saveDistance, _player._move._targetPosition, _pushLane);
            //_savePos = _player._move._targetPosition;

            #endregion

            //_player._move._bMove = _player.NeedWaitAllies(_excutes, _player._move._targetPosition);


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
    }
}