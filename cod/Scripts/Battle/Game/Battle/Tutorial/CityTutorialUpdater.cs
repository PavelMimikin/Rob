using Core;
using Core.Updater;
using Game.Battle.Ui;
using Game.Global.Tutorial;
using Game.Locations;
using Models.References;

namespace Game.Battle.Tutorial
{
	public class CityTutorialUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public CityTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, BattleModeDescription battleMode, LocationScreenViewModel locationScreenViewModel, BecomeRobberPanelView becomeRobberPanelView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
