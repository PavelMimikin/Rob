using System;
using System.Runtime.CompilerServices;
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

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"id", "request", "quickSlots", "selectedQuickSlotModel", "quickSlotSelectProgress", "itemInHandsModel", "cargoModel", "weaponSkinsModel", "equipSlotsModel", "currentWeaponSkin",
		null, null, null
	})]
	public class SelectQuickSlotSystem : System<ValueTuple<int, RequestModel<QuickSlotDescription>, QuickSlotsModel, SelectedQuickSlotModel, QuickSlotSelectProgressModel, ItemInHandsModel, CharacterCargoModel, ValueTuple<WeaponSkinsModel, IEquipSlotsModel, IPrimitiveModel<WeaponSkinDescription>>>>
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
}
