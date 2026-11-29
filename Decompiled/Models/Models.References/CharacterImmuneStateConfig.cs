using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class CharacterImmuneStateConfig
{
	public long Duration { get; }

	public long DurationAfterInterrupt { get; }

	public CharacterImmuneStateConfig(long duration, long durationAfterInterrupt)
	{
	}
}
