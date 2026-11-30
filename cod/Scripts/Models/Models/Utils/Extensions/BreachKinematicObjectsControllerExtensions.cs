using System.Collections.Generic;
using Models.Models.Plot;
using Models.Models.PlotBuildingKinematicEntities;
using Models.Physics.PhysicsBodies;
using Models.References.Plot;

namespace Models.Utils.Extensions
{
	public static class BreachKinematicObjectsControllerExtensions
	{
		public static HashSet<PhysicsBodyId> GetKinematicObjectsControllerInteractIgnoreRigidBodies(IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet<PhysicsBodyId>> kinematicObjectsControllersInteractIgnoreRigidBodies, int index)
		{
			return null;
		}

		public static bool TryGetDependEntitiesModel(PlotModel plotModel, int index, out PlotBuildingKinematicEntitiesModel buildingKinematicEntitiesModel)
		{
			buildingKinematicEntitiesModel = null;
			return false;
		}
	}
}
