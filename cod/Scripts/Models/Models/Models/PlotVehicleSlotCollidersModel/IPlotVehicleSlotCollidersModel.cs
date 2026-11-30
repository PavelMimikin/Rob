using System.Collections.Generic;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;

namespace Models.Models.PlotVehicleSlotCollidersModel
{
	public interface IPlotVehicleSlotCollidersModel
	{
		HashSet<PhysicsBodyId> Bodies { get; }

		void Initialize(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel);

		void Destroy(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel);
	}
}
