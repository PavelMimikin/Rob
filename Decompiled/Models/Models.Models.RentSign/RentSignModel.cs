using Models.References.Location;

namespace Models.Models.RentSign;

public class RentSignModel
{
	public int EntityId { get; }

	public RentSignInitializeModel InitializeModel { get; }

	public RentSignDestroyModel DestroyModel { get; }

	public RentSignModel(int entityId, OrientedPoint spotPoint)
	{
	}
}
