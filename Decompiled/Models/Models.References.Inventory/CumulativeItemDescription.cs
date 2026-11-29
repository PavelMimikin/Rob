using System;
using Models.References.RobberAuthority;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public class CumulativeItemDescription : MyEnumItem
{
	public Func<CumulativeItemTypeDescription> TypeFunc { get; }

	public CumulativeItemTypeDescription Type => null;

	public int MaxPointsAmount { get; }

	public Func<InventoryItemDescription> ItemForConversionFunc { get; }

	public InventoryItemDescription ItemForConversion => null;

	public Func<RobberAuthorityLevelDescription> RequiredAuthorityLevelFunc { get; }

	public RobberAuthorityLevelDescription RequiredAuthorityLevel => null;

	public CumulativeItemDescription(string id, int index, Func<CumulativeItemTypeDescription> typeFunc, int maxPointsAmount, Func<InventoryItemDescription> itemForConversionFunc, Func<RobberAuthorityLevelDescription> requiredAuthorityLevelFunc)
		: base(null, 0)
	{
	}
}
