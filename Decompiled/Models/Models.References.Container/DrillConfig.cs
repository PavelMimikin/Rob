using References.Attributes;

namespace Models.References.Container;

[BinarySerializable]
public class DrillConfig
{
	public long SetDrillTime { get; }

	public long RemoveDrillTime { get; }

	public int RemoveDrillCoinsReward { get; }

	public DrillConfig(long setDrillTime, long removeDrillTime, int removeDrillCoinsReward)
	{
	}
}
