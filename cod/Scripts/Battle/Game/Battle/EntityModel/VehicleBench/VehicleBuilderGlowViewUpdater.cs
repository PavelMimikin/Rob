using System;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Plot.VehicleBench;
using Models.Models.Plot;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class VehicleBuilderGlowViewUpdater : UpdaterPoolItem, IUpdater
	{
		private VehicleBenchDialogView _view;

		private IVehicleBenchSlotModel[] _slots;

		private BattleModel _battleModel;

		private PlotModel _plotModel;

		private Func<bool> _isDragSuitableItem;

		public VehicleBuilderGlowViewUpdater Init(VehicleBenchDialogView view, IVehicleBenchSlotModel[] slots, BattleModel battleModel, PlotModel plotModel, Func<bool> isDragSuitableItemSuitableItem)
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
