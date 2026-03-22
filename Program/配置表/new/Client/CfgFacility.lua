--[[
	设施配置表 
	
	
	
	
]]







CfgFacility={
	[1]={
		facilityLevel=1,
		name="",
		room={1,2,3},
		cost1=0,
		cost2=0

	}
}

CfgFacilityRoom={
	[1]={
		id=1,
		name="training",
		description="sent.room2desc"

	},
	[2]={
		id=2,
		name="bedroom",
		description="sent.room1desc"

	},
	[3]={
		id=3,
		name="Multifunctional room",
		description="sent.room1desc"

	}
}

CfgFacilityRoomEquipment={
	[1]={
		id=1,
		name="word.runningmachine1",
		description="sent.runningmachinedecs1",
		level=1,
		cost1=3,
		cost2=100,
		unlockItem={1},
		requireItem={1}

	},
	[2]={
		id=2,
		name="word.runningmachine2",
		description="sent.runningmachinedecs2",
		level=2,
		cost1=3,
		cost2=100,
		unlockItem={1},
		requireItem={1}

	},
	[3]={
		id=3,
		name="word.runningmachine3",
		description="sent.runningmachinedecs3",
		level=3,
		cost1=3,
		cost2=100,
		unlockItem={1},
		requireItem={1}

	}
}

CfgUnlockItem={
	[1]={
		id=1,
		description="sent.runningmachinedecs1"

	},
	[2]={
		id=2,
		description="sent.runningmachinedecs2"

	},
	[3]={
		id=3,
		description="sent.runningmachinedecs3"

	}
}

CfgRequireItem={
	[1]={
		id=1,
		description="sent.runningmachinedecs1"

	},
	[2]={
		id=2,
		description="sent.runningmachinedecs2"

	},
	[3]={
		id=3,
		description="sent.runningmachinedecs3"

	}
}


