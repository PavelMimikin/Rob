using System.Collections.Generic;
using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Cargo;
using Game.Battle.EntityModel.Cargo.Model;
using Game.Common;
using Game.Global;
using Game.Targets;
using Models.Models.CrouchStandUp;

namespace Game.Battle.Entities.Cargo.Updaters
{
	public class CargoViewUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private IRegisterDisposable _registerDisposable;

		private UpdaterPool _updaterPool;

		private GlobalModel _globalModel;

		private BattleModel _battleModel;

		private BattleScreenContent _battleScreenContent;

		private GlobalScreenContent _globalScreenContent;

		private ITargetSubsystem _targetSubsystem;

		private ScopesLoadingModel _scopesLoadingModel;

		private CrouchStandUpModel _crouchStandUpModel;

		private CargoEntityModel _entityModel;

		private CargoViewDescription _cargoViewDescription;

		private IDisposableContent<CargoSlotView> _slotContent;

		private IDisposableContent<CargoView> _content;

		private bool _isInitialized;

		public CargoViewUpdater Init(CargoEntityModel entityModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, GlobalModel globalModel, ITargetSubsystem targetSubsystem, CrouchStandUpModel crouchStandUpModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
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

		private void DisposeCargo()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
