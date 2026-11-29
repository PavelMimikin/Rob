using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.HoldingCell;

[BinarySerializable]
public class HoldingCellEntityDescription : MyEnumItem
{
	public int EntityId { get; }

	public HoldingCellDescription Description { get; }

	public HoldingCellEntityDescription(string id, int index, int entityId, HoldingCellDescription description)
		: base(null, 0)
	{
	}
}
