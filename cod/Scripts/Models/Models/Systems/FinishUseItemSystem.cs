using System;
using System.Runtime.CompilerServices;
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

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"id", "health", "itemActionProcess", "selectedQuickSlot", "pockets", "armorModel", "inventoryModel", "contextMenuUseItemModel", "transformModel", "validationModel",
		"timeEffectsModel", "cooldownModel", "characterControllerModel", "itemActionRequest", "role", null, null, null, null, null,
		null, null, null, null
	})]
	public class FinishUseItemSystem : System<ValueTuple<int, HealthModel, ItemActionProcessModel, SelectedQuickSlotModel, IPocketsModel, ArmorModel, IInventoryModel, ValueTuple<ContextMenuUseItemModel, ITransformModel, CharacterValidationModel, ITimeEffectsModel, UsableItemCooldownModel, CharacterControllerModel, RequestModel<ItemActionTypeDescription>, ValueTuple<IPrimitiveModel<PlayerRoleDescription>>>>>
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
}
