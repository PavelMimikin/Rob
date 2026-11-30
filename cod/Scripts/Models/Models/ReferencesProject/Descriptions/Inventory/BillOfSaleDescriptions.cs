using System;
using Framework.Replication.Enum;
using Models.References.Inventory;
using Models.References.Realm;

namespace Models.ReferencesProject.Descriptions.Inventory
{
	public static class BillOfSaleDescriptions
	{
		private static readonly Enum<BillOfSaleDescription> _enum;

		public static readonly BillOfSaleDescription PlotBillOfSaleTier1;

		public static readonly BillOfSaleDescription PlotBillOfSaleTier2;

		public static readonly BillOfSaleDescription PlotBillOfSaleTier3;

		public static readonly BillOfSaleDescription SettlementBillOfSale;

		public static ReadOnlyEnum<BillOfSaleDescription> Enum
		{
			get
			{
				return null;
			}
		}

		private static BillOfSaleDescription New(string id, BillOfSaleType type, Func<TierDescription> tierFunc)
		{
			return null;
		}
	}
}
