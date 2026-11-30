using Core;
using Core.Updater;
using Game.Battle.Ui;
using Game.Global;
using Game.Global.UI;

namespace Game.Battle
{
	public class KeyboardMouseBattleUiUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public KeyboardMouseBattleUiUpdater(GlobalModel globalModel, BattleModel battleModel, KeyboardUiView keyboardUiView, BattleScreenContent battleScreenContent, InputActions.CharacterControlActions actions, IBattleEntitiesModel battleEntitiesModel, UiContainersView uiContainersView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
