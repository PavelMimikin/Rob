using System;
using System.Runtime.CompilerServices;
using Models.References.Realm;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class BillOfSaleDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly BillOfSaleType _003CBillType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<TierDescription> _003CTierFunc_003Ek__BackingField;

		public BillOfSaleType BillType
		{
			[CompilerGenerated]
			get
			{
				return _003CBillType_003Ek__BackingField;
			}
		}

		public Func<TierDescription> TierFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTierFunc_003Ek__BackingField;
			}
		}

		public TierDescription Tier
		{
			get
			{
				return null;
			}
		}

		public bool IsPlotBillOfSale
		{
			get
			{
				return false;
			}
		}

		public bool IsSettlementBillOfSale
		{
			get
			{
				return false;
			}
		}

		public BillOfSaleDescription(string id, int index, BillOfSaleType billType, Func<TierDescription> tierFunc)
			: base(null, 0)
		{
		}
	}
}
