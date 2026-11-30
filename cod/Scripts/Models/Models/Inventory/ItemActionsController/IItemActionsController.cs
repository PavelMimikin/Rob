using Models.Inventory.ItemActionModel;
using Models.Inventory.PickupLootObject;
using Models.Models.EquipAmmoModel;
using Models.Models.EquipSlotsDelays;
using Models.Models.EquipSlotsModel;
using Models.Models.InventoryModel;
using Models.Models.PocketsModel;
using Models.References.Inventory;

namespace Models.Inventory.ItemActionsController
{
	public interface IItemActionsController
	{
		bool CheckSet(IItemActionModel model, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, out bool isSet);

		void Set(long now, IItemActionModel model, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, bool isSet);

		bool TryMove(long now, IItemActionModel fromModel, IItemActionModel toModel, int count);

		bool CheckUnset(IItemActionModel model);

		void Unset(IItemActionModel model);

		bool TrySwap(long now, IItemActionModel firstModel, IItemActionModel secondModelDestination, IItemActionModel secondModel, IItemActionModel firstModelDestination);

		bool CheckUnloadAmmo(long now, IInventoryModel inventoryModel, IItemActionModel model, out InventoryItemDescription ammoItem, out int ammo, out int refilledSlotsCount, out int[] refilledSlots, out int freeSlotsCount, out int[] freeSlots);

		void UnloadAmmo(IInventoryModel inventoryModel, IItemActionModel model, InventoryItemDescription ammoItem, int ammo, int refilledSlotsCount, int[] refilledSlots, int freeSlotsCount, int[] freeSlots);

		bool CheckPickupItem(InventoryItemDescription item, int count, IInventoryModel inventory, IPocketsModel pockets, IEquipSlotsModel equip, PickupLootResult pickupLootResult);

		int GetPickupItemAmount(InventoryItemDescription item, int count, IInventoryModel inventory, IPocketsModel pockets, IEquipSlotsModel equip, PickupLootResult pickupLootResult);

		void PickupItem(long now, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, IInventoryModel inventory, IPocketsModel pockets, IEquipSlotsModel equip, IEquipAmmoModel equipAmmo, EquipSlotsDelaysModel equipSlotsDelays, PickupLootResult pickupLootResult);
	}
}
