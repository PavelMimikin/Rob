using References.Attributes;

namespace Models.References.Container;

[BinarySerializable]
public class LootTriggerConfig
{
	public int MaxTriggersPerLoot { get; }

	public LootTriggerConfig(int maxTriggersPerLoot)
	{
	}
}
