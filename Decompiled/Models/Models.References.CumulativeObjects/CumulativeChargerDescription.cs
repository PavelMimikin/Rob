using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CumulativeObjects;

[BinarySerializable]
public class CumulativeChargerDescription : MyEnumItem
{
	public int CumulativePoints { get; }

	public Func<CumulativeItemDescription> TargetCumulativeItemFunc { get; }

	public CumulativeItemDescription TargetCumulativeItem => null;

	public CumulativeChargerDescription(string id, int index, int cumulativePoints, Func<CumulativeItemDescription> targetCumulativeItemFunc)
		: base(null, 0)
	{
	}
}
