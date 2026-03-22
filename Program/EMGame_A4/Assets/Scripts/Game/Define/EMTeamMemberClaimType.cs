
using System;

public enum EMTeamMemberClaimType{
	NONE = 0, 
	League=1,
	Cup=2,
	Team=3,
	Club=4,
	TeamMember=5,
	PersonalData=6,
	Match=7
}

public enum EMTeamMemberClaimID{
	NONE = 0, 
	TeamNation=1,
	MemberNation=2,
	ClubLevel=3,
	CoachAbility=4,
	MemberAbility=5,
	MemberFans=6,
	DonotLeave=7,
	TeamMatchTimes=8,
	TeamWinMatchTimes=9,
	LeagueRank=10,
	LeagueRankInSeaons=11,
	CupRank=12,
	CupRankInMonths=13,
	ToGetCupRank=14,
	ToGetCupRankTimes=15,
	ToGetKills=16,
	ToGetKillsInDays=17,
	ToGetAssists=18,
	ToGetAssistsInDays=19,
	ToGetMatchTimes=20,
	ToGetMatchTimesInDays=21,
	ToGetWinMatchTimes=22,
	ToGetWinMatchTimesInDays=23,
	ToGetLeagueKDARank=24,
	ToGetLeagueKillRank=25,
	ToGetLeagueAssistRank=26,
	ToGetMatchTimesWithLimitDie=27,
	ToGetMatchTimesWithLimitDieInDays=28,
	LeagueIn=29
}

public enum EMTeamMemberClaimDifficultyType{
	NONE = 0, 
	Low=1,
	Medium=2,
	LittleHigh=3,
	High=4,
	VeryHigh=5,
	ExtremelyHigh=6,
	Limited=7,
	Undefined=8
}


