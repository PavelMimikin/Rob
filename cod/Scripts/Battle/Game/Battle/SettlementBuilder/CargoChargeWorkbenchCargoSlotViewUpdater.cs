using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Cargo;
using Game.Global;
using Game.Targets;
using Models.Models.CargoChargeWorkbench;
using Models.Models.CargoInventorySlot;
using Models.References.Cargo;

namespace Game.Battle.SettlementBuilder
{
	public class CargoChargeWorkbenchCargoSlotViewUpdater : UpdaterPoolItem, IUpdater
	{
		private int _entityId;

		private int _slotIndex;

		private CargoInventorySlotModel _cargoInventorySlotModel;

		private BattleScreenContent _battleScreenContent;

		private GlobalModel _globalModel;

		private CargoChargeWorkbenchView _view;

		private ITargetProvider _targetProvider;

		private ITargetSubsystem _targetSubsystem;

		private CargoChargeWorkbenchViewDescription _viewDescription;

		private CargoDescription _cargo;

		private CargoViewDescription _cargoViewDescription;

		private IDisposableContent<CargoSlotView> _slotContent;

		private IDisposableContent<CargoView> _content;

		private RegisterDisposable _registerDisposable;

		private bool _isInitialized;

		public CargoChargeWorkbenchCargoSlotViewUpdater Init(int slotIndex, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, CargoChargeWorkbenchModel model, CargoChargeWorkbenchView view, CargoChargeWorkbenchTargetActions targetActions, ITargetSubsystem targetSubsystem, CargoChargeWorkbenchViewDescription viewDescription)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void CreateCargo()
		{
		}

		private void DestroyCargo()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
