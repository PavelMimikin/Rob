using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Cargo;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Targets;
using Models.Models.CargoOpenWorkbench;
using Models.Models.CargoOpenWorkbenchSlot;
using Models.Models.InteractRaycast;
using Models.References.Cargo;
using Models.References.CargoOpenWorkbench;
using Network.Connection;

namespace Game.Battle.SettlementBuilder
{
	public class CargoOpenWorkbenchSlotUpdater : UpdaterPoolItem, IUpdater
	{
		private CargoOpenWorkbenchSlotModel _cargoOpenWorkbenchSlotModel;

		private GlobalLocalizationKeys _localizationKeys;

		private GlobalModel _globalModel;

		private BattleModel _battleModel;

		private GlobalScreenContent _globalScreenContent;

		private BattleScreenContent _battleScreenContent;

		private IRoomConnection _battleRoomConnection;

		private CargoOpenWorkbenchView _workbenchView;

		private ITargetSubsystem _targetSubsystem;

		private CargoOpenWorkbenchModel _cargoOpenWorkbenchModel;

		private InputActions _inputActions;

		private ScopesLoadingModel _scopesLoadingModel;

		private CargoWorkbenchTypeDescription _workbenchType;

		private InteractRaycastModel _interactRaycastModel;

		private UpdaterPool _updaterPool;

		private IUpdater _updater;

		private IRegisterDisposable _registerDisposable;

		private CargoDescription _cargo;

		private CargoViewDescription _cargoViewDescription;

		private IDisposableContent<CargoSlotView> _slotContent;

		private IDisposableContent<CargoView> _content;

		private bool _isInitialized;

		public CargoOpenWorkbenchSlotUpdater Init(CargoOpenWorkbenchSlotModel cargoOpenWorkbenchSlotModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, GlobalLocalizationKeys localizationKeys, GlobalModel globalModel, BattleModel battleModel, IRoomConnection battleRoomConnection, CargoOpenWorkbenchView workbenchView, ITargetSubsystem targetSubsystem, CargoOpenWorkbenchModel cargoOpenWorkbenchModel, InputActions inputActions, CargoWorkbenchTypeDescription workbenchType, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool)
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
