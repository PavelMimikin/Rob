using References.Attributes;

namespace Models.References.Bollard;

[BinarySerializable]
public class BollardConfig
{
	public long UseCooldown { get; }

	public BollardConfig(long useCooldown)
	{
	}
}
