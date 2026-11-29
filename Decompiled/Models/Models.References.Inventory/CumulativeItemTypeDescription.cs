using Framework.Replication.EnumItem;
using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public class CumulativeItemTypeDescription : EnumItem
{
	public bool RequiresAuthority { get; }

	public CumulativeItemTypeDescription(string id, int index, bool requiresAuthority)
		: base(null, 0)
	{
	}
}
