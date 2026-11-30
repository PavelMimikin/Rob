using System.Numerics;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.CrouchStandUp;
using Models.Models.InteractRaycast;
using Models.Models.WorldEntities;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class ForceArrestTargetModel : CommonProlongedInteractionHandlerModel
	{
		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly InteractRaycastModel _interactRaycastModel;

		private readonly IWorldInterruptModel _worldInterruptModel;

		private readonly CrouchStandUpModel _crouchStandUpModel;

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

		public ForceArrestTargetModel(WorldEntitiesModel worldEntitiesModel, InteractRaycastModel interactRaycastModel, IWorldInterruptModel worldInterruptModel, CrouchStandUpModel crouchStandUpModel)
		{
		}

		public override bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole)
		{
			return false;
		}

		public override void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel)
		{
		}

		private bool CanBeForceArrested(BattleCharacterModel targetEntity)
		{
			return false;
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
