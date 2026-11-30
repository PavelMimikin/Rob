using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.BuildingModel;
using Models.Models.CrouchStandUp;

namespace Game.Battle.Entities.Building.Updaters
{
	public class BuildingCargosViewUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		public BuildingCargosViewUpdater Init(IBuildingModel buildingModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, CrouchStandUpModel crouchStandUpModel, LocationScreenViewModel locationScreenViewModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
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
