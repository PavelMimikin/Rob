using Core;
using Core.Updater;
using Models.Models.PlotVehicleModel;
using Models.Models.WorldEntities;
using Models.References.Plot;

namespace Game.Battle.Entities.Plot.Builder
{
	public class PlotVehicleTrunkInteractionUpdater<TPlotVehicleSlotDescription, TVehicleDescription> : IUpdater where TVehicleDescription : class
	{
		private readonly IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> _plotVehicleModel;

		private readonly LocationVehicleSlotDescription<TPlotVehicleSlotDescription> _locationVehicleSlotDescription;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private bool _hasTrunk;

		private bool _hasVehicle;

		private TVehicleDescription _vehicle;

		public PlotVehicleTrunkInteractionUpdater(IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> plotVehicleModel, LocationVehicleSlotDescription<TPlotVehicleSlotDescription> locationVehicleSlotDescription, WorldEntitiesModel worldEntitiesModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void RemoveVehicleTrunkInteraction()
		{
		}
	}
}
