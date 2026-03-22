using UnityEngine;
using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("move away from boom site when boom will explode.")]
    [TaskCategory("FPS Player Action")]

    public class MoveAwaySite : BaseAction
    {
        public SharedVector2 _position;
        public SharedVector2 _targetPosition;
        public bool _isOnPosition = true;

        public override TaskStatus OnUpdate()
        {
            if (_position.Value == _targetPosition.Value)
            {
                _player.ChooseHotPoint(); //到达cover时选择朝向热点

                if (Vector2.Distance(_player._position, _player._game._stat._c4InstallSite.MapPosition) < 10)
                {
                    //选手能看到的安全区域
                    CSMapTile playerMapTile = CSGameManager.Instance._game._map._mapTiles[(int)_player._position.x, (int)_player._position.y];

                    Vector2 c4Position = _player._game._stat._c4InstallSite.MapPosition;

                    List<Vector2> savePostion = new List<Vector2>();
                    float maxDis = float.MinValue;
                    CSMapTile maxPosition = null;
                    foreach (var itemPos in playerMapTile._visible)
                    {
                        float dis = Vector2.Distance(itemPos, c4Position);
                        if(dis>10)
                            savePostion.Add(itemPos);

                        if(dis> maxDis)
                        {
                            maxDis = dis;
                            maxPosition = CSGameManager.Instance._game._map._mapTiles[(int)itemPos.x, (int)itemPos.y];
                        }
                    }

                    //savePostion.Sort((x, y) => Vector2.Distance(y, c4Position).CompareTo(Vector2.Distance(x, c4Position)));

                    //往最近的跑
                    float minDis = float.MaxValue;
                    foreach (var itemPos in savePostion)
                    {
                        float dis = Vector2.Distance(itemPos, playerMapTile.MapPosition);
                        if (dis < minDis)
                        {
                            minDis = dis;
                            _targetPosition.Value = itemPos;
                        }
                    }

                    //无安全距离-往最近的跑
                    if (savePostion.Count==0)
                    {
                        _targetPosition.Value = maxPosition.MapPosition;
                    }
                }
            }
            return TaskStatus.Running;
        }

        //public override void OnStart()
        //{
        //    if (Vector2.Distance(_player._position, _player._game._stat._c4InstallSite.MapPosition) > 10)
        //    {
        //        return;
        //    }

        //    List<Vector2> targets = new List<Vector2>();
        //    if(_player._game._stat._c4InstallSite._name == CSMapTileName.ASide)
        //    {
        //        List<CSMapTile> c4Site = _player._game._map.GetMapTile(CSMapTileName.BSide);
        //        targets.Add(c4Site[0].MapPosition);
        //    }
        //    else if (_player._game._stat._c4InstallSite._name == CSMapTileName.BSide)
        //    {
        //        List<CSMapTile> c4Site = _player._game._map.GetMapTile(CSMapTileName.ASide);
        //        targets.Add(c4Site[0].MapPosition);
        //    }

        //    targets.Add(_player._game._map.GetRandomSpawnTile(CSTeamSide.T, _player._game._random).MapPosition);
        //    targets.Add(_player._game._map.GetRandomSpawnTile(CSTeamSide.CT, _player._game._random).MapPosition);


        //    float minDis = float.MaxValue;
        //    Vector2 targetPos = targets[0];
        //    for(int i=0;i< targets.Count;i++)
        //    {
        //        float dis = Vector2.Distance(_player._position, targets[i]);
        //        if(minDis>dis)
        //        {
        //            minDis = dis;
        //            targetPos = targets[i];
        //        }
        //    }

        //    _targetPosition.Value = targetPos;
        //}
 
    }
}