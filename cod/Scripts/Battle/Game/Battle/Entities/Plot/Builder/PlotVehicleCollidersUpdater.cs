using ClientCore.Utils;
using Core;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.PlotVehicleModel;

namespace Game.Battle.Entities.Plot.Builder
{
	public class PlotVehicleCollidersUpdater<TPlotVehicleSlotDescription, TVehicleDescription> : IClientUpdater where TVehicleDescription : class
	{
		private readonly IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> _plotVehicleModel;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private TVehicleDescription _description;

		private bool _hasColliders;

		public PlotVehicleCollidersUpdater(IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> plotVehicleModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
