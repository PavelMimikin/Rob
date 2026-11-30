using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Models.Models.CargoInventory;

namespace Game.Battle.Trunk.Cargo
{
	public class CargoInventoryUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<CargoInventorySlotContainerModel> _slots;

		private readonly List<CargoInventorySlotUpdater> _updaters;

		private CargoInventoryModel _cargoInventoryModel;

		private CargoInventoryTabView _cargoInventoryView;

		private CargoInventorySlotView.CargoSlotState _exceedSlotsState;

		private int _slotsCount;

		public CargoInventoryUpdater Init(CargoInventoryModel cargoInventoryModel, CargoInventoryTabView cargoInventoryView, IBattleEntitiesModel battleEntitiesModel, CargoViewDescriptions viewDescriptions, CargoInventorySlotView.CargoSlotState exceedSlotsState, CargoInventorySlotView.CargoSlotState emptySlotState, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateSlotStates()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
