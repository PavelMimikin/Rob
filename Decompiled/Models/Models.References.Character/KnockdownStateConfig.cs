using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class KnockdownStateConfig
{
	public long EnterStateDuration { get; }

	public long IdleStateDuration { get; }

	public long LeaveStateDuration { get; }

	public long TotalDuration { get; }

	public KnockdownStateConfig(long enterStateDuration, long idleStateDuration, long leaveStateDuration)
	{
	}
}
