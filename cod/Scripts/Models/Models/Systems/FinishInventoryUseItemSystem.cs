using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.BattleSystemsAnalytics;
using Models.Models.CharacterValidation;
using Models.Models.EquipAmmoModel;
using Models.Models.EquipSlotsModel;
using Models.Models.Health;
using Models.Models.InventoryModel;
using Models.Models.InventoryUseItem;
using Models.Models.PocketsModel;
using Models.Models.Request;
using Models.Models.TimeEffectsModel;
using Models.Models.TransformModel;
using Models.Models.UsableItemCooldown;
using Models.References.Inventory;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"id", "state", "inventoryUseItem", "inventory", "equipSlots", "equipAmmo", "pockets", "health", "transformModel", "validationModel",
		"timeEffectsModel", "cooldownModel", "inventoryUseItemRequest", null, null, null, null, null, null
	})]
	public class FinishInventoryUseItemSystem : System<ValueTuple<int, IBattleCharacterStateModel, InventoryUseItemModel, IInventoryModel, IEquipSlotsModel, IEquipAmmoModel, IPocketsModel, ValueTuple<HealthModel, ITransformModel, CharacterValidationModel, ITimeEffectsModel, UsableItemCooldownModel, RequestModel<InventoryUseItemInputInfo>>>>
	{
		private readonly IBattleSystemsAnalyticsModel _analyticsModel;

		public FinishInventoryUseItemSystem(IBattleSystemsAnalyticsModel analyticsModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private void RestoreArmor(UsableItemDescription usableItem, InventoryUseItemModel inventoryUseItem, IInventoryModel inventory, IEquipSlotsModel equipSlots, IEquipAmmoModel equipAmmo)
		{
		}
	}
}
