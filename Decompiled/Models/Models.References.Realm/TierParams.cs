using System;
using References.Attributes;

namespace Models.References.Realm;

[BinarySerializable]
public class TierParams
{
	public bool IsEnabled { get; }

	public int SectorSettlementsCount { get; }

	public int ClanBattleBetMinAmount { get; }

	public float LaunderingDirtyCashPerPeriodModifier { get; }

	public bool CanBuySettlement { get; }

	public int SettlementOwnerTaxBonusFrom { get; }

	public int SettlementOwnerTaxBonusTo { get; }

	public float SettlementWithoutOwnerTax { get; }

	public float SettlementWithOwnerTax { get; }

	public float SettlementPurchaseTax { get; }

	public float SectorWithOwnerTax { get; }

	public Func<InventoryItemsPriceDescription> PlotPriceFunc { get; }

	public InventoryItemsPriceDescription PlotPrice => null;

	public Func<InventoryItemsPriceDescription> SettlementPriceFunc { get; }

	public InventoryItemsPriceDescription SettlementPrice => null;

	public Func<InventoryItemsPriceDescription> BuildingPriceForSettlementFunc { get; }

	public InventoryItemsPriceDescription BuildingPriceForSettlement => null;

	public Func<InventoryItemsPriceDescription> BuildingPriceForPlotFunc { get; }

	public InventoryItemsPriceDescription BuildingPriceForPlot => null;

	public Func<InventoryItemsPriceDescription> LocalMovePlotPriceFunc { get; }

	public InventoryItemsPriceDescription LocalMovePlotPrice => null;

	public TierParams(bool isEnabled, int sectorSettlementsCount, int clanBattleBetMinAmount, float launderingDirtyCashPerPeriodModifier, bool canBuySettlement, int settlementOwnerTaxBonusFrom, int settlementOwnerTaxBonusTo, float settlementWithoutOwnerTax, float settlementWithOwnerTax, float settlementPurchaseTax, float sectorWithOwnerTax, Func<InventoryItemsPriceDescription> plotPriceFunc, Func<InventoryItemsPriceDescription> buildingPriceForPlotFunc, Func<InventoryItemsPriceDescription> settlementPriceFunc, Func<InventoryItemsPriceDescription> buildingPriceForSettlementFunc, Func<InventoryItemsPriceDescription> localMovePlotPriceFunc)
	{
	}
}
