using Core.Pool;
using Core.Updater;
using Models.Models.CargoInventorySlot;
using Models.References.Cargo;

namespace Game.Battle.Trunk.Cargo
{
	public class CargoInventorySlotUpdater : UpdaterPoolItem, IUpdater
	{
		private IBattleEntitiesModel _battleEntitiesModel;

		private CargoInventorySlotView _slotView;

		private CargoInventorySlotContainerModel _cargoInventorySlotContainerModel;

		private CargoViewDescriptions _cargoViewDescriptions;

		private CargoInventorySlotView.CargoSlotState _emptySlotState;

		private CargoInventorySlotModel _slotModel;

		private CargoDescription _cargo;

		private bool _isInteractable;

		public CargoInventorySlotUpdater Init(IBattleEntitiesModel battleEntitiesModel, CargoInventorySlotView slotView, CargoInventorySlotContainerModel cargoInventorySlotContainerModel, CargoViewDescriptions cargoViewDescriptions, CargoInventorySlotView.CargoSlotState emptySlotState)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateModel()
		{
		}

		private void UpdateInteractable()
		{
		}

		private bool IsTakeButtonInteractable()
		{
			return false;
		}

		private void UpdateCargo()
		{
		}

		private void UpdateState()
		{
		}

		private CargoInventorySlotView.CargoSlotState GetState()
		{
			return CargoInventorySlotView.CargoSlotState.Unavailable;
		}

		void IUpdater.Update()
		{
		}
	}
}
