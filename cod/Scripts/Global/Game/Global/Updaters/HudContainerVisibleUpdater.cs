using Core.Updater;
using Game.Global.Checkers;
using Game.Global.UI;
using Game.Shared.Models.Screens;
using UnityEngine;

namespace Game.Global.Updaters
{
	public class HudContainerVisibleUpdater : IUpdater
	{
		private readonly GameObject _hudContainer;

		private readonly ScreenOpenChecker _checker;

		private bool _isShow;

		public HudContainerVisibleUpdater(GlobalModel globalModel, UiContainersView uiContainersView, params IScreenModel[] additionalScreens)
		{
		}

		public void Update()
		{
		}
	}
}
