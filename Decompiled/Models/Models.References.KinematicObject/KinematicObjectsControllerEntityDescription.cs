using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.KinematicObject;

[BinarySerializable]
public class KinematicObjectsControllerEntityDescription : MyEnumItem
{
	public int EntityId { get; }

	public KinematicObjectsControllerDescription Description { get; }

	public KinematicObjectsControllerEntityDescription(string id, int index, int entityId, KinematicObjectsControllerDescription description)
		: base(null, 0)
	{
	}
}
