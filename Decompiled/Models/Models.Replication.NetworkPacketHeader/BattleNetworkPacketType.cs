namespace Models.Replication.NetworkPacketHeader;

public enum BattleNetworkPacketType : byte
{
	Init,
	UpdateDiff,
	UpdateWhole,
	Notification,
	DebugShots,
	PhysicsDebug,
	DelayedResponse,
	AntiCheat,
	WaitForReady
}
