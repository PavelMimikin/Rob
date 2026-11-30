using System.Numerics;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Knockdown;
using Models.Models.PhysicsBodies;
using Models.Models.Request;
using Models.Physics.PhysicsBodies;

namespace Models.Utils.Extensions
{
	public static class BattleCharacterColliderExtensions
	{
		public static bool IsBattleCharacterWithDisabledCollisionsVsNonStaticColliders(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId)
		{
			return false;
		}

		public static bool IsDisabledCollisionsVsNonStaticColliders(BattleCharacterModel battleCharacter)
		{
			return false;
		}

		public static bool IsDisabledCollisionsVsNonStaticColliders(IBattleCharacterStateModel battleCharacterState, KnockdownModel knockdownModel)
		{
			return false;
		}

		public static bool IsDisabledCollisionsVsStaticVehicles(BattleCharacterModel battleCharacter)
		{
			return false;
		}

		public static bool IsDisabledCollisionsVsStaticVehicles(IBattleCharacterStateModel battleCharacterState, KnockdownModel knockdownModel, RequestModel<Vector3> knockdownRequest)
		{
			return false;
		}
	}
}
