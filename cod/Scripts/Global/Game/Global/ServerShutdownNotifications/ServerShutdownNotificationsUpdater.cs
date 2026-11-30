using System;
using Core.Updater;
using Framework.Core.Now;
using Framework.Replication.Data.Primitive;
using Game.Global.Chat;

namespace Game.Global.ServerShutdownNotifications
{
	public class ServerShutdownNotificationsUpdater : IUpdater
	{
		private readonly MaintenanceScreenModel _maintenanceScreenModel;

		private readonly ServerShutdownScreenModel _screenModel;

		private readonly ServerShutdownNotificationsViewDescription _notificationsViewDescription;

		private readonly SystemChatMessageSource _systemChatMessageSource;

		private readonly INow _now;

		private readonly IPrimitiveData<long> _userDataServerRestartTs;

		private long _serverRestartTs;

		private long _previousNotificationTimeLeft;

		public ServerShutdownNotificationsUpdater(MaintenanceScreenModel maintenanceScreenModel, ServerShutdownScreenModel screenModel, ServerShutdownNotificationsViewDescription notificationsViewDescription, SystemChatMessageSource systemChatMessageSource, INow now, IPrimitiveData<long> userDataServerRestartTs)
		{
		}

		public void Update()
		{
		}

		private void SetNotification(TimeSpan timeSpan, bool isStatic, long now)
		{
		}
	}
}
