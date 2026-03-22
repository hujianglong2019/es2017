using UnityEngine;
using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Moving always runing,build path,find next position.")]
    [TaskCategory("FPS Player Action")]

    public class Move : BaseAction
    {
        public SharedVector2 _position;
        public SharedVector2 _nextPosition;
        public SharedVector2 _targetPosition;
        public SharedVector2 _direction;
        public SharedBool _bMove;

        protected IList<AStarNode> _path;

        public override TaskStatus OnUpdate()
        {
            _player._isMoving = false;

            if (_player.IsCombat())
            {   
                return TaskStatus.Running;
            }

            if (!_bMove.Value || _position.Value == _targetPosition.Value)
            {
                return TaskStatus.Running;
            }

            _player._isMoving = true;

            _position.Value = _nextPosition.Value;

            BuildPath();

            if (_nextPosition.Value != _position.Value)
                _direction.Value = _nextPosition.Value - _position.Value;

            _player._position = _position.Value;
            _player._nextPosition = _nextPosition.Value;
            _player._direction = _direction.Value;

            return TaskStatus.Running;
        }

        bool BuildPath()
        {
            AStarNode startNode = _player._game._map._aStarUtils.GetNode((int)_position.Value.x, (int)_position.Value.y);
            AStarNode endNode = _player._game._map._aStarUtils.GetNode((int)_targetPosition.Value.x, (int)_targetPosition.Value.y);
            _path = _player._game._map._aStarUtils.FindPath(startNode, endNode);

            if (_path == null)
            {
                Debug.LogError("路径不可达：" + _position.Value.ToString("0F") + "====>" + _targetPosition.Value.ToString("0F"));
                return false;
            }

            if (_path.Count <= 2)
            {
                _nextPosition.Value = _targetPosition.Value;
            }
            else
            {
                _nextPosition.Value = new Vector2(_path[_path.Count - 2].nodeX, _path[_path.Count - 2].nodeY);
            }

            return true;
        }
    }
}