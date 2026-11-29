using System.Collections.Generic;
using Models.MathUtils;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Bollard;

[BinarySerializable]
public class LocationBollardDescription : MyEnumItem
{
	public int EntityId { get; }

	public int KinematicObjectsControllerEntityId { get; }

	public IReadOnlyList<OBB> Region { get; }

	public LocationBollardDescription(string id, int index, int entityId, int kinematicObjectsControllerEntityId, IReadOnlyList<OBB> region)
		: base(null, 0)
	{
	}
}
