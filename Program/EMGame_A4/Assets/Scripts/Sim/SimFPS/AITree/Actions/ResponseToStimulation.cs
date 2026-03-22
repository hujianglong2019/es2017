using UnityEngine;
using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Moving always runing,build path,find next position.")]
    [TaskCategory("FPS Player Action")]

    public class ResponseToStimulation : BaseAction
    {
        public SharedVector2 _targetPosition;

        public override TaskStatus OnUpdate()
        {
            if (_player.IsCombat())
                return TaskStatus.Running;

            _targetPosition.Value = _player._simulateTarget;
            if (_player._position == _targetPosition.Value)
            {
                _player._isStimulated = CSStimulationType.None;
            }

            return TaskStatus.Running;
        }

    }
}