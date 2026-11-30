using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Cargo;
using Game.Battle.EntityModel.LocationEventCargo;
using Game.Global;
using Game.Targets;
using Models.Models.CrouchStandUp;
using Models.Models.LocationEventCargoSpawnPoint;
using Models.References.Battle;

namespace Game.Battle.LocationEvents
{
	public class LocationEventCargoViewUpdater : UpdaterPoolItem, IUpdater
	{
		private IUpdater _updater;

		private LocationEventCargoSpawnPointModel _locationEventCargoModel;

		private CargoView _view;

		private BattleModel _battleModel;

		private BattleScreenContent _battleScreenContent;

		private ITargetSubsystem _targetSubsystem;

		private PingMarkerCollidersModel _pingMarkerCollidersModel;

		private LocationEventCargoTargetActions _targetActions;

		private LocationEventCargoTargetProvider _targetProvider;

		private IDisposableContent<CargoSlotView> _slotContent;

		private ITargetObject _targetObject;

		private string _debugId;

		private PlayerRoleDescription _playerRole;

		private bool _isActive;

		public LocationEventCargoViewUpdater Init(LocationEventCargoSpawnPointEntityModel entityModel, CargoView view, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalModel globalModel, ITargetSubsystem targetSubsystem, CrouchStandUpModel crouchStandUpModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void SetActiveState()
		{
		}

		private void AddInteractions()
		{
		}

		private void RemoveInteractions()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
