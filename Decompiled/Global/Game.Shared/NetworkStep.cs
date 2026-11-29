namespace Game.Shared;

public enum NetworkStep
{
	None,
	WaitUserData,
	ChangeRegionProcessing,
	ChangeRegionStateProcessing,
	NotInRegion,
	WaitRegionUserData,
	SendingConnectRegionMessage,
	WaitStartMainMenuInput,
	SendingUserJoinPrisonBattleMessage,
	FindRegion,
	FindRealm,
	JoinHub,
	JoinSettlement,
	InBattle,
	InRealmNotInBattle,
	InPrisonNotInBattle,
	NotInPrisonNotInRealm,
	ConnectToRegion,
	WaitFirstStartGameInput
}
