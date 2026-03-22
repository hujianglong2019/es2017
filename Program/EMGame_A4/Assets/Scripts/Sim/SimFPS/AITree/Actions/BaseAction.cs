using UnityEngine;
using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("BaseAction")]
    [TaskCategory("FPS Player Action")]

    public class BaseAction : Action
    {
        protected CSPlayer _player;

        public override void OnAwake()
        {
            SharedInt teamSide = (SharedInt)this.Owner.GetVariable("_teamIndex");
            SharedInt position = (SharedInt)this.Owner.GetVariable("_ingamePosition");
            _player = CSGameManager.Instance.GetPlayer(teamSide.Value, position.Value);
        }
    }
}