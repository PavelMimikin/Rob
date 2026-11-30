using System;
using Content.ContentWrappers;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.ServerShutdownNotifications;
using Game.Shared.Models;
using Inputs;
using UnityEngine;

namespace Game.Global.ServerShutdownNotifications
{
	public class ServerShutdownNotificationDialogUpdater : IUpdater
	{
		private readonly ISetNow _now;

		private readonly ServerShutdownScreenModel _serverShutdownScreenModel;

		private readonly GlobalUISoundModel _soundModel;

		private readonly ServerShutdownNotificationView _view;

		private ServerShutdownTime _currentTime;

		private long _notificationDuration;

		private long _wasServerTs;

		public ServerShutdownNotificationDialogUpdater(ISetNow now, ServerShutdownScreenModel serverShutdownScreenModel, CachedBuiltInContent<ServerShutdownNotificationView> serverShutdownNotificationView, Transform canvasParent, DeviceId deviceId, GlobalUISoundModel soundModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private long GetNextNotificationDuration()
		{
			return 0L;
		}

		private TimeSpan GetActualTimeSpan()
		{
			return default(TimeSpan);
		}
	}
}
