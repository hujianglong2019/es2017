using UnityEngine;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("AI化身 击杀行为")]
    [TaskCategory("MobaCorePlayer")]

    public class MPlayerCombatCore : MPlayerBaseActionCore
    {
        protected int _protectTimes;
        protected int _limitTimes;

        public override void OnStart()
        {
            _protectTimes = 0;
            if (_player._playerPosition == MobaPlayerPosition.top || _player._playerPosition == MobaPlayerPosition.support)
            {
                _protectTimes = 1;
            }

            _limitTimes = 0;
            if (_player._playerPosition == MobaPlayerPosition.top || _player._playerPosition == MobaPlayerPosition.support || _player._playerPosition == MobaPlayerPosition.jungle)
            {
                _limitTimes = 1;
            }
        }

        public override TaskStatus OnUpdate()
        {
            if (_player.WantToEscape() && _player.TryToEscape()) //是否想逃
            {
                if(_player.EscapeFlash())
                    return TaskStatus.Success;
            }

            _player._move.TargetPosition = _player.CombatPosition;
            _player._move._bMove = true;
            _player.Attack();

            #region Protect
            ////protect top or support protect the adc and mid
            //List<MobaCorePlayer> players = new List<MobaCorePlayer>();
            //foreach (var p in MobaGame.Instance._teams[_player._side]._players)
            //{
            //    if (p != _player && p.Position == _player.Position && p.bCombat && p.CurrentHp > 0)
            //    {
            //        if (p._playerPosition == MobaPlayerPosition.adc || p._playerPosition == MobaPlayerPosition.mid)
            //        {
            //            players.Add(p);
            //        }
            //    }
            //}

            //if (players.Count > 0 && _protectTimes > 0)
            //{
            //    _protectTimes--;
            //    _player.Protect(players);
            //}

            #endregion

            #region Limit
            //List<MobaCorePlayer> enemys = new List<MobaCorePlayer>();
            //foreach (var p in MobaGame.Instance._teams[_player._sideD]._players)
            //{
            //    //被保护
            //    if (p._protectTimes > 0)
            //        continue;

            //    if (p.Position == _player.Position && p.bCombat && p.CurrentHp > 0)
            //    {
            //        float limitFactor = _player.GetPlayerAttribute(EMGameAblilityMoba.limitabilitymoba) - p.GetPlayerAttribute(EMGameAblilityMoba.teamfightmoba);
            //        limitFactor = limitFactor * 3.5f;

            //        if (MobaGame.Instance.Random(0, 100) < limitFactor)
            //            enemys.Add(p);
            //    }
            //}

            //if (enemys.Count > 0 && _limitTimes > 0)
            //{
            //    _limitTimes--;
            //    _player.Limit(enemys);
            //}
            #endregion

            return TaskStatus.Running;
        }

       
    }
}