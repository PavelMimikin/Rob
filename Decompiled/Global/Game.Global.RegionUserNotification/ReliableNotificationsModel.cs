using System.Collections.Generic;
using Models.References;

namespace Game.Global.RegionUserNotification;

public class ReliableNotificationsModel
{
	public IReadOnlyCollection<ReliableNotificationDescription> ReliableNotifications { get; }

	public bool ReliableNotificationsInitialized { get; set; }

	public bool[] ShownNotifications { get; }

	public bool HasShownNotifications { get; set; }

	public ReliableNotificationsModel(IReadOnlyCollection<ReliableNotificationDescription> collection)
	{
	}
}
