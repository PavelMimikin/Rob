using System;
using References.Attributes;

namespace Models.References.Realm;

[BinarySerializable]
public class TierWithParams
{
	public Func<TierDescription> TierFunc { get; }

	public TierDescription Tier => null;

	public TierParams TierParams { get; }

	public TierWithParams(Func<TierDescription> tierFunc, TierParams tierParams)
	{
	}

	public static TierWithParams New(TierDescription tier, bool isEnabled, int sectorSettlementsCount, int clanBattleBetMinAmount, float launderingDirtyCashPerPeriodModifier, bool canBuySettlement, (int From, int To) settlementOwnerTaxBonus, float settlementWithoutOwnerTax, float settlementWithOwnerTax, float settlementPurchaseTax, float sectorWithOwnerTax, InventoryItemsPriceDescription plotPrice, InventoryItemsPriceDescription buildingPriceForPlot, InventoryItemsPriceDescription settlementPrice, InventoryItemsPriceDescription buildingPriceForSettlement, InventoryItemsPriceDescription localMovePlotPrice)
	{
		return null;
	}
}
