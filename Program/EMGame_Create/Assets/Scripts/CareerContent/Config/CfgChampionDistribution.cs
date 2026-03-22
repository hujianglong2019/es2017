using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
#endif

[CreateAssetMenu(fileName = "CfgChampionDistribution.asset", menuName = "Config/Create CfgChampionDistribution")]
[Serializable]
public class CfgChampionDistribution : ScriptableObject
{
    //public uint ID;

    //public string _summary;

    public int _mapWidth;
    public int _mapHeight;

    public EMGameMobaWarChessState _state;

    public List<CfgChampionDistributionItem> _team1;

    public List<CfgChampionDistributionItem> _team2;

    public CfgChampionDistribution()
    {
        _mapWidth = 12;
        _mapHeight = 7;

        _team1 = new List<CfgChampionDistributionItem>();
        _team2 = new List<CfgChampionDistributionItem>();
        for (int i = 0; i < 5; i++)
        {
            _team1.Add(new CfgChampionDistributionItem(new Position2Int(i, 2)));
            _team2.Add(new CfgChampionDistributionItem(new Position2Int(i, 5)));
        }
    }

    public CfgChampionBuff Clone()
    {
        return (CfgChampionBuff)MemberwiseClone();
    }
}

[Serializable]
public class CfgChampionDistributionItem
{
    public EMGameMobaWarChessPosition _type;
    public Position2Int _position;
    public float _initActValueMin;
    public float _initActValueMax;
    public List<float> _bonusActValue;

    public CfgChampionDistributionItem(Position2Int position)
    {
        _position = position;
        _bonusActValue = new List<float>();
    }
}

public enum EMGameMobaWarChessState
{
    Balance,
    Advantage,
    BigAdvantage,
    SmallAdvantage,
}

public enum EMGameMobaWarChessPosition
{
    None,
    Front,  //前排
    Back,   //后排
    Strike, //突袭
    Disturb,//干扰
    Support,//支援
}