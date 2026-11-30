using System.Numerics;
using Framework.Core.Collections;
using Models.Models.AccessEntity;
using Models.Models.BattleCharacter;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class GetAccessModel : CommonProlongedInteractionHandlerModel
	{
		private readonly ReadOnly.Dictionary<int, AccessEntityModel> _accessEntities;

		private readonly IWorldInterruptModel _worldInterruptModel;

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

		public GetAccessModel(ReadOnly.Dictionary<int, AccessEntityModel> accessEntities, IWorldInterruptModel worldInterruptModel)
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
