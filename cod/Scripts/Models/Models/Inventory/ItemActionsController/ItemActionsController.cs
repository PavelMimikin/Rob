using Models.Inventory.ItemActionModel;
using Models.Inventory.PickupLootObject;
using Models.Inventory.PickupLootObject.PickupLootObjectModel;
using Models.Inventory.UnloadAmmo.UnloadAmmo;
using Models.Models.AmmoItems;
using Models.Models.EquipAmmoModel;
using Models.Models.EquipSlotsDelays;
using Models.Models.EquipSlotsModel;
using Models.Models.InventoryModel;
using Models.Models.PocketsModel;
using Models.References.Inventory;

namespace Models.Inventory.ItemActionsController
{
	public class ItemActionsController : IItemActionsController
	{
		private readonly UnloadAmmoModel _unloadAmmoModel;

		private readonly PickupLootModel _pickupLootModel;

		public ItemActionsController(AmmoItemsModel ammoItemsModel)
		{
		}

		public bool CheckSet(IItemActionModel model, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, out bool isSet)
		{
			isSet = default(bool);
			return false;
		}

		public void Set(long now, IItemActionModel model, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, bool isSet)
		{
		}

		public bool TryMove(long now, IItemActionModel fromModel, IItemActionModel toModel, int count)
		{
			return false;
		}

		public bool CheckUnset(IItemActionModel model)
		{
			return false;
		}

		public void Unset(IItemActionModel model)
		{
		}

		public bool TrySwap(long now, IItemActionModel firstModel, IItemActionModel secondModelDestination, IItemActionModel secondModel, IItemActionModel firstModelDestination)
		{
			return false;
		}

		public bool CheckSwap(IItemActionModel firstModel, IItemActionModel secondModelDestination, IItemActionModel secondModel, IItemActionModel firstModelDestination, out InventoryItemDescription firstItem, out int firstCount, out int firstAmmo, out int firstDurability, out int firstCumulativePoints, out InventoryItemDescription secondItem, out int secondCount, out int secondAmmo, out int secondDurability, out int secondCumulativePoints)
		{
			firstItem = null;
			firstCount = default(int);
			firstAmmo = default(int);
			firstDurability = default(int);
			firstCumulativePoints = default(int);
			secondItem = null;
			secondCount = default(int);
			secondAmmo = default(int);
			secondDurability = default(int);
			secondCumulativePoints = default(int);
			return false;
		}

		public bool CheckMove(IItemActionModel fromModel, IItemActionModel toModel, int count, out InventoryItemDescription item, out int ammo, out int durability, out int cumulativePoints, out bool isFromUnset, out bool isToSet)
		{
			item = null;
			ammo = default(int);
			durability = default(int);
			cumulativePoints = default(int);
			isFromUnset = default(bool);
			isToSet = default(bool);
			return false;
		}

		public bool CheckUnloadAmmo(long now, IInventoryModel inventoryModel, IItemActionModel model, out InventoryItemDescription ammoItem, out int ammo, out int refilledSlotsCount, out int[] refilledSlots, out int freeSlotsCount, out int[] freeSlots)
		{
			ammoItem = null;
			ammo = default(int);
			refilledSlotsCount = default(int);
			refilledSlots = null;
			freeSlotsCount = default(int);
			freeSlots = null;
			return false;
		}

		public void UnloadAmmo(IInventoryModel inventoryModel, IItemActionModel model, InventoryItemDescription ammoItem, int ammo, int refilledSlotsCount, int[] refilledSlots, int freeSlotsCount, int[] freeSlots)
		{
		}

		public bool CheckPickupItem(InventoryItemDescription item, int count, IInventoryModel inventory, IPocketsModel pockets, IEquipSlotsModel equip, PickupLootResult pickupLootResult)
		{
			return false;
		}

		public int GetPickupItemAmount(InventoryItemDescription item, int count, IInventoryModel inventory, IPocketsModel pockets, IEquipSlotsModel equip, PickupLootResult pickupLootResult)
		{
			return 0;
		}

		public void PickupItem(long now, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, IInventoryModel inventory, IPocketsModel pockets, IEquipSlotsModel equip, IEquipAmmoModel equipAmmo, EquipSlotsDelaysModel equipSlotsDelays, PickupLootResult pickupLootResult)
		{
		}
	}
}
