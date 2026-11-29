using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterCargo;
using Models.Models.DropCargoModel;
using Models.Models.EquipSlotsModel;
using Models.Models.ItemInHands;
using Models.Models.PrimitiveModel;
using Models.Models.QuickSlotSelectProgress;
using Models.Models.QuickSlots;
using Models.Models.Request;
using Models.Models.SelectedQuickSlot;
using Models.Models.WeaponSkins;
using Models.References.Inventory;
using Models.References.Weapon;

namespace Models.Systems;

public class SelectQuickSlotSystem : System<(int id, RequestModel<QuickSlotDescription> request, QuickSlotsModel quickSlots, SelectedQuickSlotModel selectedQuickSlotModel, QuickSlotSelectProgressModel quickSlotSelectProgress, ItemInHandsModel itemInHandsModel, CharacterCargoModel cargoModel, WeaponSkinsModel weaponSkinsModel, IEquipSlotsModel equipSlotsModel, IPrimitiveModel<WeaponSkinDescription> currentWeaponSkin)>
{
	private readonly IDropCargoModel _dropCargoModel;

	public SelectQuickSlotSystem(IDropCargoModel dropCargoModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private long GetTakeInTime(InventoryItemDescription item)
	{
		return 0L;
	}

	private InventoryItemDescription GetSlotItem(QuickSlotDescription slot, QuickSlotsModel quickSlots)
	{
		return null;
	}

	private WeaponSkinDescription GetWeaponSkin(QuickSlotDescription slot, WeaponSkinsModel weaponSkinsModel, IEquipSlotsModel equipSlotsModel)
	{
		return null;
	}
}
