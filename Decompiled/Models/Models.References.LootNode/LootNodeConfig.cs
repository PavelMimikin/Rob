using References.Attributes;

namespace Models.References.LootNode;

[BinarySerializable]
public class LootNodeConfig
{
	public int MaxSteps { get; }

	public long TakeTime { get; }

	public long UnlockTime { get; }

	public LootNodeConfig(int maxSteps, long takeTime, long unlockTime)
	{
	}
}
