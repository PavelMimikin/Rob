using References.Attributes;

namespace Models.References.Surrender;

[BinarySerializable]
public class SurrenderCommandConfig
{
	public long CooldownTime { get; }

	public long ScreamTime { get; }

	public SurrenderCommandConfig(long cooldownTime, long screamTime)
	{
	}
}
