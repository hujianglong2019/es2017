
using System;

public enum EMGameStyle{
	NONE = 0, 
	Brave=1,
	Lane=2,
	Early=3,
	Late=4,
	Sniper=5
}

public enum EMMobaPlayerStyleCondition{
	NONE = 0, 
	PlayerCountLZX=1,
	PlayerCountGTRX=2,
	PlayerAttributeAGTRBX=4,
	PlayerAttributeALEBX=5,
	AvatarHpGTRX=8,
	AvatarHpLEX=9,
	AvatarOpponentHpGTRX=10,
	AvatarOpponentHpLEX=11,
	AvatarAttributeAGTRBX=12,
	AvatarAttributeALEBX=13,
	InStatusConsume=16,
	InStatusPushingTower=17,
	InStatusDefenseTower=18,
	InStatusLimit=19,
	InStatusConsumeOpponent=22,
	InStatusPushingTowerOpponent=23,
	InStatusDefenseTowerOpponent=24,
	InStatusLimitOpponent=25,
	InPositionOpponent=27,
	InPosition=28,
	InAreaJungle=30,
	InAreaJungleOpponent=31,
	InAreaTower=32,
	InAreaTowerOpponent=33
}

public enum EMMobaPlayerStyleAct{
	NONE = 0, 
	PlayerAttributeAAddX=1,
	PlayerAttributeAAddXToB=2,
	AvatarDamageAddX=4,
	BeKillToBeConsume=5,
	FindBeKillDistanceX=6,
	AvatarDamageAddAXBY=7,
	AvatarLevelAddAXBY=8,
	MissAvatarDamageAddX=9,
	MissOpponentAvatarDamageAddXY=10,
	FansAddX=12,
	PlayerTrainingAttributeAAddX=13,
	PhysiologyRecoverAddX=14,
	PsychologyRecoverAddX=15,
	PhysiologyConsumeAddX=16,
	PsychologyConsumeAddX=17
}

public enum EMMobaPlayerStyle{
	NONE = 0, 
	Brave=1,
	Optimism=2,
	Pessimism=3,
	Commander=4,
	Master=5,
	Creative=6
}

public enum EMMobaPlayerStyleTarget{
	NONE = 0, 
	Player=1,
	PlayerSamePosition=2,
	PlayerSamePositionSelf=3
}

public enum EMCSPlayerBuffType{
	NONE = 0, 
	HitChanceAdd=1,
	FirstHitChanceAdd=2,
	CritChanceAdd=3,
	FirstCritChanceAdd=4,
	ResponseSpeedAdd=5,
	AWPHitChanceAdd=6,
	AWPCritChanceAdd=7,
	CritDamageOnly=101,
	AllDamageReduce=1001,
	NormalDamageReduce=1002,
	CritDamageReduce=1003,
	CritChanceReduce=1004,
	FirstCritChanceReduce=1005,
	HitChanceReduce=1006,
	FirstHitChanceReduce=1007,
	ResponseSpeedReduce=1008,
	Flash=10001,
	FansAddX=100001,
	PlayerTrainingAttributeAAddX=100002,
	PhysiologyRecoverAddX=100003,
	PsychologyRecoverAddX=100004,
	PhysiologyConsumeAddX=100005,
	PsychologyConsumeAddX=100006
}

public enum EMCSPlayerStyleTarget{
	NONE = 0, 
	Player=1,
	PlayerSamePosition=2,
	PlayerSamePositionSelf=3
}

public enum EMCSPlayerStyleCondition{
	NONE = 0, 
	Aways=1,
	InStack=2,
	TargetWithoutArmor=3,
	BehindTarget=4,
	UnderCover=5,
	KillEnemy=6,
	LoseHealth=7,
	InPush=8,
	MoreThanDis=9,
	LessThanDis=10,
	InClutch=11,
	FirstFire=12,
	ScoreBehind=13,
	WithGun=14,
	InForceBuy=15,
	InECO=16,
}


