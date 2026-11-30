using Core;
using Core.Updater;
using Game.Global;
using Game.Targets;

namespace Game.Battle.Entities.Plot.LocationPlot.Unlock
{
	public class PlotUnlockBuilderPanelUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly int _spotIndex;

		private IRegisterDisposable _viewRegisterDisposable;

		private PlotUnlockBuilderView _view;

		public PlotUnlockBuilderPanelUpdater(GlobalModel globalModel, BattleModel battleModel, int spotIndex, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void CreateView()
		{
		}

		private void DestroyView()
		{
		}
	}
}
