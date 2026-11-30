using Core;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Global.Tutorial;
using Models.Models.PlotSlot;

namespace Game.Battle.Tutorial
{
	public class PlotTutorialUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly BattleModel _battleModel;

		private readonly BattleScreenContent _battleScreenContent;

		private PlotSlotModel _playerPlotSlotModel;

		private int _spotIndex;

		private IUpdater _updater;

		private IRegisterDisposable _plotRegisterDisposable;

		public PlotTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool HasPlotChanged(PlayerEntityModel player)
		{
			return false;
		}

		private void ReinitializePlayerPlot(PlayerEntityModel player)
		{
		}

		private void CreateUpdater()
		{
		}

		private void Dispose()
		{
		}
	}
}
