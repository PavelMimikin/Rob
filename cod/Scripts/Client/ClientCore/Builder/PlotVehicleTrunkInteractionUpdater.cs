using ClientCore.Utils;
using Models.Models.PlotVehicleModel;
using Models.Models.WorldEntities;

namespace ClientCore.Builder
{
	public class PlotVehicleTrunkInteractionUpdater<TPlotVehicleSlotDescription, TVehicleDescription> : IClientUpdater where TVehicleDescription : class
	{
		private readonly IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> _plotVehicleModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private bool _hasTrunk;

		private bool _hasVehicle;

		private TVehicleDescription _vehicle;

		public PlotVehicleTrunkInteractionUpdater(IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> plotVehicleModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
