using System.Numerics;

namespace Models.References.Storage;

public class PlotStorageDescription
{
	public StorageSlotDescription SlotDescription { get; }

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public PlotStorageDescription(StorageSlotDescription slotDescription, Vector3 position, Quaternion orientation)
	{
	}
}
