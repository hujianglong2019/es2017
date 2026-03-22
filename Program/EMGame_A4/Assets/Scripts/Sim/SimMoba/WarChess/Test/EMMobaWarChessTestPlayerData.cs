using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

[CreateAssetMenu(fileName = "WarChessTestPlayerData.asset", menuName = "Test/Create WarChessTestPlayerData")]
public class EMMobaWarChessTestPlayerData : ScriptableObject
{
    public EMGameMobaWarChessPosition duty = EMGameMobaWarChessPosition.None;
    public MobaPlayerPosition position;
#if UNITY_EDITOR
    [ListDrawerSettings(IsReadOnly = true)]
#endif
    public float[] ability = new float[5] { 10, 10, 10, 10, 10 };
    public int hero = 1;
    public int heroLevel = 1;
    public EMMobaSkillType skillType;
#if UNITY_EDITOR
    [PropertyRange(0, 5)]
#endif
    public int skillLevel;
    //public CfgCareerTalent skillAttack;
    //public CfgCareerTalent skillEffect;
    public uint skillAttack = 101;
    public uint skillEffect = 0;
    public List<CfgCareerTalent> talents;
}
