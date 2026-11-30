using System;
using System.Numerics;
using Models.Models.BattleCharacter;
using Models.Models.Request;
using Models.References;
using Models.References.Battle;
using Models.References.Input;

namespace Models.Models.ProlongedInteractionHandler
{
	public interface ICommonProlongedInteractionHandlerModel
	{
		MutuallyExclusiveProcessesDescription Process { get; }

		bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole);

		bool TryFinishPrediction(long now, BattleCharacterModel characterModel);

		bool TryGetTargetPosition(int entityId, out Vector3 position);

		void SetRequest(UseEntityCommandDescription command, int useEntityId, RequestModel<ValueTuple<ProlongedInteractionInputDescription, MutuallyExclusiveProcessesDescription, int>> prolongedInteractionRequest);

		void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel);
	}
}
