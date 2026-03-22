using UnityEngine;
using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("move to the site cover.")]
    [TaskCategory("FPS Player Action")]

    public class MoveToC4Cover : BaseAction
    {
        public SharedVector2 _position;
        public SharedVector2 _targetPosition;

        public override TaskStatus OnUpdate()
        {
            if(_position.Value == _targetPosition.Value)
            {
                _player.ChooseHotPoint(); //到达cover时选择朝向热点
                return TaskStatus.Running;
            }

            //如果人死光，就不需要找cover了。
            //if (_position.Value != _targetPosition.Value && _player._team._kills != 5)
            return TaskStatus.Running;
        }

        public override void OnStart()
        {
 
            CSMapTile c4Side = _player._game._stat._c4InstallSite;

            List<CSMapTile> sideCover = _player._game._map.GetMapTile(c4Side, CSMapTileType.Cover);

            int r = Utility.Random(_player._game._random,0, sideCover.Count);

            _targetPosition.Value = sideCover[r].MapPosition;
        }

    }
}