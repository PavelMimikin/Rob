using Models.Models.PhysicsBodies;
using Models.Models.VigilantNpc;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;

namespace Models.Utils.Extensions
{
	public static class VigilantNpcExtensions
	{
		public static bool IsAliveNpc(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId, out VigilantNpcModel vigilantNpcModel)
		{
			vigilantNpcModel = null;
			return false;
		}

		public static bool IsAlive(VigilantNpcModel model)
		{
			return false;
		}

		public static bool CanInteract(WorldEntitiesModel worldEntitiesModel, VigilantNpcModel model)
		{
			return false;
		}

		public static bool IsNpcInAlarmedBuilding(WorldEntitiesModel worldEntitiesModel, VigilantNpcModel model)
		{
			return false;
		}

		public static bool IsVigilantNpc(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId)
		{
			return false;
		}

		public static bool CanScanZone(VigilantNpcModel model)
		{
			return false;
		}

		public static bool CanHandsUp(VigilantNpcModel model)
		{
			return false;
		}
	}
}
