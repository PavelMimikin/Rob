using System.Numerics;

namespace Models.References.Builder;

public class LocationPlotConstructionSlotDescription
{
	public int EntityId { get; }

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public LocationPlotConstructionSlotDescription(int entityId, Vector3 position, Quaternion orientation)
	{
	}
}
