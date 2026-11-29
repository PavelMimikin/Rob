using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.AmmoModel;
using Models.Models.DurabilityModel;
using Models.Models.EquipAmmoModel;
using Models.Models.EquipSlotsModel;
using Models.Models.Health;
using Models.Models.InventoryModel;
using Models.Models.InventoryUseItem;
using Models.Models.PocketsModel;
using Models.Models.PrimitiveModel;
using Models.Models.Request;
using Models.Models.UsableItemCooldown;
using Models.References.Battle;
using Models.References.Inventory;

namespace Models.Systems;

public class StartInventoryUseItemSystem : System<(RequestModel<InventoryUseItemInputInfo> inventoryUseItemRequest, IInventoryModel inventory, IEquipSlotsModel equipSlots, IEquipAmmoModel equipAmmo, IPocketsModel pockets, InventoryUseItemModel inventoryUseItem, IPrimitiveModel<PlayerRoleDescription> roleModel, HealthModel health, UsableItemCooldownModel usableItemCooldownModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	private bool CheckUse(long now, InventoryUseItemInputInfo inputInfo, IInventoryModel inventory, IEquipSlotsModel equipSlots, IEquipAmmoModel equipAmmo, IPocketsModel pockets, IPrimitiveModel<PlayerRoleDescription> role, HealthModel health, UsableItemCooldownModel usableItemCooldownModel, out InventoryItemDescription sourceItem)
	{
		sourceItem = null;
		return false;
	}

	private bool TryGetInventoryItem(InventorySlotDescription slotDescription, IInventoryModel inventory, out InventoryItemDescription itemDescription, out IAmmoModel ammo, out IDurabilityModel durability)
	{
		itemDescription = null;
		ammo = null;
		durability = null;
		return false;
	}

	private bool TryGetEquipItem(EquipSlotDescription slotDescription, IEquipSlotsModel equipSlots, IEquipAmmoModel equipAmmo, out InventoryItemDescription itemDescription, out IAmmoModel ammo, out IDurabilityModel durability)
	{
		itemDescription = null;
		ammo = null;
		durability = null;
		return false;
	}

	private bool TryGetPocketItem(PocketSlotDescription slotDescription, IPocketsModel pockets, out InventoryItemDescription itemDescription)
	{
		itemDescription = null;
		return false;
	}

	public StartInventoryUseItemSystem()
		: base(0)
	{
	}
}
