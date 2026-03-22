using UnityEngine;
using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Aim always runing.")]
    [TaskCategory("FPS Player Action")]

    ///AI 的行动中的瞄准行为，TODO
    public class Aim : BaseAction
    {
        public SharedVector2 _position;
        public SharedVector2 _nextPosition;
        public SharedVector2 _targetPosition;

        public SharedVector2 _direction;

        protected bool _isOnPosition;
 
        public override TaskStatus OnUpdate()
        {
            _player._direction = _nextPosition.Value;
            return TaskStatus.Running;
        }

    }
}