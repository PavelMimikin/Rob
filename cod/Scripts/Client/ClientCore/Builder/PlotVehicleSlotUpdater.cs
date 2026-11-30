using ClientCore.Utils;
using Models.Models.PlotVehicleModel;
using Models.Models.WorldEntities;

namespace ClientCore.Builder
{
	public class PlotVehicleSlotUpdater<TPlotVehicleSlotDescription, TVehicleDescription> : IClientUpdater where TVehicleDescription : class
	{
		private readonly IClientUpdater _plotVehicleTrunkInteractionUpdater;

		public PlotVehicleSlotUpdater(IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> plotVehicleModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
