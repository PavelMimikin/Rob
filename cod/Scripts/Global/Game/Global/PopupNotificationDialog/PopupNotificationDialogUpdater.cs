using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Shared.Models;
using Inputs;
using UnityEngine;

namespace Game.Global.PopupNotificationDialog
{
	public class PopupNotificationDialogUpdater : IUpdater
	{
		private readonly PopupNotificationDialogModel _dialogModel;

		private readonly PopupNotificationDialogView _view;

		private readonly ISetNow _now;

		private readonly GlobalUISoundModel _uiSoundModel;

		private PopupNotification.Default _lastNotification;

		private readonly PopupNotificationsModel _notificationsModel;

		public PopupNotificationDialogUpdater(GlobalModel globalModel, IRegisterDisposable disposable, InputActions inputActions, InputHandlersManager inputHandlersManager, Transform canvasParent, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
