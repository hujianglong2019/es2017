using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("move to the place with weapon.")]
    [TaskCategory("FPS Player Action")]
    public class MoveToWeapon : BaseAction
    {
        public SharedVector2 _position;
        public SharedVector2 _targetPosition;
 
        public override TaskStatus OnUpdate()
        {
            return base.OnUpdate();
        }

    }
}
