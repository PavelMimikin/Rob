using Core;
using Core.Updater;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.PlotSlot;
using Network.Connection;

namespace Game.Battle.EntityModel.Plot
{
	public class BattleLocationPlotUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly PlotSlotModel _plotSlotModel;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly IRoomConnection _roomConnection;

		private readonly ITargetSubsystem _targetSubsystem;

		private IRegisterDisposable _plotRegisterDisposable;

		private int _spotIndex;

		private bool _isPlotExists;

		private IUpdater _plotUpdater;

		public BattleLocationPlotUpdater(GlobalModel globalModel, BattleModel battleModel, PlotSlotModel plotSlotModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, IRoomConnection roomConnection, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void TryAddPlot()
		{
		}

		private void TryDisposePlot()
		{
		}
	}
}
