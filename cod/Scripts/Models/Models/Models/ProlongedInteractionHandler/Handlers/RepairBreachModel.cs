using System.Numerics;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.BreachEntity;
using Models.Models.CharacterSlotsModel;
using Models.Models.InteractEntity;
using Models.Models.SettlementHelperModel;
using Models.Models.WorldEntities;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class RepairBreachModel : CommonProlongedInteractionHandlerModel
	{
		private readonly ReadOnly.Dictionary<int, BreachEntityModel> _breachEntities;

		private readonly ReadOnly.Dictionary<int, IInteractEntityModel> _interactEntities;

		private readonly IWorldInterruptModel _worldInterruptModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly ICharacterSlotsModel _characterSlotsModel;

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

		public RepairBreachModel(IWorldInterruptModel worldInterruptModel, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, ICharacterSlotsModel characterSlotsModel)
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
	}
}
