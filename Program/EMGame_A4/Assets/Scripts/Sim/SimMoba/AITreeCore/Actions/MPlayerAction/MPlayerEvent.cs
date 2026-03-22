using UnityEngine;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Event.")]
    [TaskCategory("MobaCorePlayer")]

    public class MPlayerEvent : MPlayerBaseActionCore
    {

        public override void OnAwake()
        {
            base.OnAwake();
        }

        public override void OnStart()
        {
            base.OnStart();
        }

        public override TaskStatus OnUpdate()
        {
            _player._move._bMove = true;
            _player._combatTogether = false;

            if (MobaGame.Instance.EventController.period == MobaEventController.Period.AdvantageDefence)
                return TaskStatus.Running;

            if (_player.mobaEvent._state == MobaEvent.State.Finish)
                return TaskStatus.Running;

            //低于团战血线回家
            if (MobaGame.Instance.EventController.period != MobaEventController.Period.Late)
            {
                if (_player.mobaEvent._type == MobaEventController.EventType.Combat)
                {
                    if (_player.CurrentHp < _player._hp * _player.MinCombatHP)
                    {
                        _player.SafeBackbase();
                        _player._eventReady = false;
                        return TaskStatus.Running;
                    }
                }
                else if (_player.mobaEvent._type == MobaEventController.EventType.Gank)
                {
                    if (_player.mobaEvent._team == _player._side && _player.CurrentHp < _player._hp * _player.MinCombatHP)
                    {
                        _player.SafeBackbase();
                        _player._eventReady = false;
                        return TaskStatus.Running;
                    }
                }
            }

            //后期进攻方人数不够事件人数时不出己方塔
            if (MobaGame.Instance.EventController.InLate)
            {
                if (!_player._eventTogether)
                {
                    List<MobaCorePlayer> players = _player._game._teams[_player._side].GetInEventPlayer();
                    if (_player._game._map.GetAroundPlayers(_player.Position, 3, _player._side, players).Count < players.Count)
                    {
                        _player._move.TargetPosition = _player._game._map.GetLaneFirstLiveTower(_player._side, _player.mobaEvent._lane).Position;
                        _player._eventTogether = true;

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
                    List<MobaCorePlayer> players = _player._game._teams[_player._side].GetInEventPlayer();
                    if (_player._game._map.GetAroundPlayers(_player.Position, 1, _player._side, players).Count >= players.Count)
                    {
                        foreach(var player in players)
                            player._eventTogether = false;
                    }
                    else
                    {
                        _player._move._bMove = true;
                        _player._move.TargetPosition = _player._game._map.GetLaneFirstLiveTower(_player._side, _player.mobaEvent._lane).Position;

                        return TaskStatus.Running;
                    }
                }
            }

            _player._move.TargetPosition = GetTargetPosition();

            if(_player._move.IsOnPosition())
            {
                _player._eventReady = true;
            }
      
            return TaskStatus.Running;
        }

        Vector2 GetTargetPosition()
        {
            Vector2 position = new Vector2(0, 0);

            //对应线路的兵线位置
            if(_player._playerPosition != MobaPlayerPosition.jungle || (_player._playerPosition == MobaPlayerPosition.jungle && _player.mobaEvent._type != MobaEventController.EventType.Gank))
            {
                if(_player.mobaEvent._type == MobaEventController.EventType.Gank && _player._playerPosition == MobaPlayerPosition.mid && _player.mobaEvent._lane != MobaCoreLane.MidLane)
                {
                    if (_player.mobaEvent._lane == MobaCoreLane.TopLane)
                        position = new Vector2(4, 13);
                    else if (_player.mobaEvent._lane == MobaCoreLane.BotLane)
                        position = new Vector2(13, 4);
                }
                else
                    position = _player._game._map._creepManager.GetLaneCreepPosition(_player._side, _player.mobaEvent._lane);
            }
            else //打野gank时到兵线旁边河道等待
            {
                if (_player.mobaEvent._lane == MobaCoreLane.TopLane)
                    position = new Vector2(4, 13);
                else if (_player.mobaEvent._lane == MobaCoreLane.BotLane)
                    position = new Vector2(13, 4);
                else
                {
                    if (_player._move._position.x <= _player._move._position.y)
                        position = new Vector2(8, 9);
                    else
                        position = new Vector2(9, 8);
                }
            }

            return position;
        }
    }
}