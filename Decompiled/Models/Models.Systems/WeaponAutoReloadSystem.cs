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

namespace Models.Systems;

public class WeaponAutoReloadSystem : System<(IEventModel weaponReloadEvent, IWeaponModel weapon, WeaponMagazineModel weaponMagazine, FireModel fire, WeaponReloadModel weaponReload, IntentionModel reloadIntention, AimingModel aiming, AimStateModel aimState, SprintModel sprint, CharacterValidationModel validationModel, QuickSlotSelectProgressModel quickSlotSelectProgress, ItemActionProcessModel itemActionProcess, RequestModel<QuickSlotDescription> selectQuickSlotRequest, IInventoryModel inventory, InventoryUseItemModel inventoryUseItem, ReloadParamsModel reloadParamsModel, SelectedQuickSlotModel selectedQuickSlot, IEquipSlotsModel equipSlotsModel, MeleeAttackModel meleeAttackModel, EmotionModel emotionModel, CharacterCargoModel characterCargoModel, ProlongedInteractionModel prolongedInteractionModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	public WeaponAutoReloadSystem()
		: base(0)
	{
	}
}
