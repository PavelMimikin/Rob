using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.AimState;
using Models.Models.Aiming;
using Models.Models.CharacterCargo;
using Models.Models.CharacterValidation;
using Models.Models.Emotion;
using Models.Models.EquipSlotsModel;
using Models.Models.EventModel;
using Models.Models.Fire;
using Models.Models.Intention;
using Models.Models.InventoryModel;
using Models.Models.InventoryUseItem;
using Models.Models.ItemActionProcess;
using Models.Models.MeleeAttack;
using Models.Models.ProlongedInteraction;
using Models.Models.QuickSlotSelectProgress;
using Models.Models.ReloadParams;
using Models.Models.Request;
using Models.Models.SelectedQuickSlot;
using Models.Models.Sprint;
using Models.Models.WeaponMagazine;
using Models.Models.WeaponModel;
using Models.Models.WeaponReload;
using Models.References.Inventory;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"weaponReloadEvent", "weapon", "weaponMagazine", "fire", "weaponReload", "reloadIntention", "aiming", "aimState", "sprint", "validationModel",
		"quickSlotSelectProgress", "itemActionProcess", "selectQuickSlotRequest", "inventory", "inventoryUseItem", "reloadParamsModel", "selectedQuickSlot", "equipSlotsModel", "meleeAttackModel", "emotionModel",
		"characterCargoModel", "prolongedInteractionModel", null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null
	})]
	public class WeaponAutoReloadSystem : System<ValueTuple<IEventModel, IWeaponModel, WeaponMagazineModel, FireModel, WeaponReloadModel, IntentionModel, AimingModel, ValueTuple<AimStateModel, SprintModel, CharacterValidationModel, QuickSlotSelectProgressModel, ItemActionProcessModel, RequestModel<QuickSlotDescription>, IInventoryModel, ValueTuple<InventoryUseItemModel, ReloadParamsModel, SelectedQuickSlotModel, IEquipSlotsModel, MeleeAttackModel, EmotionModel, CharacterCargoModel, ValueTuple<ProlongedInteractionModel>>>>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public WeaponAutoReloadSystem()
			: base(0)
		{
		}
	}
}
