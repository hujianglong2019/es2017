
using System;

public enum EMCupType{
	NONE = 0, 
	MINI=1,
	AREA=2,
	IC=3,
	WORLD=4
}

public enum EMCupCompetitionType{
	NONE = 0, 
	RoundRobinBO2=1,
	RoundRobin=2,
	KnockOut=3,
	DET=4,
	TIDET=5
}

public enum EMCupCompetitionSystem{
	NONE = 0, 
	BO1=1,
	BO2=2,
	BO3=3,
	BO5=5
}

public enum EMEmailCupConditionEnum{
	NONE = 0, 
	None=1,
	IsWorldCup=2,
	IsICCup=3,
	IsAERACup=4,
	IsMINICup=5,
	IsFristInCup=6,
	IsNotFristInCup=7,
	HasHighLeagueLevelEnemyTeam=8,
	IsAllLowLeagueLevelEnemyTeam=9,
	HasHighLeaguePositionEnemyTeam=10,
	NoHighLeaguePositionEnemyTeam=11,
	NotWorldCup_NotChampion=12,
	NotWorldCup_IsChampion=13,
	IsWorldCup_IsChampion=14,
	IsWorldCup_ReusltGood=15,
	IsWorldCup_ReusltBad=16,
	NotFristInCup_ReusltWorseThenLast=17,
	NotFristInCup_ReusltBetterThenLast=18,
	NotFristInCup_ReusltEqualLast=19,
	NotFristInCup_IsChampion=20,
	ReusltIsChampion=21,
	ReusltNotChampion=22
}

public enum EMLeagueType{
	NONE = 0, 
	AmateurLeague=1,
	ChallengerLeague=2,
	MajorLeague=3,
	SuperLeague=4,
}


