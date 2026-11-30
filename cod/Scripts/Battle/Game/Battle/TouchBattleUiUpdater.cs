using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.Ui;
using Game.Common;
using Game.Global;
using Game.Global.UI;

namespace Game.Battle
{
	public class TouchBattleUiUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public TouchBattleUiUpdater(GlobalModel globalModel, BattleModel battleModel, TouchUiView touchUiView, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IBattleEntitiesModel battleEntitiesModel, InputActions.CharacterControlActions actions, UiContainersView uiContainersView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
