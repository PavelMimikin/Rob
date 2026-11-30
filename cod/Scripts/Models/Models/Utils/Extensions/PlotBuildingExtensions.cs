using Models.Models.MainBuildingModel;
using Models.Models.Outbuilding;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.PlotVehicleModel;
using Models.Models.WorldEntities;

namespace Models.Utils.Extensions
{
	public static class PlotBuildingExtensions
	{
		public static void InitializeMainBuilding(IMainBuildingModel mainBuildingModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		private static void InitVehicle(IPlotVehicleModel vehicleModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		public static void DestroyMainBuilding(IMainBuildingModel mainBuildingModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		private static void DestroyVehicle(IPlotVehicleModel vehicleModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		public static void InitializeOutbuilding(OutbuildingModel outbuildingModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		public static void DestroyOutbuilding(OutbuildingModel outbuildingModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel)
		{
		}
	}
}
