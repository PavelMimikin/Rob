using References.Attributes;

namespace Models.References.Safe;

[BinarySerializable]
public class CloseSafeDoorConfig
{
	public long CloseSafeTime { get; }

	public int CloseSafeCoinsReward { get; }

	public CloseSafeDoorConfig(long closeSafeTime, int closeSafeCoinsReward)
	{
	}
}
