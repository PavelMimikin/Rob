using Models.References.Interact;
using References.Attributes;

namespace Models.References.Container;

[BinarySerializable]
public class LootConfig
{
	public InteractDescription InteractDescription { get; }

	public long CharacterLootRemoveDelay { get; }

	public int MaxCount { get; }

	public float Height { get; }

	public float Gravity { get; }

	public float AirResistance { get; }

	public LootConfig(InteractDescription interactDescription, long characterLootRemoveDelay, int maxCount, float height, float gravity, float airResistance)
	{
	}
}
