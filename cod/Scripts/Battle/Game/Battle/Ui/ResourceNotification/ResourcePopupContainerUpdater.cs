using Core;
using Core.Updater;
using Game.Battle.EntityModel.Roulette.RouletteDialog;
using Game.Global.Checkers;
using Game.Global.UI;
using Game.Global.UI.SkinCenter;
using UnityEngine;

namespace Game.Battle.Ui.ResourceNotification
{
	public class ResourcePopupContainerUpdater : IUpdater
	{
		private readonly ScreenOpenChecker _screensToTopChecker;

		private readonly Transform _container;

		private readonly RectTransform _hudContainer;

		private readonly RectTransform _topHudContainer;

		private bool _isOnTop;

		public ResourcePopupContainerUpdater(Transform container, UiContainersView uiContainersView, RouletteDialogModel rouletteDialogModel, SkinCenterDialogModel skinCenterDialogModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
