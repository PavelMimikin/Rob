using System.Numerics;

namespace Models.References.Plot;

public class LocationVehicleSlotDescription<T>
{
	public int EntityId { get; }

	public T SlotDescription { get; }

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public float InitialDirtyLevel { get; }

	public LocationVehicleSlotDescription(int entityId, T slotDescription, Vector3 position, Quaternion orientation, float initialDirtyLevel)
	{
	}
}
