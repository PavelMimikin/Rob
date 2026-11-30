using System.Collections.Generic;
using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Cargo;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.BuildingRandomCargo;
using Models.Models.CrouchStandUp;
using Models.References.Cargo;

namespace Game.Battle.Entities.Building.Updaters
{
	public class RandomBuildingCargoViewUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		private BuildingRandomCargoModel _cargoModel;

		private BattleModel _battle;

		private GlobalModel _global;

		private LocationScreenViewModel _locationScreenViewModel;

		private int _entityId;

		private BattleScreenContent _screenContent;

		private ITargetSubsystem _targetSubsystem;

		private CrouchStandUpModel _crouchStandUpModel;

		private ScopesLoadingModel _scopesLoadingModel;

		private UpdaterPool _updaterPool;

		private IRegisterDisposable _disposable;

		private CargoDescription _cargo;

		private CargoViewDescription _cargoViewDescription;

		private IDisposableContent<CargoSlotView> _slotContent;

		private IDisposableContent<CargoView> _content;

		private bool _isInitialized;

		public RandomBuildingCargoViewUpdater Init(BuildingRandomCargoModel cargoModel, CrouchStandUpModel crouchStandUpModel, BattleModel battle, GlobalModel global, LocationScreenViewModel locationScreenViewModel, BattleScreenContent screenContent, ITargetSubsystem targetSubsystem, UpdaterPool updaterPool)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		public void Stop()
		{
		}

		private void CreateCargo()
		{
		}

		private void DisposeCargo()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
