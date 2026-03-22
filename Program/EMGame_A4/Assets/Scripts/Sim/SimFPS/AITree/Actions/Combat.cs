using UnityEngine;
using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Combat with the enemy.")]
    [TaskCategory("FPS Player Action")]

    public class Combat : BaseAction
    {
        public float _stimulateDis = 20; //刺激范围
        public float _stimulateChance = 1; //刺激概率
        public float _stimulateDecay = 0.05f; //刺激衰减
 
        public override TaskStatus OnUpdate()
        {
            if(_player.GetCurrentTarget()!=null)
            {
                _player._team.StimulatePlayer(_player._tacticDone == CSPlayerTacticState.UnderWay ? CSPlayerStimulation.TacticCombat : CSPlayerStimulation.Combat,
                    _player, _stimulateDis, _stimulateChance, _stimulateDecay);

                CSPlayer targetPlayer = _player.GetCurrentTarget();
                if (targetPlayer._position != _player._position)
                    _player._direction = targetPlayer._position - _player._position;

                if (Attack(targetPlayer))
                {
                    _player._combatTargetPlayer = new List<CSPlayer>();
                }
                else //没打死对手继续把对手添加到_combatTargetPlayer队列 zjq
                {
                    _player._combatTargetPlayer.Add(targetPlayer);
                }
            }

            return TaskStatus.Running;
        }
 
        public bool Attack(CSPlayer p)
        {
            if (p._playerRoundStat.CurrentHp <= 0)
            {
                return true;
            }

            if(_player._playerRoundStat.CurrentHp <= 0)
            {
                return true;
            }

            if(!_player.WeaponCanFire())
            {
                return false;
            }

            bool crit = false;
            List<float> damages = _player.GetDPT(p, ref crit);

            if(CSGameManager.Exists)
                CSGameManager.Instance.PlaySound(CSGameManager.CSSoundType.Shot, _player);

            p.Damage(_player, damages);

            if (p._playerRoundStat.CurrentHp <= 0)
            {
                _player.Killed(p, crit);
                return true;
            }

            return false;
        }

    }
}