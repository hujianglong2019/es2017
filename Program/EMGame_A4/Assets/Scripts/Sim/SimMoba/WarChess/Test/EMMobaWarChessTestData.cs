using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

[CreateAssetMenu(fileName = "WarChessTestData.asset", menuName = "Test/Create WarChessTestData")]
public class EMMobaWarChessTestData : ScriptableObject
{
    public bool _isPlayerAttack = true;
    public bool _haveTower = false;
#if UNITY_EDITOR
    [ListDrawerSettings(IsReadOnly = true)]
    [PropertyRange(0, 2)]
#endif
    public int[] _topAttitude = new int[2] { 0, 0 };
#if UNITY_EDITOR
    [ListDrawerSettings(IsReadOnly = true)]
    [PropertyRange(0, 2)]
#endif
    public int[] _midAttitude = new int[2] { 0, 0 };
#if UNITY_EDITOR
    [ListDrawerSettings(IsReadOnly = true)]
    [PropertyRange(0, 2)]
#endif
    public int[] _botAttitude = new int[2] { 0, 0 };
    public MobaEventController.EventType _battleTpye = MobaEventController.EventType.Combat;

    public List<EMMobaWarChessTestPlayerData> selfPlayers;
    public List<EMMobaWarChessTestPlayerData> opPlayers;
}
