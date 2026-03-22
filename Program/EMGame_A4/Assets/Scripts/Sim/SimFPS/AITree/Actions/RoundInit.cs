using UnityEngine;
using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("RoundInit init the player stat at every round begin.")]
    [TaskCategory("FPS Player Action")]

    public class RoundInit : BaseAction
    {
        public SharedVector2 _position;
        public SharedVector2 _nextPosition;
        public SharedVector2 _targetPosition;
 
        protected int _currentWaitTime;

        public override TaskStatus OnUpdate()
        {
            _currentWaitTime--;
            if(_currentWaitTime<=0)
                return TaskStatus.Success;
            return TaskStatus.Running;
        }

        public override void OnStart()
        {
            this._position.Value = _player._game._map.GetRandomSpawnTile(_player._team._side, _player._game._random).MapPosition;
            this._nextPosition.Value = this._position.Value;
            this._targetPosition.Value = this._position.Value;

            _player._position = this._position.Value;
            _player._nextPosition = this._nextPosition.Value;

            if (null != _player._playerRender)
                _player._playerRender.RoundInit();

            _currentWaitTime = 1;
        }

    }
}