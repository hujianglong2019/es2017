using UnityEngine;
using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Event Logger.")]
    [TaskCategory("FPS EventLogger")]

    public class EventLogger : BaseAction
    {
        public enum FpsEventType
        {
            tactic,
            kill,
            c4Install,
            c4Defuse,
        }

        public FpsEventType _event;

        public override TaskStatus OnUpdate()
        {
            return TaskStatus.Running;
        }
    }
}