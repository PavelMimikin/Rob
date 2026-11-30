using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Global;
using Game.Global.SoundEmit;
using Game.Locations;
using Game.Targets;

namespace Game.Battle.EntityModel.Roulette
{
	public class RouletteViewUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public RouletteViewUpdater(RouletteEntityModel entityModel, GlobalModel globalModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, SoundEmitter soundEmitter, ITargetSubsystem targetSubsystem, RegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
