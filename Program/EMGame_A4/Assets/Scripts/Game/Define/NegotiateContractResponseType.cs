
using System;

public enum NegotiateContractResponseType{
	NONE = 0, 
	Interested=1,
	Success=2,
        Failed=3,
	NotClaim=100,
	NoPatience=101,
	WontRenewContract=102,
	WontRenewContractTooEarly=103,
	WontRenewContractDiscontentEmotion=104,
	FinancePoor=105,
	JustStartedANewContract=106,
	CanceledNegotiation=1000,
	JustBeenFiredByPlayer=1001,
    ClubInterested=10001,
    ClubNotClaim=10101,
    CupPointsShortage=10102,
    ClubMoneyShortage=10103

}


