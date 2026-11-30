using Core;
using Core.Updater;
using Game.Battle.Entities.Plot.PlotContainers.Views;
using Game.Global;
using Game.Targets;
using Models.Models.PlotContainer;

namespace Game.Battle.EntityModel.PlotContainer
{
	public class PlotContainerUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public PlotContainerUpdater(GlobalModel globalModel, BattleModel battleModel, PlotContainerView view, PlotContainerModel plotContainerModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
