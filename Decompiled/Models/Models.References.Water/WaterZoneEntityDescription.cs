using References.Attributes;

namespace Models.References.Water;

[BinarySerializable]
public class WaterZoneEntityDescription
{
	public int EntityId { get; }

	public WaterZoneDescription Description { get; }

	public WaterZoneEntityDescription(int entityId, WaterZoneDescription description)
	{
	}
}
