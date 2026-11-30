using System.Numerics;
using Framework.Core.Collections;
using Models.Inventory.ItemActionsController;
using Models.Inventory.PickupLootObject;
using Models.Models.BattleCharacter;
using Models.Models.CargoChargeWorkbench;
using Models.Models.EquipSlotsModel;
using Models.Models.InventoryModel;
using Models.Models.PocketsModel;
using Models.Models.SettlementBonus;
using Models.Models.WorldEntities;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class CollectChargedCargoRewardModel : CommonProlongedInteractionHandlerModel
	{
		private readonly ReadOnly.Dictionary<int, CargoChargeWorkbenchModel> _cargoChargeWorkbenches;

		private readonly IWorldInterruptModel _worldInterruptModel;

		private readonly IItemActionsController _itemActionsController;

		private readonly SettlementBonusModel _settlementBonusModel;

		private readonly PickupLootResult _pickupLootResult;

		public override MutuallyExclusiveProcessesDescription Process
		{
			get
			{
				return null;
			}
		}

		internal override UseEntityCommandDescription StartCommand
		{
			get
			{
				return null;
			}
		}

		internal override UseEntityCommandDescription StopCommand
		{
			get
			{
				return null;
			}
		}

		public CollectChargedCargoRewardModel(WorldEntitiesModel worldEntitiesModel, IWorldInterruptModel worldInterruptModel, IItemActionsController itemActionsController, SettlementBonusModel settlementBonusModel)
		{
		}

		public override bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole)
		{
			return false;
		}

		public override void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel)
		{
		}

		public override bool TryFinishPrediction(long now, BattleCharacterModel characterModel)
		{
			return false;
		}

		public override bool TryGetTargetPosition(int entityId, out Vector3 position)
		{
			position = default(Vector3);
			return false;
		}

		private bool CheckTakeRewardFromNextCargo(IInventoryModel inventory, IEquipSlotsModel equipSlots, IPocketsModel pockets, CargoChargeWorkbenchModel cargoChargeWorkbenchModel)
		{
			return false;
		}
	}
}
