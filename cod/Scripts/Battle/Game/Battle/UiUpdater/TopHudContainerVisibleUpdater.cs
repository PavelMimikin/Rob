using Core.Updater;
using Game.Global.Checkers;
using Game.Global.UI;
using Game.Shared.Models.Screens;
using UnityEngine;

namespace Game.Battle.UiUpdater
{
	public class TopHudContainerVisibleUpdater : IUpdater
	{
		private readonly GameObject _hudContainer;

		private readonly ScreenOpenChecker _checker;

		private bool _isShow;

		public TopHudContainerVisibleUpdater(UiContainersView uiContainersView, params IScreenModel[] additionalScreens)
		{
		}

		public void Update()
		{
		}
	}
}
