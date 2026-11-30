using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Cargo;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.BuildingStaticCargo;
using Models.Models.CrouchStandUp;

namespace Game.Battle.Entities.Building.Updaters
{
	public class StaticBuildingCargoViewUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		private ITargetSubsystem _targetSubsystem;

		private ITargetObject _targetObject;

		private ITargetProvider _targetProvider;

		private LocationCargoView _view;

		private bool _isInit;

		public StaticBuildingCargoViewUpdater Init(BuildingStaticCargoModel cargoModel, LocationScreenViewModel locationScreenViewModel, BattleModel battleModel, GlobalModel globalModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, CrouchStandUpModel crouchStandUpModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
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

		void IStoppedUpdater.Update()
		{
		}
	}
}
