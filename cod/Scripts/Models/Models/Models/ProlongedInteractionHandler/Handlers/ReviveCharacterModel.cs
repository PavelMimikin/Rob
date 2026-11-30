using System.Numerics;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.ClanBattleCharacterTeamModel;
using Models.Models.InteractRaycast;
using Models.Models.PredictionExtraTime;
using Models.Models.WorldEntities;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class ReviveCharacterModel : CommonProlongedInteractionHandlerModel
	{
		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly InteractRaycastModel _interactRaycastModel;

		private readonly IWorldInterruptModel _worldInterruptModel;

		private readonly IClanBattleCharacterTeamModel _clanBattleCharacterTeamModel;

		private readonly BattleModeDescription _battleMode;

		private readonly PredictionExtraTimeModel _predictionExtraTimeModel;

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

		public ReviveCharacterModel(WorldEntitiesModel worldEntitiesModel, InteractRaycastModel interactRaycastModel, IWorldInterruptModel worldInterruptModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, BattleModeDescription battleMode, PredictionExtraTimeModel predictionExtraTimeModel, bool isServer)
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

		private bool CheckClanBattleTeammate(int targetId, int id)
		{
			return false;
		}
	}
}
