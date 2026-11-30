using Core;
using Core.Updater;
using Game.Battle.Ui;
using Game.Global.Tutorial;

namespace Game.Battle.Tutorial
{
	public class CityBecomeRobberTutorialUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly BattleModel _battleModel;

		private readonly BecomeRobberPanelView _becomeRobberPanelView;

		public CityBecomeRobberTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, BecomeRobberPanelView becomeRobberPanelView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void EnablePointerView()
		{
		}

		private void DisablePointerView()
		{
		}
	}
}
