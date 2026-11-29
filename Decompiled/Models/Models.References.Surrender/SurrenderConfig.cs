using References.Attributes;

namespace Models.References.Surrender;

[BinarySerializable]
public class SurrenderConfig
{
	public long EnterTime { get; }

	public long CooldownTime { get; }

	public SurrenderConfig(long enterTime, long cooldownTime)
	{
	}
}
