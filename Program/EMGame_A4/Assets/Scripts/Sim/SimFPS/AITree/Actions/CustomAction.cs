using UnityEngine;
using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("AI will do custom action.")]
    [TaskCategory("FPS Player Action")]

    public class CustomAction : BaseAction
    {
        public SharedVector2 _targetPosition;
 
        public override TaskStatus OnUpdate()
        {
            //if (_player.CurCustomAction == CSPlayerActionType.Hold)
            //    return TaskStatus.Success;

            _targetPosition.Value = _player.GetPlayerAction();

            return TaskStatus.Running;
        }

        public override void OnStart()
        {
            _targetPosition.Value = _player.GetPlayerAction();
        }


    }
}