using UnityEngine;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("it will return success when find enemy.")]
    [TaskCategory("FPS Player Conditional")]

    public class CanSeeEnemy : BaseConditional
    {
        public override TaskStatus OnUpdate()
        {
            //seek enemy
            if (!_player.IsCombat())
            {
                CSTeam td = _player._team._teamD;

                float minDis = float.MaxValue;

                CSPlayer targetPlayer = null;
                for (int i = 0; i < td._players.Length; i++)
                {
                    if (_player.CanAttack(td._players[i]))
                    {
                        float dis = Vector2.Distance(_player._position, td._players[i]._position);

                        if (minDis > dis)
                        {
                            targetPlayer = td._players[i];
                            minDis = dis;
                        }
                    }
                }

                _player._combatTargetPlayer = new List<CSPlayer>();
                if (targetPlayer != null)
                {
                    _player._combatTargetPlayer.Add(targetPlayer);
                }
            }

            if (_player.GetCurrentTarget()!=null)
                return TaskStatus.Success;

            return TaskStatus.Failure;
        }
    }
}