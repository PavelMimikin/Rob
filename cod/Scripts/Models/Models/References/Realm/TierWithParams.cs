using System;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class TierWithParams
	{
		[CompilerGenerated]
		private readonly Func<TierDescription> _003CTierFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TierParams _003CTierParams_003Ek__BackingField;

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

		public TierParams TierParams
		{
			[CompilerGenerated]
			get
			{
				return _003CTierParams_003Ek__BackingField;
			}
		}

		public TierWithParams(Func<TierDescription> tierFunc, TierParams tierParams)
		{
		}

		public static TierWithParams New(TierDescription tier, bool isEnabled, int sectorSettlementsCount, int clanBattleBetMinAmount, float launderingDirtyCashPerPeriodModifier, bool canBuySettlement, [TupleElementNames(new string[] { "From", "To" })] ValueTuple<int, int> settlementOwnerTaxBonus, float settlementWithoutOwnerTax, float settlementWithOwnerTax, float settlementPurchaseTax, float sectorWithOwnerTax, InventoryItemsPriceDescription plotPrice, InventoryItemsPriceDescription buildingPriceForPlot, InventoryItemsPriceDescription settlementPrice, InventoryItemsPriceDescription buildingPriceForSettlement, InventoryItemsPriceDescription localMovePlotPrice)
		{
			return null;
		}
	}
}
