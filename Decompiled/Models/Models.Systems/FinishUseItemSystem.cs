using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Armor;
using Models.Models.BattleSystemsAnalytics;
using Models.Models.CharacterController;
using Models.Models.CharacterValidation;
using Models.Models.ContextMenuUseItem;
using Models.Models.Health;
using Models.Models.InventoryModel;
using Models.Models.ItemActionProcess;
using Models.Models.PocketsModel;
using Models.Models.PrimitiveModel;
using Models.Models.Request;
using Models.Models.SelectedQuickSlot;
using Models.Models.TimeEffectsModel;
using Models.Models.TransformModel;
using Models.Models.UsableItemCooldown;
using Models.References.Battle;
using Models.References.Inventory;

namespace Models.Systems;

public class FinishUseItemSystem : System<(int id, HealthModel health, ItemActionProcessModel itemActionProcess, SelectedQuickSlotModel selectedQuickSlot, IPocketsModel pockets, ArmorModel armorModel, IInventoryModel inventoryModel, ContextMenuUseItemModel contextMenuUseItemModel, ITransformModel transformModel, CharacterValidationModel validationModel, ITimeEffectsModel timeEffectsModel, UsableItemCooldownModel cooldownModel, CharacterControllerModel characterControllerModel, RequestModel<ItemActionTypeDescription> itemActionRequest, IPrimitiveModel<PlayerRoleDescription> role)>
{
	private readonly IBattleSystemsAnalyticsModel _analyticsModel;

	public FinishUseItemSystem(IBattleSystemsAnalyticsModel analyticsModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private bool CheckStopUseOnFall(UsableItemDescription usableItem, CharacterControllerModel characterControllerModel)
	{
		return false;
	}
}
