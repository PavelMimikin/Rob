namespace Game.Shared
{
	public enum NetworkStep
	{
		None = 0,
		WaitUserData = 1,
		ChangeRegionProcessing = 2,
		ChangeRegionStateProcessing = 3,
		NotInRegion = 4,
		WaitRegionUserData = 5,
		SendingConnectRegionMessage = 6,
		WaitStartMainMenuInput = 7,
		SendingUserJoinPrisonBattleMessage = 8,
		FindRegion = 9,
		FindRealm = 10,
		JoinHub = 11,
		JoinSettlement = 12,
		InBattle = 13,
		InRealmNotInBattle = 14,
		InPrisonNotInBattle = 15,
		NotInPrisonNotInRealm = 16,
		ConnectToRegion = 17,
		WaitFirstStartGameInput = 18
	}
}
