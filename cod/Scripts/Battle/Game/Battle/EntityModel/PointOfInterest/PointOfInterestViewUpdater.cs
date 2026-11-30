using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.PointOfInterest.Models;
using Game.Global;
using Game.Global.SoundEmit;
using Game.Locations;
using Game.Targets;

namespace Game.Battle.EntityModel.PointOfInterest
{
	public class PointOfInterestViewUpdater : IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		public PointOfInterestViewUpdater(PointOfInterestEntityModel entityModel, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, LocationScreenViewModel locationScreenViewModel, SoundEmitter soundEmitter, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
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
