using ClientCore.Utils;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.PlotVehicleModel;

namespace ClientCore.Builder
{
	public class PlotVehicleSlotCollidersUpdater<TPlotVehicleSlotDescription, TVehicleDescription> : IClientUpdater where TVehicleDescription : class
	{
		private readonly IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> _plotVehicleModel;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private TVehicleDescription _description;

		private bool _hasColliders;

		public PlotVehicleSlotCollidersUpdater(IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> plotVehicleModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
