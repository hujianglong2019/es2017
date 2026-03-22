using System;
using System.Collections.Generic;
using UnityEngine;

public enum StrongPeriod
{
    NONE = 0,
    EarlyTerm = 1,
    MidTerm = 2,
    LateTerm = 3
}

public enum EquipmentRes
{
    NONE = 0,
    Low = 1,
    Medium = 2,
    High = 3
}

public enum EMCharacter
{
    NONE = 0,
    Fighters = 1,
    Master = 2,
    Assassin = 3,
    Tank = 4,
    Shooter = 5,
    Support = 6
}

public enum EMMobaSkillType
{
    NONE = 0,
    MeleeAttack = 1,
    Dart = 2,
    RemotePoke = 3,
    Protect = 4,
    Common = 5
}

public enum EMCombatBuffType
{
    NONE = 0,
    AttractDamage = 1,
    OddEvenDamage = 2,
    AddDamageToPosition = 3,
    Protect = 4,
    ProtectPosition = 5,
    AddDamage = 6,
    IgnoreAttractToPosition = 7,
    AddDamageByTick = 8
}

public enum EMCombatBuffCondition
{
    NONE    = 0,
    StressMoreOrEqual = 1,   //压力不少于
    StressLessOrEqual = 2,   //压力不多于
}

public enum EMCupCompetitionSystem
{
    NONE = 0,
    BO1 = 1,
    BO2 = 2,
    BO3 = 3,
    BO5 = 5
}

public enum EMGamePositionMoba
{
    Top,
    Jungle,
    Mid,
    Adc,
    Support
}

public enum EMGameAblilityMoba
{
    NONE = 0,
    solo = 1,
    teamfight = 2,
    farm = 3,
    consciousness = 4,
    judgement = 5,
    other = 6
}