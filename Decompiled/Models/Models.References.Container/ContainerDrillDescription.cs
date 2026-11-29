using Framework.Replication.EnumItem;
using References.Attributes;

namespace Models.References.Container;

[BinarySerializable]
public class ContainerDrillDescription : EnumItem
{
	public bool CanBeDrilled { get; }

	public long DrillTime { get; }

	public ContainerDrillDescription(string id, int index, bool canBeDrilled, long drillTime)
		: base(null, 0)
	{
	}
}
