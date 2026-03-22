using UnityEngine;
using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Just hold position when arrived the tactic position.")]
    [TaskCategory("FPS Player Action")]

    public class Hold : BaseAction
    {
        public SharedVector2 _position;
        public SharedVector2 _targetPosition;

        public override TaskStatus OnUpdate()
        {
            if (_position.Value == _targetPosition.Value)
            {
                _player.ChooseHotPoint(); //到达cover时选择朝向热点
                return TaskStatus.Running;
            }
            return TaskStatus.Running;
        }
    }
}