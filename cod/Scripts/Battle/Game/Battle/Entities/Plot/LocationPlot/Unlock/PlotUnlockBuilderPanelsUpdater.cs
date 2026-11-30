using Core;
using Core.Updater;
using Game.Global;
using Game.Targets;

namespace Game.Battle.Entities.Plot.LocationPlot.Unlock
{
	public class PlotUnlockBuilderPanelsUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly IRegisterDisposable _registerDisposable;

		private readonly IRegisterDisposable _viewRegisterDisposable;

		private bool _isInited;

		private CompositeUpdater _updater;

		public PlotUnlockBuilderPanelsUpdater(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
