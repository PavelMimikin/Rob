using System.Numerics;
using Models.Models.BattleCharacter;
using Models.Models.InteractRaycast;
using Models.Models.PositionModel;
using Models.Models.WorldEntities;
using Models.References.Battle;

namespace Models.Utils.Extensions
{
	public static class CopChangeRoleExtension
	{
		public enum CheckCharacterError
		{
			CanNotPerformIdleActions = 0,
			CurrentRoleIsNotRequired = 1,
			CharacterIsFarAway = 2,
			RewardBoxNotEmpty = 3,
			Detained = 4,
			ChangeRoleCooldown = 5
		}

		public static bool CheckCharacter(BattleCharacterModel model, bool isInitiator, long now, PlayerRoleDescription requiredRole, PlayerRoleDescription newRole, int copPointEntityId, WorldEntitiesModel worldEntitiesModel, InteractRaycastModel interactRaycastModel, Vector3 changeRolePoint, bool isCopRewardBoxEmpty, bool isDetained, out CheckCharacterError error)
		{
			error = default(CheckCharacterError);
			return false;
		}

		public static bool CanBeRecruitedCop(long now, BattleCharacterModel characterModel)
		{
			return false;
		}

		private static bool CheckPosition(IPositionModel positionModel, Vector3 changeRolePoint, float sqrDistance)
		{
			return false;
		}
	}
}
