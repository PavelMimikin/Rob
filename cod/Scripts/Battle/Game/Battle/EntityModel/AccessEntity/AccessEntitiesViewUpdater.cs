using System.Collections.Generic;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.BuildingModel;

namespace Game.Battle.EntityModel.AccessEntity
{
	public class AccessEntitiesViewUpdater : IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		public AccessEntitiesViewUpdater(IBuildingModel buildingModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, GlobalModel globalModel, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}
	}
}
