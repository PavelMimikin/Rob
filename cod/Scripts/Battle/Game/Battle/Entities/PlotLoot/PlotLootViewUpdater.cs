using Core;
using Core.Updater;
using Game.Global;
using Game.Targets;
using Models.Models.PlotLoot;

namespace Game.Battle.Entities.PlotLoot
{
	public class PlotLootViewUpdater : IUpdater
	{
		private readonly IUpdater[] _updaters;

		public PlotLootViewUpdater(PlotLootModel model, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
