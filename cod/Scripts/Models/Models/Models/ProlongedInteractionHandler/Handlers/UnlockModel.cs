using System.Numerics;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.BreachEntity;
using Models.Models.CharacterSlotsModel;
using Models.Models.ClanBattleCharacterTeamModel;
using Models.Models.Container;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.InteractEntity;
using Models.Models.InventoryModel;
using Models.Models.LocationEventDataModel;
using Models.Models.PredictionExtraTime;
using Models.Models.SettlementHelperModel;
using Models.Models.UnlockEntity;
using Models.Models.WorldEntities;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class UnlockModel : CommonProlongedInteractionHandlerModel
	{
		private readonly ReadOnly.Dictionary<int, UnlockEntityModel> _unlockEntities;

		private readonly ReadOnly.Dictionary<int, IInteractEntityModel> _interactEntities;

		private readonly ReadOnly.Dictionary<int, BreachEntityModel> _breachEntities;

		private readonly ReadOnly.Dictionary<int, ContainerModel> _containers;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly IWorldInterruptModel _worldInterruptModel;

		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly global::Models.Models.IPartyMemberAccessModel.IPartyMemberAccessModel _partyMemberAccessModel;

		private readonly ICharacterSlotsModel _characterSlotsModel;

		private readonly IClanBattleCharacterTeamModel _clanBattleCharacterTeamModel;

		private readonly IRobberLocationEventModels _robberLocationEventModels;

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

		public UnlockModel(WorldEntitiesModel worldEntitiesModel, IWorldInterruptModel worldInterruptModel, ISettlementHelperModel settlementHelperModel, global::Models.Models.IPartyMemberAccessModel.IPartyMemberAccessModel partyMemberAccessModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, IRobberLocationEventModels robberLocationEventModels, PredictionExtraTimeModel predictionExtraTimeModel)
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

		private bool CheckRobberUnlock(int entityId, UnlockEntityModel unlockEntityModel, IInventoryModel inventoryModel, out long castTime)
		{
			castTime = default(long);
			return false;
		}

		private bool CheckBreachUnlock(int entityId, BreachEntityModel breachEntityModel, int characterId, IInventoryModel inventoryModel, out long castTime)
		{
			castTime = default(long);
			return false;
		}

		private bool CheckEventContainer(int entityId, long now)
		{
			return false;
		}

		private bool CheckTargetIsDrillableContainer(int entityId)
		{
			return false;
		}

		private bool IsCorrectRequirement(int characterId, int entityId, long now, BattleCharacterModel battleCharacterModel)
		{
			return false;
		}

		private bool ValidateUnlock(UnlockEntityModel unlockEntityModel)
		{
			return false;
		}

		private bool ValidateBreach(int entityId, int characterId, BreachEntityModel breachEntityModel)
		{
			return false;
		}
	}
}
