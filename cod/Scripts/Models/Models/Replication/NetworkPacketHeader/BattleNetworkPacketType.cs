namespace Models.Replication.NetworkPacketHeader
{
	public enum BattleNetworkPacketType : byte
	{
		Init = 0,
		UpdateDiff = 1,
		UpdateWhole = 2,
		Notification = 3,
		DebugShots = 4,
		PhysicsDebug = 5,
		DelayedResponse = 6,
		AntiCheat = 7,
		WaitForReady = 8
	}
}
