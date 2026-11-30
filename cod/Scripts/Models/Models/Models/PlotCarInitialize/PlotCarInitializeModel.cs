using Models.Models.PlotCarModel;
using Models.Models.WorldEntities;
using Models.References;
using Models.References.Plot;

namespace Models.Models.PlotCarInitialize
{
	public class PlotCarInitializeModel
	{
		private readonly IPlotCarModel _model;

		public PlotCarInitializeModel(IPlotCarModel model)
		{
		}

		public void Initialize(WorldEntitiesModel worldEntitiesModel, LocationVehicleSlotDescription<PlotCarSlotDescription> vehicleSlotDescription)
		{
		}
	}
}
