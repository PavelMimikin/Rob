using System.Collections.Generic;
using Content.Disposable;
using Core.Updater;
using Framework.Core.Now;

namespace Game.Battle.Ui.ResourceNotification
{
	public class ResourceNotificationsRemoveUpdater : IUpdater
	{
		private readonly ResourceNotificationsViewModel _viewsModel;

		private readonly INow _now;

		public readonly List<IDisposableContent<ResourceNotificationView>> _viewsToRemove;

		public ResourceNotificationsRemoveUpdater(ResourceNotificationsViewModel viewsModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
