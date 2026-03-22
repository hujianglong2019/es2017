
using System;

public enum StrongPeriod{
	NONE = 0, 
	EarlyTerm=1,
	MidTerm=2,
	LateTerm=3
}

public enum EquipmentRes{
	NONE = 0, 
	Low=1,
	Medium=2,
	High=3
}

public enum EMCharacter{
	NONE = 0, 
	Fighters=1,
	Master=2,
	Assassin=3,
	Tank=4,
	Shooter=5,
	Support=6
}

public enum EMMobaSkillType{
	NONE = 0, 
	MeleeAttack=1,
	Dart=2,
	RemotePoke=3,
	Protect=4,
	Common=5
}

public enum EMMobaUnderstandType{
	NONE = 0, 
	MeleeContinuous=1,
	MeleeBurst=2,
	RemotePoke=4,
	Support=8,
	Creeps=16,
	Harry=32,
	HeroCharacter=101,
	HeroSpecified=102
}

public enum EMMobaSkillEffect{
	NONE = 0, 
	SkillEffectAdd=1,
	HeroAttributeAdd=2,
	PlayerAttributeAdd=3,
	AttckCD=4,
	EveryAttckChance=5,
	AttckTimesCD=6,
	LostCreepMoneyChance=7,
	LostCreepExpChance=8,
	LostCreepExpMoneyChance=9,
	RangeAlliesTimesAddAttck=10,
	RangeEnemyTimesReduceAttck=11,
}

public enum EMCombatBuffType{
	NONE = 0, 
	AttractDamage=1,
	OddEvenDamage=2,
	AddDamageToPosition=3,
	Protect=4,
	ProtectPosition=5,
	AddDamage=6,
	IgnoreAttractToPosition=7,
	AddDamageByTick=8
}

public enum EMCombatBuffCondition
{
    NONE = 0,
    StressMoreOrEqual = 1,   //压力不少于
    StressLessOrEqual = 2,   //压力不多于
}

public enum EMMobaBattleOptionEffect
{
    None = 0,
    Fight = 1,
    Escape = 2,
    GiveUp = 3,
    GrabLane = 4,
    FightAndEscape = 5,
    FullOutput = 6,
    CounterAttack = 7
}


