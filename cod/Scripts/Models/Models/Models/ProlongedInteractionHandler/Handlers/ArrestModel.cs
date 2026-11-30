using System.Numerics;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.Cop;
using Models.Models.CrouchStandUp;
using Models.Models.InteractRaycast;
using Models.Models.WorldEntities;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class ArrestModel : CommonProlongedInteractionHandlerModel
	{
		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly InteractRaycastModel _interactRaycastModel;

		private readonly IWorldInterruptModel _worldInterruptModel;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		private readonly IAssistingCopsFinderModel _assistingCopsFinder;

		private readonly bool _isServer;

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

		public ArrestModel(WorldEntitiesModel worldEntitiesModel, InteractRaycastModel interactRaycastModel, IWorldInterruptModel worldInterruptModel, CrouchStandUpModel crouchStandUpModel, IAssistingCopsFinderModel assistingCopsFinder, bool isServer)
		{
		}

		public override bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole)
		{
			return false;
		}

		public override void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel)
		{
		}

		private bool CanBeArrested(BattleCharacterModel targetEntity)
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
