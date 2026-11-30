using System.Numerics;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.Container;
using Models.Models.InteractEntity;
using Models.Models.InventoryModel;
using Models.Models.PredictionExtraTime;
using Models.Models.UnlockEntity;
using Models.Models.WorldEntities;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class UnlockWithLockpickModel : CommonProlongedInteractionHandlerModel
	{
		private readonly ReadOnly.Dictionary<int, UnlockEntityModel> _unlockEntities;

		private readonly ReadOnly.Dictionary<int, IInteractEntityModel> _interactEntities;

		private readonly ReadOnly.Dictionary<int, ContainerModel> _containers;

		private readonly IWorldInterruptModel _worldInterruptModel;

		private readonly PredictionExtraTimeModel _predictionExtraTimeModel;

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

		public UnlockWithLockpickModel(WorldEntitiesModel worldEntitiesModel, IWorldInterruptModel worldInterruptModel, PredictionExtraTimeModel predictionExtraTimeModel)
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

		private bool CheckLockpickUnlock(int entityId, IInventoryModel inventoryModel, out long castTime)
		{
			castTime = default(long);
			return false;
		}

		private bool CheckEventOrDrillContainer(int entityId)
		{
			return false;
		}

		private bool ValidateUnlock(long now, int entityId, BattleCharacterModel battleCharacterModel)
		{
			return false;
		}
	}
}
