using UnityEngine;
using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("AI will do Save Gun action.")]
    [TaskCategory("FPS Player Action")]

    public class SaveGun : BaseAction
    {
        public SharedVector2 _targetPosition;
 
        public override TaskStatus OnUpdate()
        {
            return TaskStatus.Running;
        }

        public override void OnStart()
        {
            _targetPosition.Value = _player._game._map.GetRandomSpawnTile(CSTeamSide.T, _player._game._random).MapPosition;
        }

    }
}