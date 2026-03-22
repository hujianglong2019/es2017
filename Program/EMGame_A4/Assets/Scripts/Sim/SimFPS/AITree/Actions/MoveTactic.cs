using UnityEngine;
using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Do team tactic,set the player next target position.")]
    [TaskCategory("FPS Player Action")]

    public class MoveTactic : BaseAction
    {
        public SharedVector2 _position;
        public SharedVector2 _targetPosition;
        public SharedVector2 _direction;
        public SharedBool _bMove;
        public bool _isOnPosition = true;

        //tactic
        public int _actionIndex = 0;
        public TacticsAction _currentAction;
        public int _currentActionTime;

        public override TaskStatus OnUpdate()
        {
            //terminated by outside
            if (_player._tacticDone == CSPlayerTacticState.Done)
                return TaskStatus.Success;

            _bMove.Value = true;

            if (_position.Value == _targetPosition.Value)
                _isOnPosition = true;
            else _isOnPosition = false;

            //only on the poistion will do the waittime or actions.
            if (!_isOnPosition)
                return TaskStatus.Running;

            CSTeamTactic tactic = _player._team._currentTactic;

            //1.到位置后立即执行 投掷闪烟弹
            if(_currentAction!=null && _currentActionTime ==0)
            {
                if (_currentAction._action == TacticsAction.ActionType.throwFlash)
                {
                    //投掷闪光弹
                    if (_player.RemoveWeaponItem(EMWeapon.Flashbang))
                        _player.MissileThrow(_currentAction._action, new Vector2(_currentAction._params[0], _currentAction._params[1]), 0, 0);
                }

                if (_currentAction._action == TacticsAction.ActionType.throwGrenade)
                {
                    //投掷手雷
                    if (_player.RemoveWeaponItem(EMWeapon.HighExplosiveGrenade))
                    {
                        //float damage = 90 * Utility.Random(_player._game._random,_player._playerAbilityData.grenadeability / 100, 1); //90*rand（道具/100,1）
                        _player.MissileThrow(_currentAction._action, new Vector2(_currentAction._params[0], _currentAction._params[1]), 0, 0);
                    }
                }

                if (_currentAction._action == TacticsAction.ActionType.throwSmoke)
                {
                    //投掷烟雾弹
                    if (_player.RemoveWeaponItem(EMWeapon.SmokeGrenade))
                    {
                        _player.MissileThrow(_currentAction._action, new Vector2(_currentAction._params[0], _currentAction._params[1]), 0, 0);
                    }
                }
            }

            _currentActionTime++;

            //2当前无战术行为，或者行为结束
            if (_currentAction == null || ( _currentAction != null && _currentActionTime > _currentAction._waitTickTime))
            {
                _currentActionTime = 0;

                if (_currentAction != null && _currentAction._action == TacticsAction.ActionType.aim)
                {
                    _direction.Value = new Vector2(_currentAction._params[0], _currentAction._params[1]) - _position.Value;
                    _player._direction = _direction.Value;
                }

                //战术执行结束
                if (_actionIndex >= tactic.GetPlayerActionGroup(_player._index)._actions.Count)
                {
                    _player._tacticDone = CSPlayerTacticState.Done;
                    return TaskStatus.Success;
                }

                //执行下一个战术行为
                TacticsActionGroup _actionList = tactic.GetPlayerActionGroup(_player._index);

                _currentAction = _actionList._actions[_actionIndex];
                if (_currentAction != null)
                    _targetPosition.Value = _currentAction._targetPosition;

                _actionIndex++;

            }
            //hold in the position do the action
            else if(_currentAction != null && _currentActionTime <= _currentAction._waitTickTime)
            {
                if(_currentAction._action == TacticsAction.ActionType.aim)
                {
                    _direction.Value = new Vector2(_currentAction._params[0], _currentAction._params[1])- _position.Value;
                    _player._direction = _direction.Value;
                }
            }
         
            return TaskStatus.Running;
        }

        public override void OnStart()
        {
            _actionIndex = 0;
            _currentActionTime = 0;
            _currentAction = null;
        }

    }
}