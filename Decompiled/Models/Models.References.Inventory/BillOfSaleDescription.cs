using System;
using Models.References.Realm;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public class BillOfSaleDescription : MyEnumItem
{
	public BillOfSaleType BillType { get; }

	public Func<TierDescription> TierFunc { get; }

	public TierDescription Tier => null;

	public bool IsPlotBillOfSale => false;

	public bool IsSettlementBillOfSale => false;

	public BillOfSaleDescription(string id, int index, BillOfSaleType billType, Func<TierDescription> tierFunc)
		: base(null, 0)
	{
	}
}
