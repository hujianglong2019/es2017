//using UnityEngine;
//using System;
//using System.Collections.Generic;

//namespace BehaviorDesigner.Runtime.Tasks
//{
//    [TaskDescription("Stimulate Enemy")]
//    [TaskCategory("FPS Player Action")]

//    public class StimulateEnemy : BaseAction
//    {
 
//        public override TaskStatus OnUpdate()
//        {
//            if (_player._combatTargetPlayer.Count > 0)
//            {
//                _player._team.StimulatePlayer(_player._tacticDone == CSPlayerTacticState.UnderWay ? CSPlayerStimulation.TacticCombat : CSPlayerStimulation.Combat,
//                    _player, _stimulateDis, _stimulateChance, _stimulateDecay);

//                if (_player._combatTargetPlayer[_player._combatTargetPlayer.Count - 1]._position != _player._position)
//                    _player._direction = _player._combatTargetPlayer[_player._combatTargetPlayer.Count - 1]._position - _player._position;

//                if (Attack(_player._combatTargetPlayer[_player._combatTargetPlayer.Count - 1]))
//                {
//                    //Debug.Log(_player.GetPlayerName() + " clear combatTargetPlayer !");
//                    _player._combatTargetPlayer = new List<CSPlayer>();
//                }
//                else //没打死对手继续把对手添加到_combatTargetPlayer队列 zjq
//                {
//                    _player._combatTargetPlayer.Add(_player._combatTargetPlayer[_player._combatTargetPlayer.Count - 1]);
//                    //Debug.Log(_player.GetPlayerName() + " add combatTargetPlayer " + _player._combatTargetPlayer[_player._combatTargetPlayer.Count - 1].GetPlayerName() + " (in combat)");
//                }
//            }

//            return TaskStatus.Running;
//        }
//    }


//    public void StimulatePlayer(CSPlayerStimulation type, CSPlayer target, float distance, float chance, float decay)
//    {
//        if (_roundTicks == 0) //忽略初始化回合
//        {
//            return;
//        }

//        bool _global = (int)type > 10000;

//        float _dis = float.MaxValue;
//        int _index = -1;
//        for (int i = 0; i < _teamD._players.Length; i++)
//        {
//            if (_teamD._players[i]._playerRoundStat.CurrentHp <= 0)
//                continue;

//            float realDis = Vector2.Distance(_teamD._players[i]._position, target._position);
//            if (realDis <= distance)
//            {
//                if (_global) //TODO 全局刺激会根据情况做出全部回防/部分回防/不回防的反馈,这里只做了全部回防。
//                {
//                    _teamD._players[i].StimulatePlayer(type, target._position, chance - realDis * decay);
//                }
//                else
//                {
//                    if (realDis < _dis) //局部刺激只对最近的一个对象发出
//                    {
//                        _dis = realDis;
//                        _index = i;
//                    }
//                }
//            }
//        }

//        if (_index >= 0)
//        {
//            _teamD._players[_index].StimulatePlayer(type, target._position, chance - _dis * decay);
//        }
//    }

//}