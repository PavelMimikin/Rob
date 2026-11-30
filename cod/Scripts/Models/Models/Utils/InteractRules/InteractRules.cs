using System.Numerics;
using Models.Models.BattleCharacter;
using Models.Models.InteractEntity;
using Models.Models.InteractRaycast;
using Models.Models.Plot;
using Models.Models.PositionModel;
using Models.Models.WorldEntities;

namespace Models.Utils.InteractRules
{
	public static class InteractRules
	{
		public static bool CheckDistance(IPositionModel selfPosition, IPositionModel otherPosition, float sqrDistanceLimit)
		{
			return false;
		}

		public static bool CheckDistance(IPositionModel selfPosition, Vector3 otherPosition, float sqrDistanceLimit)
		{
			return false;
		}

		public static bool CheckDistance(IPositionModel selfPosition, float otherX, float otherY, float otherZ, float sqrDistanceLimit)
		{
			return false;
		}

		public static bool CheckInteract(int entityId, long now, BattleCharacterModel battleCharacterModel, WorldEntitiesModel worldEntitiesModel, InteractRaycastModel interactRaycastModel, bool checkRaycast = true)
		{
			return false;
		}

		public static bool CheckInteract(IInteractEntityModel interactEntityModel, long now, BattleCharacterModel battleCharacterModel, InteractRaycastModel interactRaycastModel, bool checkRaycast = true)
		{
			return false;
		}

		public static bool IsCharacterInsideBase(BattleCharacterModel battleCharacterModel, PlotModel plotModel)
		{
			return false;
		}
	}
}
