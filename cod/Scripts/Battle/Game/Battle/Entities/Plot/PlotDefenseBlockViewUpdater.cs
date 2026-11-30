using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.Entities.Plot.Builder;
using Game.Common;
using Game.Global;
using Game.Targets;
using Models.Models.DefenseBlock;

namespace Game.Battle.Entities.Plot
{
	public class PlotDefenseBlockViewUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public PlotDefenseBlockViewUpdater(DefenseBlockPublicModel defenseBlock, PlotDefenseBlockView view, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable disposable, bool firstLookPresentation, bool isPlayerOwner)
		{
		}

		public void Update()
		{
		}
	}
}
