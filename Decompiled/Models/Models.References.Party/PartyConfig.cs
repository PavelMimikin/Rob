using References.Attributes;

namespace Models.References.Party;

[BinarySerializable]
public class PartyConfig
{
	public long InviteTimeout { get; }

	public long ReadyCheckTimeDuration { get; }

	public long ShooterJoinTime { get; }

	public PartyConfig(long inviteTimeout, long readyCheckTimeDuration, long shooterJoinTime)
	{
	}
}
