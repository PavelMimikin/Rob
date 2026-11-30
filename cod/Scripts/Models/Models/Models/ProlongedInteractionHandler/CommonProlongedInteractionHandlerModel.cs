using System;
using System.Numerics;
using Models.Models.BattleCharacter;
using Models.Models.Request;
using Models.References;
using Models.References.Battle;
using Models.References.Input;

namespace Models.Models.ProlongedInteractionHandler
{
	public abstract class CommonProlongedInteractionHandlerModel : ICommonProlongedInteractionHandlerModel
	{
		public abstract MutuallyExclusiveProcessesDescription Process { get; }

		internal abstract UseEntityCommandDescription StartCommand { get; }

		internal abstract UseEntityCommandDescription StopCommand { get; }

		public void SetRequest(UseEntityCommandDescription command, int useEntityId, RequestModel<ValueTuple<ProlongedInteractionInputDescription, MutuallyExclusiveProcessesDescription, int>> prolongedInteractionRequest)
		{
		}

		public abstract bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole);

		public abstract bool TryFinishPrediction(long now, BattleCharacterModel characterModel);

		public abstract bool TryGetTargetPosition(int entityId, out Vector3 position);

		public abstract void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel);
	}
}
