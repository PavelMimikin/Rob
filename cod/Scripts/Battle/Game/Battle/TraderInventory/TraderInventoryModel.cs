using System.Runtime.CompilerServices;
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

namespace Game.Battle.TraderInventory
{
	public class TraderInventoryModel : IInventoryModel
	{
		[CompilerGenerated]
		private readonly LocationNpcDescription _003CTrader_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryCellsSizeDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TraderSlotsModel _003CTraderSlots_003Ek__BackingField;

		private readonly LocationDescription _locationDescription;

		private readonly BattleModeDescription _battleMode;

		private readonly RegionUserSettlementModel _settlementModel;

		public LocationNpcDescription Trader
		{
			[CompilerGenerated]
			get
			{
				return _003CTrader_003Ek__BackingField;
			}
		}

		public InventoryCellsSizeDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IInventorySlotsModel Slots
		{
			get
			{
				return null;
			}
		}

		public TraderSlotsModel TraderSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CTraderSlots_003Ek__BackingField;
			}
		}

		public int LinesCount
		{
			get
			{
				return 0;
			}
		}

		public int TakeOnlyLinesCount
		{
			get
			{
				return 0;
			}
		}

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
}
