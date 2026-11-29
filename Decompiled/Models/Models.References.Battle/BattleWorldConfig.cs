using References.Attributes;

namespace Models.References.Battle;

[BinarySerializable]
public class BattleWorldConfig
{
	public long DeadCharacterLeaveDelay { get; }

	public long ArrestFinishedCharacterLeaveDelay { get; }

	public long DeadCharacterRespawnDelay { get; }

	public int SnapshotsHistorySize { get; }

	public BattleWorldConfig(long deadCharacterLeaveDelay, long arrestFinishedCharacterLeaveDelay, long deadCharacterRespawnDelay, int snapshotsHistorySize)
	{
	}
}
