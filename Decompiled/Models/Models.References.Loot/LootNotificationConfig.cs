using References.Attributes;

namespace Models.References.Loot;

[BinarySerializable]
public class LootNotificationConfig
{
	public int MaxCount { get; }

	public LootNotificationConfig(int maxCount)
	{
	}
}
