using System.Collections.Generic;
using ClientCore.DataModel;
using ClientCore.Utils;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.PlotVehicleModel;

namespace ClientCore.Builder
{
	public class PlotGarageSlotsColliderUpdater<TPlotVehicleSlotDescription, TVehicleDescription> : IClientUpdater where TVehicleDescription : class
	{
		private readonly IDataModel _dataModel;

		private readonly List<IClientUpdater> _updater;

		private long _dataTickIndex;

		public PlotGarageSlotsColliderUpdater(IEnumerable<IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription>> vehicles, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, IDataModel dataModel)
		{
		}

		public void Update()
		{
		}
	}
}
