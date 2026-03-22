using UnityEngine;
using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Moving always runing,build path,find next position.")]
    [TaskCategory("FPS MapEditorPlayer Action")]

    public class MapEditorPlayerMove : Action
    {
        public SharedVector2 _position;
        public SharedVector2 _targetPosition;
        public SharedVector2 _nextPosition;
        public SharedVector2 _direction;

        protected bool _isOnPosition;

        protected IList<AStarNode> _path;
        protected UIFpsMapTacticEditorSettingMapPlayer _player;
        protected CSMap _map;

        public override TaskStatus OnUpdate()
        {
            if (_player._position == _targetPosition.Value)
            {
                return TaskStatus.Running;
            }

            BuildPath();

            if (_nextPosition.Value != _position.Value)
                _direction.Value = _nextPosition.Value - _position.Value;

            _position.Value = _nextPosition.Value;

            if (_position.Value == _targetPosition.Value)
                _isOnPosition = true;
            else _isOnPosition = false;

            _player._position = _position.Value;
            _player._nextPosition = _nextPosition.Value;
            _player._direction = _direction.Value;

            return TaskStatus.Running;
        }

        public override void OnStart()
        {
            _player = this.GetComponent<UIFpsMapTacticEditorSettingMapPlayer>();
            _map = _player._map._map;
        }

        bool BuildPath()
        {
            AStarNode startNode = this._map._aStarUtils.GetNode((int)_position.Value.x, (int)_position.Value.y);
            AStarNode endNode = this._map._aStarUtils.GetNode((int)_targetPosition.Value.x, (int)_targetPosition.Value.y);
            _path = this._map._aStarUtils.FindPath(startNode, endNode);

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