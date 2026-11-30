using Core;
using Core.Updater;
using Game.Global.Checkers;
using Game.Global.UI;
using Game.Global.UI.SkinCenter;
using Game.Global.Ui;
using UnityEngine;

namespace Game.Global
{
	public class SkinCenterCryptoOnTopUpdater : IUpdater
	{
		private readonly Transform _view;

		private readonly Transform _parentContainer;

		private readonly RectTransform _systemDialogContainer;

		private readonly SkinCenterDialogModel _skinCenterDialogModel;

		private readonly ScreenOpenChecker _checker;

		private int _siblingIndex;

		private bool _wasOnTop;

		public SkinCenterCryptoOnTopUpdater(GlobalModel globalModel, MoneyView view, UiContainersView uiContainersView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void SetOnTop(bool onTop)
		{
		}
	}
}
