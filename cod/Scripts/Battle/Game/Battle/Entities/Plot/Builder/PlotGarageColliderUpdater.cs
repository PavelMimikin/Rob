using System.Collections.Generic;
using ClientCore.Utils;
using Core;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.PlotVehicleModel;

namespace Game.Battle.Entities.Plot.Builder
{
	public class PlotGarageColliderUpdater<TPlotVehicleSlotDescription, TVehicleDescription> : IClientUpdater where TVehicleDescription : class
	{
		private readonly List<IClientUpdater> _updater;

		public PlotGarageColliderUpdater(IEnumerable<IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription>> vehicles, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
