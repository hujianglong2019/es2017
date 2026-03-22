using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
#endif

[CreateAssetMenu(fileName = "CfgChampionObstacle.asset", menuName = "Config/Create CfgChampionObstacle")]
[Serializable]
public class CfgChampionObstacle : ScriptableObject
{
    //随机权重
    public float _weight = 1;

    //水平翻转（随机）
    public bool _canFlipHorizontal = true;

    public int _mapWidth;
    public int _mapHeight;

    public List<CfgChampionObstacleItem> _obstacles;

    public CfgChampionObstacle Clone()
    {
        return (CfgChampionObstacle)MemberwiseClone();
    }
}

[Serializable]
public class CfgChampionObstacleItem
{
    //随机放置，优先放置固定障碍
    public bool _randomPlace = false;
    //随机放置个数
    public int _randomPlaceCountMin;
    public int _randomPlaceCountMax;

    //是否是战场的边界
    public bool _isBorder = false;

    public List<Position2Int> _positions;
}
