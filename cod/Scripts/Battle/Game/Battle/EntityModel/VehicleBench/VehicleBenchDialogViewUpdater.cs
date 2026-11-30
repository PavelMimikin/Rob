using Core.Pool;
using Core.Updater;
using Framework.Core.Identified;
using Game.Battle.Entities.Plot.VehicleBench;
using Models.Models.Plot;
using Models.References.Plot;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class VehicleBenchDialogViewUpdater<TPlotVehicleSlotDescription> : UpdaterPoolItem, IUpdater where TPlotVehicleSlotDescription : Identified
	{
		private BattleModel _battleModel;

		private PlotModel _plotModel;

		private VehicleBenchDialogView _uiView;

		private IVehicleBenchSlotModel[] _slots;

		private TPlotVehicleSlotDescription[] _plotVehicleSlotDescriptions;

		public VehicleBenchDialogViewUpdater<TPlotVehicleSlotDescription> Init(BattleModel battleModel, PlotModel plotModel, VehicleBenchDialogView uiView, IVehicleBenchSlotModel[] slots, LocationGarageDescription<TPlotVehicleSlotDescription> vehicleGarage)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
