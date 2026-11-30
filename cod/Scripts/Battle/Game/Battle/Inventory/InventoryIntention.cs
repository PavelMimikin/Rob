using System;
using System.Collections.Generic;
using Core;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.Builder;
using Game.Battle.CarUpgrades;
using Game.Battle.CollectionDialog;
using Game.Battle.DirtyCash;
using Game.Battle.EntityModel.VehicleBench;
using Game.Battle.Inventory.DummyInventory;
using Game.Battle.ShopSplit;
using Game.Battle.TraderInventory;
using Game.Global;
using Models.Inventory.ItemActionModel;
using Models.Inventory.ItemActionsController;
using Models.Inventory.PickupLootObject;
using Models.Messages.Inventory.Take;
using Models.Models.BattleCharacter;
using Models.Models.CarUpgradesHolderModel;
using Models.Models.CarUpgradesSlots;
using Models.Models.CharacterCargo;
using Models.Models.EquipAmmoModel;
using Models.Models.EquipSlotModel;
using Models.Models.EquipSlotsModel;
using Models.Models.InventoryItemModel;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.Models.PlotBuildingDefenseBlockModuleAdapter;
using Models.Models.PocketsModel;
using Models.Models.Realm;
using Models.Models.RegionUserSettlement;
using Models.Models.SettlementBonus;
using Models.Models.WorldEntities;
using Models.References;
using Models.References.Car;
using Models.References.Car.Upgrades;
using Models.References.Collection;
using Models.References.DefenseBlock;
using Models.References.Inventory;
using Models.References.Location;
using Models.References.Location.LocationTraders;
using Models.References.LootObject;
using Models.References.Trader;
using Models.Utils.Adapters.CarUpgradeAdapter;

namespace Game.Battle.Inventory
{
	public class InventoryIntention
	{
		private readonly CachedItemActionModel _cachedItemActionModel;

		private readonly BattleCharacterModel _battleCharacterModel;

		private readonly LootItemSoundModel _lootItemSoundModel;

		private readonly long _playerPublicId;

		private readonly SettlementBonusModel _settlementBonusModel;

		private readonly IEquipSlotsModel _equipSlots;

		private readonly IEquipAmmoModel _equipAmmo;

		private readonly IPocketsModel _pocketsModel;

		private readonly IInventoryModel _inventory;

		private readonly CharacterCargoModel _cargoModel;

		private readonly DirtyCashModel _laptopDirtyCashModel;

		private readonly List<InventoryTakeCommand> _commands;

		private readonly List<int> _commandsEntityIds;

		private readonly DummyInventoryModel _dummyInventory;

		private readonly DummyEquipSlotsModel _dummyEquipSlots;

		private readonly DummyPocketsModel _dummyPockets;

		private readonly ItemActionsController _itemActionsController;

		private readonly PickupLootResult _pickupLootResult;

		private readonly INow _now;

		private readonly LocationDescription _locationDescription;

		private readonly BattleModeDescription _battleModeDescription;

		private readonly EquipItemMoveContext[] _equipContexts;

		private readonly PocketItemMoveContext[] _pocketsContexts;

		private readonly IInventoryItemMoveContext[] _inventoryContexts;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly RegionUserSettlementModel _settlementModel;

		private readonly RealmVersion _realmVersion;

		private readonly CarUpgradeAdapters _carUpgradeAdapters;

		private readonly IPlotBuildingDefenseBlockModuleAdapter<DefenseBlockDefenseModuleDescription> _plotBuildingDefenseModuleAdapter;

		private readonly IPlotBuildingDefenseBlockModuleAdapter<DefenseBlockSpecialModuleDescription> _plotBuildingSpecialModuleAdapter;

		public CachedItemActionModel CachedItemActionModel
		{
			get
			{
				return null;
			}
		}

		public RealmVersion RealmVersion
		{
			get
			{
				return default(RealmVersion);
			}
		}

		public InventoryIntention(INow now, CachedItemActionModel cachedItemActionModel, BattleCharacterModel playerServerModel, LootItemSoundModel lootItemSoundModel, long playerPublicId, SettlementBonusModel settlementBonusModel, LocationDescription locationDescription, EquipItemMoveContext[] equipContexts, PocketItemMoveContext[] pocketsContexts, InventoryItemMoveContext[] inventoryContexts, WorldEntitiesModel worldEntitiesModel, DirtyCashModel laptopDirtyCashModel, GlobalModel globalModel)
		{
		}

		public bool CanEquipOrUnequip(IItemMoveContext fromContext, out IItemMoveContext toContext, out int count)
		{
			toContext = null;
			count = default(int);
			return false;
		}

		public ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type> CanMoveOrSwap(IItemMoveContext fromContext, IItemMoveContext toContext, int count)
		{
			return default(ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type>);
		}

		public bool TakeItems(List<ExternalItemMoveContext> fromContexts, out TakeItemAction action, out NotificationError.Type errorType)
		{
			action = default(TakeItemAction);
			errorType = default(NotificationError.Type);
			return false;
		}

		public bool TryGetSlotToSplit(IItemMoveContext fromContext, int count, out IItemMoveContext toContext, out NotificationError.Type errorType)
		{
			toContext = null;
			errorType = default(NotificationError.Type);
			return false;
		}

		public bool CanSplit(IItemMoveContext fromContext, int count, IItemMoveContext toContext)
		{
			return false;
		}

		private static bool IsSplitAllowedFrom(IItemMoveContext fromContext)
		{
			return false;
		}

		private bool CheckMoveToInventoryForSwapBackpackAndBelt(InventoryItemDescription currentItem, InventoryItemDescription newItem, IInventorySlotModel inventorySlotModel, IInventoryModel inventory)
		{
			return false;
		}

		private bool FindInventorySlotForSwapEquip(EquipItemMoveContext fromContext, IItemMoveContext newItemContext, out IInventorySlotModel foundSlot)
		{
			foundSlot = null;
			return false;
		}

		private bool FindInventorySlotForMove(IItemMoveContext fromContext, int startX, int startY, out IInventorySlotModel slot, out int count)
		{
			slot = null;
			count = default(int);
			return false;
		}

		private bool FindInventorySlotForMove(IItemMoveContext fromContext, int startX, int startY, CurrentInventoryModel.IInventory currentInventoryModel, out IInventorySlotModel slot, out int count)
		{
			slot = null;
			count = default(int);
			return false;
		}

		private bool FindPlotLootSlotForMove(IItemMoveContext fromContext, int startX, int startY, IInventoryModel inventoryModel, int entityId, out IInventorySlotModel slot, out int count)
		{
			slot = null;
			count = default(int);
			return false;
		}

		private bool FindInventorySlotForMove(IItemMoveContext fromContext, out IInventorySlotModel slot, out int count, IInventoryItemMoveContext startContext, IInventoryItemMoveContext[] toContexts)
		{
			slot = null;
			count = default(int);
			return false;
		}

		public bool CanPickUp(LootObjectItemDescription lootObject, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return false;
		}

		public bool CanPickUp(InventoryItemDescription inventoryItemDescription, int count, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return false;
		}

		public bool CanUnloadAmmo(IItemMoveContext moveContext)
		{
			return false;
		}

		public bool CanUnset(IItemMoveContext moveContext)
		{
			return false;
		}

		public bool EnoughMoneyToBuy(TraderInventoryDescription traderInventoryDescription, InventoryItemDescription itemDescription, int count)
		{
			return false;
		}

		public bool TryGetMoveToSlot(InventoryItemDescription item, int count, out IItemMoveContext toContext, bool checkEquip = true, bool checkPockets = true, bool checkInventory = true, bool? checkOnlyEmptySlots = null)
		{
			toContext = null;
			return false;
		}

		public bool CanMoveInCollect(IItemMoveContext from, CollectionInventoryModel inventory, EnumValue<CollectionTableSlotDescription> collectionTableSlot, out IItemAction itemInput)
		{
			itemInput = null;
			return false;
		}

		private bool CanMoveInRoulette(ChipsItemMoveContext from, out IItemAction itemInput, out NotificationError.Type errorType)
		{
			itemInput = null;
			errorType = default(NotificationError.Type);
			return false;
		}

		public bool TryFastMoveInCollect(IItemMoveContext from, ItemMoveModel itemMoveModel, CollectionInventoryModel inventory, EnumValue<CollectionTableSlotDescription> collectionTableSlot)
		{
			return false;
		}

		public bool TryFastMoveInRoulette(ChipsItemMoveContext from, ItemMoveModel itemMoveModel, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return false;
		}

		public bool CanMoveItem(IItemMoveContext context, CurrentInventoryModel currentInventoryModel, InventoryModels inventoryModels, IBattleEntitiesModel battleEntitiesModel)
		{
			return false;
		}

		private bool CanFastMoveInDefenseBlock(IItemMoveContext from, BuilderSlotsModel builderSlots, out IItemAction itemAction, out NotificationError.Type errorType)
		{
			itemAction = null;
			errorType = default(NotificationError.Type);
			return false;
		}

		public bool TryFastMoveInIInventory(IItemMoveContext from, ItemMoveModel itemMoveModel, CurrentInventoryModel.IInventory currentInventoryModel, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return false;
		}

		public bool TryFastMoveInPlotLoot(IItemMoveContext from, ItemMoveModel itemMoveModel, IInventoryModel inventoryModel, int entityId, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return false;
		}

		private bool CanMoveInIInventory(IItemMoveContext from, CurrentInventoryModel.IInventory currentInventoryModel, out IItemAction itemInput, out NotificationError.Type errorType)
		{
			itemInput = null;
			errorType = default(NotificationError.Type);
			return false;
		}

		private bool CanMoveInPlotLoot(IItemMoveContext from, IInventoryModel inventoryModel, int entityId, out IItemAction itemInput, out NotificationError.Type errorType)
		{
			itemInput = null;
			errorType = default(NotificationError.Type);
			return false;
		}

		private bool CanFastMoveInCarUpgrades(IItemMoveContext from, CarUpgradesSlotModel carUpgradesSlotModel, CarUpgradesHolderTypeDescription holderType, out IItemAction itemAction, out NotificationError.Type errorType)
		{
			itemAction = null;
			errorType = default(NotificationError.Type);
			return false;
		}

		private bool CanMoveItemToEmptyCarUpgradeSlot(IItemMoveContext from, CarUpgradesSlotModel carUpgradesSlotModel, out IItemAction itemAction)
		{
			itemAction = null;
			return false;
		}

		private bool FindCarUpgradeSlotForMove(IItemMoveContext from, CarUpgradesSlotModel carUpgradesSlotModel, CarUpgradeType carUpgradeType, out int slotIndex)
		{
			slotIndex = default(int);
			return false;
		}

		private bool CanFastMoveInBuilder(IItemMoveContext from, BuilderSlotsModel inventoryModelsBuilderSlotsModel, out IItemAction itemAction, out NotificationError.Type errorType)
		{
			itemAction = null;
			errorType = default(NotificationError.Type);
			return false;
		}

		private bool IsPerfectFit<T>(IItemMoveContext from, T slot, ref T fitSlot) where T : class, IItemSlotModel
		{
			return false;
		}

		private bool IsPerfectFit(IItemMoveContext from, InventoryItemDescription itemDescription, ref InventoryItemDescription fitItemDescription, out bool isChangeFitItem)
		{
			isChangeFitItem = default(bool);
			return false;
		}

		public bool TryFastMoveInBuilder(IItemMoveContext from, ItemMoveModel itemMoveModel, BuilderSlotsModel inventoryModelsBuilderSlotsModel, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return false;
		}

		public bool TryFastMoveInDefenseBlock(IItemMoveContext from, ItemMoveModel itemMoveModel, BuilderSlotsModel inventoryModelsBuilderSlotsModel, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return false;
		}

		public bool TryFastMoveInCarUpgrades(IItemMoveContext from, ItemMoveModel itemMoveModel, CarUpgradesSlotModel carUpgradesSlotModel, CarUpgradesHolderTypeDescription holderType, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return false;
		}

		private bool CanFastMoveInCarBuilder(IItemMoveContext from, CarBenchSlotsModel carBenchSlotsModel, out IItemAction itemAction, out NotificationError.Type errorType)
		{
			itemAction = null;
			errorType = default(NotificationError.Type);
			return false;
		}

		public bool TryFastMoveInCarBuilder(IItemMoveContext from, ItemMoveModel itemMoveModel, CarBenchSlotsModel carBenchSlotsModel, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return false;
		}

		private bool CanFastMoveInHelicopterBuilder(IItemMoveContext from, HelicopterBenchSlotsModel helicopterBenchSlotsModel, out IItemAction itemAction, out NotificationError.Type errorType)
		{
			itemAction = null;
			errorType = default(NotificationError.Type);
			return false;
		}

		private bool CanFastMoveFromRewardBox(IItemMoveContext from, out IItemAction itemAction, out NotificationError.Type errorType)
		{
			itemAction = null;
			errorType = default(NotificationError.Type);
			return false;
		}

		public bool TryFastMoveInHelicopterBuilder(IItemMoveContext from, ItemMoveModel itemMoveModel, HelicopterBenchSlotsModel helicopterBenchSlotsModel, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return false;
		}

		private bool CanMoveInLaunderingMoneyWorkbench(IItemMoveContext from, int entityId, out IItemAction itemAction, out NotificationError.Type errorType)
		{
			itemAction = null;
			errorType = default(NotificationError.Type);
			return false;
		}

		public bool TryFastMoveFromCopRewardBox(IItemMoveContext from, ItemMoveModel itemMoveModel, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return false;
		}

		public bool TryFastMoveInLaunderingMoneyWorkbench(IItemMoveContext from, ItemMoveModel itemMoveModel, int entityId, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return false;
		}

		private bool CanMoveUsableOrEquipItem(IItemMoveContext from, IInventoryItemModel fromModel, out IItemAction itemAction)
		{
			itemAction = null;
			return false;
		}

		private bool CanMoveItemToEmptyInventorySlot(IItemMoveContext from, out IItemAction itemAction)
		{
			itemAction = null;
			return false;
		}

		public bool TryBuyerSell(IItemMoveContext from, CurrentInventoryModel.Buyer buyer, ItemMoveModel itemMoveModel, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return false;
		}

		public bool CheckBuyerSell(IItemMoveContext from, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return false;
		}

		public bool TryTraderBuy(BattleCharacterModel battleCharacterModel, TraderItemMoveContext from, int buyCount, ItemMoveModel itemMoveModel, ShopSplitModel shopSplitModel, bool instantly, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return false;
		}

		private bool IsTraderCanBuyItemCategoryOnLocation(LocationNpcDescription trader, BuyItemSlotModel item)
		{
			return false;
		}

		private bool TraderHasSlotToBuy(InventoryItemDescription inventoryItemDescription, out IItemMoveContext toContext)
		{
			toContext = null;
			return false;
		}

		public bool TryTraderBuy(TraderItemMoveContext from, int buyCount, IItemMoveContext toContext, ItemMoveModel itemMoveModel, ShopSplitModel shopSplitModel, bool instantly, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return false;
		}

		private void ApplyTakeCommands(int startIndex, ExternalItemMoveContext fromContext)
		{
		}

		private bool TryTakeItem(ExternalItemMoveContext fromContext, out int addedCommandsCount)
		{
			addedCommandsCount = default(int);
			return false;
		}

		private int FillCommandsForEquip(int entityId, IItemActionModel fromModel, InventorySlotDescription fromSlot, InventoryItemDescription item, int durability)
		{
			return 0;
		}

		private int FillCommandsForPocket(int entityId, IItemActionModel fromModel, InventorySlotDescription fromSlot, InventoryItemDescription item, int count)
		{
			return 0;
		}

		private int FillCommandsForInventoryStackable(int entityId, IItemActionModel fromModel, InventorySlotDescription fromSlot, InventoryItemDescription item, int count)
		{
			return 0;
		}

		private void FillCommandsForInventory(int entityId, IItemActionModel fromModel, InventorySlotDescription fromSlot, int count)
		{
		}

		private void ApplyTakeCommand(InventoryTakeCommand command, ExternalItemMoveContext context)
		{
		}

		private bool UnequipSlotToInventory(IItemMoveContext fromContext, out IItemMoveContext toContext, out int count)
		{
			toContext = null;
			count = default(int);
			return false;
		}

		private bool EquipInventoryToEquip(IItemMoveContext fromContext, out IItemMoveContext toContext, out int count)
		{
			toContext = null;
			count = default(int);
			return false;
		}

		private bool EquipInventoryToPocket(IItemMoveContext fromContext, out IItemMoveContext toContext, out int count)
		{
			toContext = null;
			count = default(int);
			return false;
		}

		private IEquipSlotModel GetEmptyEquipSlotForEquip(IEquipSlotsModel equipSlots, InventoryItemDescription item, int durability)
		{
			return null;
		}

		private bool FindPocketSlotForMove(IItemMoveContext fromContext, out IItemMoveContext resultContext, out int count)
		{
			resultContext = null;
			count = default(int);
			return false;
		}

		private bool CanSwapWithIInventory(IInventoryItemMoveContext firstFromContext, IItemMoveContext firstToContext, IItemMoveContext secondFromContext, out IInventorySlotModel outSlot, Func<IItemActionModel, IItemActionModel, IItemActionModel, IItemActionModel, bool> canSwap)
		{
			outSlot = null;
			return false;
		}

		private ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type> SlotToSlot(IItemMoveContext from, IItemMoveContext to, int count)
		{
			return default(ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type>);
		}

		private ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type> SlotToIInventory(IItemMoveContext fromContext, IInventoryItemMoveContext toContext, int count)
		{
			return default(ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type>);
		}

		private ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type> IInventoryToSlot(IInventoryItemMoveContext fromContext, IItemMoveContext toContext, int count)
		{
			return default(ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type>);
		}

		private ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type> IInventoryToIInventory(IInventoryItemMoveContext fromContext, IInventoryItemMoveContext toContext, int count)
		{
			return default(ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type>);
		}

		private ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type> TraderToSlot(TraderItemMoveContext fromContext, IItemMoveContext toContext, int count)
		{
			return default(ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type>);
		}

		private ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type> SlotToCollection(IItemMoveContext fromContext, CollectionItemMoveContext toContext)
		{
			return default(ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type>);
		}

		private ValueTuple<bool, bool, IInventoryItemMoveContext, int, IInventoryItemMoveContext> CanMoveToIInventory(IItemMoveContext fromContext, IInventoryItemMoveContext toContext, int count, IInventorySlotModel ignoreSlot, Func<IItemActionModel, IItemActionModel, int, bool> checkMove)
		{
			return default(ValueTuple<bool, bool, IInventoryItemMoveContext, int, IInventoryItemMoveContext>);
		}

		private ValueTuple<bool, int> FindItemInRectangle(IInventoryModel inventory, InventoryItemDescription item, int slotX, int slotY, IInventorySlotModel ignoreSlot)
		{
			return default(ValueTuple<bool, int>);
		}

		private bool CanMoveToSlot(IItemMoveContext fromContext, IItemMoveContext toContext, int count, out int canMoveCount)
		{
			canMoveCount = default(int);
			return false;
		}

		private bool CanMoveToNotEmptySlot(InventoryItemDescription item, IItemMoveContext toContext, int count, out int canMoveCount)
		{
			canMoveCount = default(int);
			return false;
		}

		private bool CanFillStack(InventoryItemDescription from, InventoryItemDescription to, int stackCount)
		{
			return false;
		}

		private int CountForFullStack(int moveCount, int haveCount, int stackSize)
		{
			return 0;
		}

		private bool CheckMove(IItemActionModel fromModel, IItemActionModel toModel, int count)
		{
			return false;
		}

		private bool CheckSwap(IItemActionModel firstModel, IItemActionModel secondModelDestination, IItemActionModel secondModel, IItemActionModel firstModelDestination)
		{
			return false;
		}

		private IInventoryItemMoveContext CreateIInventoryItemMoveContext(IInventoryItemMoveContext context, IInventorySlotModel slot)
		{
			return null;
		}

		public bool IsBusySlot(IItemMoveContext context)
		{
			return false;
		}

		private ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type> CarUpgradeSlotToCarUpgradeSlot(CarUpgradeMoveContext from, CarUpgradeMoveContext to)
		{
			return default(ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type>);
		}

		private ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type> InventoryToCarUpgradeSlot(IInventoryItemMoveContext from, CarUpgradeMoveContext to)
		{
			return default(ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type>);
		}

		private ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type> CarUpgradeSlotToInventory(CarUpgradeMoveContext from, IInventoryItemMoveContext to)
		{
			return default(ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type>);
		}

		private bool CanMoveFromInventoryToCarUpgrade(CarUpgradesSlotsModel upgradesSlotsModel, CarDescription carDescription, IItemMoveContext from, CarUpgradeMoveContext to)
		{
			return false;
		}

		private bool CanSwapInventoryItemWithCarUpgrade(CarUpgradesSlotsModel upgradesSlotsModel, CarDescription carDescription, IInventoryItemMoveContext from, CarUpgradeMoveContext to, out IInventorySlotModel toSlot)
		{
			toSlot = null;
			return false;
		}

		private bool CanMoveFromCarUpgradeToInventory(CarUpgradesSlotsModel upgradesSlotsModel, CarDescription carDescription, CarUpgradeMoveContext from, IItemMoveContext to)
		{
			return false;
		}

		private bool CanSwapCarUpgradeWithInventoryItem(CarUpgradesSlotsModel upgradesSlotsModel, CarDescription carDescription, CarUpgradeMoveContext from, IInventoryItemMoveContext to, out IInventorySlotModel firstTo, out IInventorySlotModel fromSlot)
		{
			firstTo = null;
			fromSlot = null;
			return false;
		}

		private bool CanMoveFromInventoryToCarUpgrade<T>(BattleCharacterModel battleCharacterModel, ICarUpgradeReadAdapter<T> readAdapter, CarUpgradesSlotsModel carUpgradesSlotsModel, CarDescription carDescription, IItemMoveContext fromContext, CarUpgradeMoveContext toContext) where T : class
		{
			return false;
		}

		private bool CanSwapInventoryWithCarUpgrade<T>(BattleCharacterModel battleCharacterModel, ICarUpgradeReadAdapter<T> readAdapter, CarUpgradesSlotsModel carUpgradesSlotsModel, CarDescription carDescription, IInventoryItemMoveContext fromContext, CarUpgradeMoveContext toContext, out IInventorySlotModel toInventorySlot) where T : class, ICarUpgradeDescription
		{
			toInventorySlot = null;
			return false;
		}

		private bool CanMoveFromCarUpgradeToInventory<T>(BattleCharacterModel battleCharacterModel, ICarUpgradeReadAdapter<T> readAdapter, CarUpgradesSlotsModel carUpgradesSlotsModel, CarDescription carDescription, CarUpgradeMoveContext fromContext, IItemMoveContext toContext) where T : class, ICarUpgradeDescription
		{
			return false;
		}

		private bool CanSwapCarUpgradeWithInventory<T>(BattleCharacterModel battleCharacterModel, ICarUpgradeReadAdapter<T> readAdapter, CarUpgradesSlotsModel carUpgradesSlotsModel, CarDescription carDescription, CarUpgradeMoveContext fromContext, IInventoryItemMoveContext toContext, out IInventorySlotModel firstToInventorySlot, out IInventorySlotModel fromInventorySlot) where T : class, ICarUpgradeDescription
		{
			firstToInventorySlot = null;
			fromInventorySlot = null;
			return false;
		}

		private bool CheckSwapCarUpgradesWithInventory(IItemActionModel firstModel, IItemActionModel secondModelDestination, IItemActionModel secondModel, IItemActionModel firstModelDestination)
		{
			return false;
		}

		private bool CheckMoveCarUpgradeToInventory(IItemActionModel from, IItemActionModel to, int count)
		{
			return false;
		}

		private bool CheckUnsetInventorySlot(IItemMoveContext from, out InventoryItemDescription item)
		{
			item = null;
			return false;
		}

		private bool CheckSetItemInInventorySlot(IItemMoveContext toSlot, InventoryItemDescription itemDescription)
		{
			return false;
		}

		private bool CheckUpgradeSlotsExist<T>(ICarUpgradeReadAdapter<T> adapter, CarUpgradesSlotsModel upgradeSlots, CarDescription carDescription, int fromSlotIndex, int toSlotIndex)
		{
			return false;
		}

		private ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type> DefenseBlockSlotToInventory<T>(DefenseBlockItemMoveContext<T> from, IInventoryItemMoveContext to, IPlotBuildingDefenseBlockModuleAdapter<T> adapter)
		{
			return default(ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type>);
		}

		private bool CanMoveFromDefenseBlockToInventory<T>(DefenseBlockItemMoveContext<T> from, IInventoryItemMoveContext to, IPlotBuildingDefenseBlockModuleAdapter<T> adapter)
		{
			return false;
		}

		private bool CanSwapDefenseBlockWithInventoryItem<T>(DefenseBlockItemMoveContext<T> from, IInventoryItemMoveContext to, IPlotBuildingDefenseBlockModuleAdapter<T> adapter, out IInventorySlotModel firstTo, out IInventorySlotModel secondFrom, out NotificationError.Type errorType)
		{
			firstTo = null;
			secondFrom = null;
			errorType = default(NotificationError.Type);
			return false;
		}

		private ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type> InventoryToDefenseBlockSlot<T>(IInventoryItemMoveContext from, DefenseBlockItemMoveContext<T> to, IPlotBuildingDefenseBlockModuleAdapter<T> adapter)
		{
			return default(ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type>);
		}

		private ValueTuple<bool, bool> CanMoveOrSwapFromInventoryToDefenseBlock<T>(IInventoryItemMoveContext from, DefenseBlockItemMoveContext<T> to, IPlotBuildingDefenseBlockModuleAdapter<T> adapter, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return default(ValueTuple<bool, bool>);
		}

		private ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type> DefenseBlockSlotToDefenseBlockSlot<T>(DefenseBlockItemMoveContext<T> from, DefenseBlockItemMoveContext<T> to)
		{
			return default(ValueTuple<bool, bool, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, int, NotificationError.Type>);
		}
	}
}
