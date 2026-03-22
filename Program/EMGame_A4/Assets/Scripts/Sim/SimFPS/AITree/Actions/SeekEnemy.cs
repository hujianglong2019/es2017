using UnityEngine;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("this action will return Success when find enemy to attck! ")]
    [TaskCategory("FPS Player Action")]

    public class SeekEnemy : BaseAction
    {
        public override TaskStatus OnUpdate()
        {
            return TaskStatus.Running;
        }
    }
}