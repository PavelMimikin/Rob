using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Models.LocationBounds;

namespace Models.Data.MapVisibleEntity;

public class MapVisibleEntityData : CompositeData
{
	public IPrimitiveData<int> X { get; }

	public IPrimitiveData<int> Z { get; }

	public IPrimitiveData<int> EntityId { get; }

	public MapVisibleEntityData(LocationBoundsModel locationBoundsModel)
	{
	}
}
