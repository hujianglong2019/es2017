using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Push The Lane.")]
    [TaskCategory("MobaCorePlayer")]

    public class MPlayerPushLaneCore : MPlayerBaseActionCore
    {
        public MobaCoreLane _pushLane;
        public Vector2 _stayPos;
        public Vector2 _savePos;

        public override TaskStatus OnUpdate()
        {
            base.OnUpdate();

            _player._eventTogether = false;

            if (_player.waitToBack)
                return TaskStatus.Running;

            //当前推线任务的线路 和 线路上存活的最外塔
            _pushLane = (MobaCoreLane)_player.CurrentTask._taskData._targetIndex;
            _player.CurrentTask._taskData._target = _player._game._map.GetLaneFirstLiveTower(_player._sideD, _pushLane);

            if(_player._strategyDefence)//劣势方进入守势，不再越过线路最外的塔
            {
                MobaCoreTower tower = _player._game._map.GetLaneFirstLiveTower(_player._side, _pushLane);

                if (MobaGame.Instance.EventController.DeepLate)
                    _player._move.TargetPosition = tower.Position;
                else
                {
                    //中B期劣势方最多可以达到当前存活的外塔之外1格（不超过兵线且不越过外塔）
                    if(tower._towType == MobaCoreTowerType.OuterTowerBot || tower._towType == MobaCoreTowerType.OuterTowerMid || tower._towType == MobaCoreTowerType.OuterTowerTop)
                    {
                        _player._move.TargetPosition = tower.Position;
                    }
                    else
                    {
                        Vector2 pos = Vector2.zero;
                        if(_pushLane == MobaCoreLane.TopLane)
                            pos = _player._game._map._towers[_player._side][MobaCoreTowerType.InnerTowerTop].GetDistanceFromTowerAtLane(1);
                        else if(_pushLane == MobaCoreLane.BotLane)
                            pos = _player._game._map._towers[_player._side][MobaCoreTowerType.InnerTowerBot].GetDistanceFromTowerAtLane(1);
                        else
                            pos = _player._game._map._towers[_player._side][MobaCoreTowerType.InnerTowerMid].GetDistanceFromTowerAtLane(1);

                        if (_player._game._map._creepManager.IsPointInCreepLine(pos, _player._side, _pushLane))
                            _player._move.TargetPosition = pos;
                        else
                            _player._move.TargetPosition = tower.Position;
                    }
                }

                if (Consume())
                {
                    if (MobaGame.Instance.EventController.InLate)
                        AttackCreep(1);
                    return TaskStatus.Running;
                }

                AttackCreep(1);

                return TaskStatus.Running;
            }
            else
            {
                //后期进攻方少于推线总人数时不出己方塔
                if (MobaGame.Instance.EventController.InLate)
                {
                    if (!_player._combatTogether)
                    {
                        List<MobaCorePlayer> players = _player._game._teams[_player._side].GetPlayersOnLane(_pushLane);
                        int count = _player._game._map.GetAroundPlayers(_player.Position, 3, _player._side, players).Count;
                        if (count < players.Count && count < 5 - _player._game._teams[_player._sideD].GetDeadCount())
                        {
                            _player._move.TargetPosition = _player._game._map.GetLaneFirstLiveTower(_player._side, _pushLane).Position;
                            _player._combatTogether = true;

                            if (Consume() && (int)MobaGame.Instance.EventController.period < 2)
                            {
                                return TaskStatus.Running;
                            }

                            AttackCreep(1);

                            return TaskStatus.Running;
                        }
                        else
                        {
                            foreach (var player in players)
                                player._eventTogether = false;
                        }
                    }
                    else
                    {
                        List<MobaCorePlayer> players = _player._game._teams[_player._side].GetPlayersOnLane(_pushLane);
                        int count = _player._game._map.GetAroundPlayers(_player.Position, 1, _player._side, players).Count;
                        //if (count < 5 - _player._game._teams[_player._sideD].GetDeadCount())
                        {
                            if (count >= players.Count || count >= 5 - _player._game._teams[_player._sideD].GetDeadCount())
                            {
                                foreach(var player in players)
                                    player._combatTogether = false;
                            }
                            else
                            {
                                _player._move._bMove = true;
                                _player._move.TargetPosition = _player._game._map.GetLaneFirstLiveTower(_player._side, _pushLane).Position;

                                if (Consume())
                                {
                                    if (MobaGame.Instance.EventController.InLate)
                                        AttackCreep(1);
                                    return TaskStatus.Running;
                                }

                                AttackCreep(1);

                                return TaskStatus.Running;
                            }
                        }
                    }
                }
            }

            //移动的目标位置为 当前线路的兵线点
            _player._move.TargetPosition = _player._game._map._creepManager.GetLaneCreepPosition(_player._side, _pushLane);


            #region safe position to push lane

            //防止推线过于深入，形成双方各自在对方塔下互杀,退到兵线后面一格，只有经验，没有金钱
            //float factor = MobaDataConfig._pushLaneMannerSaveFactor[(int)_player.CurrentTask._taskData._mannerType];
            //int saveDistance = SafePositionDistance(_player, _player._move.TargetPosition, factor);
            //_stayPos = _player._move.TargetPosition;
            //if (saveDistance>0)
            //    _player._move.TargetPosition = _player._game._map.GetSaveDefencePosition(_player._side, saveDistance, _player._move.TargetPosition, _pushLane);
            //_savePos = _player._move.TargetPosition;

            ////arrive the creep positon
            //if (_player._move.IsOnPosition())
            //    _player.CurrentTask._taskData._isArrivePreTargetPos = true;
            //else _player.CurrentTask._taskData._isArrivePreTargetPos = false;


            #endregion

            #region anti gank
            //DynamicTaskKill enemyTaskKill = null;
            //if (AntiGank(out enemyTaskKill))
            //{
            //    //回到己方塔下
            //    _player._move._targetPosition = _player._game._map.GetLaneFirstLiveTower(_player._side, _pushLane).Position;
            //    _player.CurrentTask._taskData._isArrivePreTargetPos = false;
            //    if (_player._move.IsOnPosition())
            //    {
            //        if (enemyTaskKill != null)
            //        {
            //            enemyTaskKill.KillTargetEnterSafeArea(); //信息接收端统计一下次数，同一个任务只接受处理第一个通知信息
            //        }
            //    }
            //    return TaskStatus.Running;
            //}



            #endregion

            float killFactor = MobaDataConfig._pushLaneMannerTryKillFactor[(int)_player.CurrentTask._taskData._mannerType];
            if (TryKill(killFactor))
            {
                return TaskStatus.Running;
            }

            //后期处于最低团战血线时不参与消耗
            if (null != MobaGame.Instance.EventController && MobaGame.Instance.EventController.InLate && _player._game._teams[_player._sideD].GetDeadCount() != 5 && _player._currentHp <= _player._hp * _player.MinCombatHP && _player.IsAtNexus())
            {
                AttackCreep(1);
            }
            else
            {

                if (Consume())
                {
                    if (MobaGame.Instance.EventController.InLate)
                    {
                        AttackCreep(1);
                        if (!MobaGame.Instance.EventController.DeepLate)
                            AttackTower(MobaDataConfig._attackTowerWithEnemyInEarlyLate);
                    }
                    return TaskStatus.Running;
                }

                AttackCreep(1);
                AttackTower();

                //float killCreepFactor = MobaDataConfig._pushLaneMannerCreepDamageFactor[(int)_player.CurrentTask._taskData._mannerType];
            }

            #region wait for push

            //_player._move._bMove = _player.NeedWaitAllies(_player.CurrentTask._taskData._excutePlayers, _player._move.TargetPosition);
            
            #endregion

            return TaskStatus.Running;
        }

      

        /// <summary>
        /// 计算推线任务时，推线的安全位置,目的 防止塔下互杀，防止对方人很多的情况下，依然上去送死，最多往后2格子
        /// </summary>
        /// <returns></returns>
        protected static int SafePositionDistance(MobaCorePlayer player, Vector2 targetPosition,float safeFactor)
        {
            float enemyDPS = player._game._map.GetAroundPlayersDPS(targetPosition, 1, player._sideD);

            List<MobaCorePlayer> mates1 = player._game._map.GetAroundPlayers(targetPosition, 1, player._side);
            List<MobaCorePlayer> mates2 = player._game._map.GetAroundPlayers(player.Position, 1, player._side);

            foreach(var p in mates2)
            {
                if (!mates1.Contains(p))
                    mates1.Add(p);
            }

            float mateDPS = 0;
            foreach (var p in mates1)
            {
                if(p.bBackbase == false)
                    mateDPS += p.GetDPS();
            }

            if (!mates1.Contains(player))
                mateDPS += player.GetDPS();

            mateDPS *= safeFactor;

            int dis = (int)(enemyDPS / mateDPS);
            int maxDis = player._game._map.GetAroundPlayers(targetPosition, 1, player._sideD).Count+1;
            if (dis > maxDis)
                dis = maxDis;
            return dis;
        }

        protected bool TryKill(float killFactor)
        {
            return false;

            List<MobaCorePlayer> meetEnemys = _player._game._map.GetAroundPlayers(_player.Position, 0, _player._sideD);
            if (meetEnemys.Count <= 0)
            {
                return false;
            }

            bool canCombat = false;
            float defenseV = _player._game._map.GetAroundPlayersDPS(_player.Position, 1, _player._sideD);
            float offenseV = _player._game._map.GetAroundPlayersDPS(_player.Position, 1, _player._side);

            if (offenseV >= defenseV * killFactor)
            {
                canCombat = true;
            }
             
            if (canCombat)
            {
                List<MobaCorePlayer> allies = _player._game._map.GetAroundPlayers(_player.Position, 1, _player._side);
                List<MobaCorePlayer> enemys = _player._game._map.GetAroundPlayers(_player.Position, 1, _player._sideD);
                _player._game.Combat(allies,enemys,_player.Position);
                return true;
            }
            return false;
        }

        protected bool Consume()
        {
            return _player.Consume();
        }

        protected virtual bool AttackTower(float factor = 1)
        {
            MobaCoreTower tower = _player._game._map.GetTower(_player._posX, _player._posY);
            if (tower != null && !tower.IsDead() && tower._side == _player._sideD)
            {
                _player.AttackTower(tower, factor);
                return true;
            }
            return false;
        }

        protected void AttackCreep(float killCreepFactor)
        {
            MobaCoreCreepWave creepWave = _player._game._map._creepManager.FindCreepWaveToAttack(_player._sideD, _pushLane, _player.Position, 0);
            if (creepWave != null)
            {
                _player.AttackCreepWave(creepWave, killCreepFactor);
            }
        }

        protected bool AntiGank(out DynamicTaskKill enemyTaskKill)
        {
            bool _isBeGank = false;
            enemyTaskKill = null;

            for (int i = 0; i < _player._game._teams[_player._sideD]._players.Length; i++)
            {
                MobaCorePlayer enemy = _player._game._teams[_player._sideD]._players[i];
                if (enemy.CurrentHp > 0 && enemy.HaveTask && enemy.CurrentTask is DynamicTaskKill)
                {
                    if (enemy.CurrentTask._taskData._target == _player)
                        continue;

                    float maxVision = float.MinValue;
                    float ourDps = 0;
                    foreach (var myplayer in _player.CurrentTask._taskData._excutePlayers)
                    {
                        float v = myplayer.GetPlayerAttribute(EMGameAblilityMoba.farm);
                        if (v > maxVision)
                        {
                            maxVision = v;
                        }
                        ourDps += myplayer.GetDPS();
                    }

                    float maxVisionEnemy = float.MinValue;
                    float enmeyDps = 0;
                    foreach (var enemyplayer in enemy.CurrentTask._taskData._excutePlayers)
                    {
                        float v = enemyplayer.GetPlayerAttribute(EMGameAblilityMoba.farm);
                        if (v > maxVisionEnemy)
                        {
                            maxVisionEnemy = v;
                        }
                        enmeyDps += enemyplayer.GetDPS();
                    }


                    //能否发现敌方的gank
                    float factor = MobaDataConfig._pushLaneMannerVisionFactor[(int)_player.CurrentTask._taskData._mannerType];
                    int exposeDis = (int)((maxVision * factor - maxVisionEnemy) / 2);
                    exposeDis = Mathf.Max(exposeDis, 0);
                    exposeDis = Mathf.Min(exposeDis, 2);

                    int dis = MobaCoreMap.Distance(_player, enemy);
                    //进入视野，发现敌方的gank后是否要逃跑
                    if (exposeDis >= dis)
                    {
                        float levelFactor = MobaDataConfig._pushLaneMannerAntiGankFactor[(int)_player.CurrentTask._taskData._mannerType];
                        if (ourDps / enmeyDps <= levelFactor)
                        {
                            _isBeGank = true;
                            enemyTaskKill = enemy.CurrentTask as DynamicTaskKill;
                        }
                    }
                }
            }

            return _isBeGank;
        }
    }
}