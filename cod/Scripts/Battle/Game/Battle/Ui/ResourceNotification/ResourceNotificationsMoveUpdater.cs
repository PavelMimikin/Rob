using Core.Updater;

namespace Game.Battle.Ui.ResourceNotification
{
	public class ResourceNotificationsMoveUpdater : IUpdater
	{
		private readonly ResourceNotificationsViewModel _viewsModel;

		private readonly ResourceNotificationViewDescription _viewDescription;

		public ResourceNotificationsMoveUpdater(ResourceNotificationsViewModel viewsModel, ResourceNotificationViewDescription viewDescription)
		{
		}

		public void Update()
		{
		}

		private ResourceNotificationView GetStackView(int index)
		{
			return null;
		}
	}
}
