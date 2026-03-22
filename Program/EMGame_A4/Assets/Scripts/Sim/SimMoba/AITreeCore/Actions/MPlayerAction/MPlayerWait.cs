using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Wait")]
    [TaskCategory("MobaCorePlayer")]

    public class MPlayerWaitCore : MPlayerBaseActionCore
    {
        public override TaskStatus OnUpdate()
        {
            return TaskStatus.Running;
        }
    }
}