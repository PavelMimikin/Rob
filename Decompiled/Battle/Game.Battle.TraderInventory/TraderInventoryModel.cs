using Models.Data;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.Models.InventorySlotsModel;
using Models.Models.Realm;
using Models.Models.RegionUserSettlement;
using Models.References;
using Models.References.Inventory;
using Models.References.Location;
using Models.References.Location.LocationTraders;

namespace Game.Battle.TraderInventory;

public class TraderInventoryModel : IInventoryModel
{
	private readonly LocationDescription _locationDescription;

	private readonly BattleModeDescription _battleMode;

	private readonly RegionUserSettlementModel _settlementModel;

	public LocationNpcDescription Trader { get; }

	public InventoryCellsSizeDescription Description { get; }

	public IInventorySlotsModel Slots => null;

	public TraderSlotsModel TraderSlots { get; }

	public int LinesCount => 0;

	public int TakeOnlyLinesCount => 0;

	public TraderInventoryModel(InventoryData data, LocationNpcDescription trader, LocationDescription locationDescription, BattleModeDescription battleMode, RegionUserSettlementModel settlementModel)
	{
	}

	public bool TryGetSlot(InventorySlotDescription slot, out IInventorySlotModel slotModel)
	{
		slotModel = null;
		return false;
	}

	public bool CanBuyItemOnLocation(BuyItemSlotModel buyItemSlotModel, RealmVersion realmVersion)
	{
		return false;
	}

	public BuyItemSlotModel GetBuyItem(InventorySlotDescription slot)
	{
		return null;
	}
}
